'use strict';

const app = window.Telegram.WebApp;
const code = new URLSearchParams(location.search).get('drop') ?? '';

/** The longest text Telegram shows in its own pop-up. */
const POPUP_MAX_LENGTH = 256;

/** The formatting the Bot API takes, by the tag a browser or an admin may write it with, and the attribute it keeps. */
const TAGS = {
  B: ['b'], STRONG: ['b'],
  I: ['i'], EM: ['i'],
  U: ['u'], INS: ['u'],
  S: ['s'], STRIKE: ['s'], DEL: ['s'],
  A: ['a', 'href'],
  CODE: ['code', 'class'],
  PRE: ['pre'],
  BLOCKQUOTE: ['blockquote', 'expandable'],
  'TG-SPOILER': ['tg-spoiler'],
  'TG-EMOJI': ['tg-emoji', 'emoji-id'],
};

/** The addresses a link of a text may lead to. */
const LINK = /^(https?|tg|mailto|tel):/i;

const escape = text => text.replace(/[&<>"]/g, c => ({ '&': '&amp;', '<': '&lt;', '>': '&gt;', '"': '&quot;' })[c]);

const find = selector => document.querySelector(selector);

function formatOf(element) {
  const [tag, attribute] = element.matches('span.tg-spoiler') ? TAGS['TG-SPOILER'] : TAGS[element.tagName] ?? [];
  const value = attribute ? element.getAttribute(attribute) : null;

  if (tag === 'a' && !LINK.test(value ?? '')) return {};

  return { tag, attribute: value === null ? null : attribute, value };
}

/** HTML of the Bot API as nodes, built anew out of what it knows: nothing else of the text gets into the page. */
function draw(html) {
  const copy = source => {
    const target = document.createDocumentFragment();

    for (const node of source.childNodes) {
      if (node.nodeType === Node.TEXT_NODE) target.append(node.data);
      if (node.nodeType !== Node.ELEMENT_NODE) continue;

      const { tag, attribute, value } = formatOf(node);
      const element = tag ? document.createElement(tag) : target;

      if (attribute) element.setAttribute(attribute, value);
      element.append(copy(node));
      if (tag) target.append(element);
    }

    return target;
  };

  return copy(new DOMParser().parseFromString(html, 'text/html').body);
}

/** What stands in an editor, as HTML of the Bot API: a line break is a character, and an unknown tag only its text. */
function write(source) {
  let html = '';

  for (const node of source.childNodes) {
    if (node.nodeType === Node.TEXT_NODE) html += escape(node.data);
    if (node.nodeType !== Node.ELEMENT_NODE) continue;

    const { tag, attribute, value } = formatOf(node);
    const inner = write(node);

    if (node.tagName === 'BR') html += '\n';
    else if (tag) html += inner && `<${tag}${attribute ? ` ${attribute}="${escape(value)}"` : ''}>${inner}</${tag}>`;
    else html += (/^(DIV|P)$/.test(node.tagName) && html && !html.endsWith('\n') ? '\n' : '') + inner;
  }

  return html;
}

/** An editor of a message: what it shows is what the chat will. */
function editorOf(host, captions, text, changed) {
  host.append(find('#editor').content.cloneNode(true));

  const editor = host.querySelector('.editor');
  const address = host.querySelector('.address');
  const url = address.querySelector('input');
  const link = host.querySelector('[data-command=link]');
  let range = null;

  editor.setAttribute('aria-labelledby', `${host.dataset.editor}Heading`);
  editor.dataset.placeholder = draw(text.default).textContent;
  editor.append(draw(text.value));
  url.placeholder = captions.linkUrlCaption;
  for (const button of host.querySelectorAll('[data-label]')) button.ariaLabel = button.title = captions[button.dataset.label];

  const original = write(editor).trim();

  const input = () => {
    editor.classList.toggle('empty', !editor.textContent.trim());
    changed();
  };

  const linkAt = selection => {
    const node = selection.anchorNode;

    return (node?.nodeType === Node.TEXT_NODE ? node.parentElement : node)?.closest('a');
  };

  const run = (command, value) => {
    document.execCommand(command, false, value);
    input();
  };

  const applyLink = () => {
    const value = url.value.trim();

    address.hidden = true;
    editor.focus();
    getSelection().removeAllRanges();
    getSelection().addRange(range);
    run(value ? 'createLink' : 'unlink', !value || LINK.test(value) ? value : `https://${value}`);
  };

  // A press on a tool must leave the selection where it is.
  host.querySelector('.tools').addEventListener('mousedown', event => event.preventDefault());

  for (const button of host.querySelectorAll('[data-command]:not([data-command=link])'))
    button.addEventListener('click', () => {
      editor.focus();
      run(button.dataset.command);
    });

  link.addEventListener('click', () => {
    const selection = getSelection();
    const current = linkAt(selection);

    range = selection.getRangeAt(0).cloneRange();
    if (current) range.selectNodeContents(current);

    url.value = current?.getAttribute('href') ?? '';
    address.hidden = false;
    url.focus();
  });

  address.querySelector('button').addEventListener('click', applyLink);
  url.addEventListener('keydown', event => {
    if (event.key !== 'Enter') return;
    event.preventDefault();
    applyLink();
  });

  editor.addEventListener('input', input);
  editor.addEventListener('drop', event => event.preventDefault());

  editor.addEventListener('beforeinput', event => {
    if (event.inputType !== 'insertParagraph') return;
    event.preventDefault();
    run('insertLineBreak');
  });

  editor.addEventListener('paste', event => {
    event.preventDefault();
    run('insertText', event.clipboardData.getData('text/plain'));
  });

  document.addEventListener('selectionchange', () => {
    const selection = getSelection();
    const inside = editor.contains(selection.anchorNode);
    const linked = inside && Boolean(linkAt(selection));

    for (const button of host.querySelectorAll('[data-command]'))
      button.ariaPressed = String(inside && (button === link ? linked : document.queryCommandState(button.dataset.command)));

    link.disabled = !inside || (selection.isCollapsed && !linked);
  });

  link.disabled = true;

  // A text nobody touched goes back letter for letter: a browser writes the same formatting its own way, and the bot
  // would take it for a text of the admin's.
  return () => {
    const html = write(editor).trim();

    if (!editor.textContent.trim()) return '';

    return html === original ? text.value : html;
  };
}

async function request(method, body) {
  const response = await fetch(`api/drops/${encodeURIComponent(code)}`, {
    method,
    headers: { Authorization: `tma ${app.initData}`, ...(body && { 'Content-Type': 'application/json' }) },
    body: body && JSON.stringify(body),
  });

  if (response.status === 204) return null;

  const answer = await response.json().catch(() => ({}));

  if (!response.ok) throw Object.assign(new Error(), { answer: answer.message });

  return answer;
}

function show(view) {
  const { captions, texts } = view;
  const url = find('#bonusUrl');
  const read = {};

  const changed = () => {
    app.enableClosingConfirmation();
    preview();
  };

  const preview = () => {
    for (const target of document.querySelectorAll('[data-preview]')) {
      const kind = target.dataset.preview;
      const text = read[kind]().trim() || texts[kind].default;

      if (target.matches('.bubble')) target.replaceChildren(draw(text.replaceAll('{channel}', escape(view.channelTitle))));
      else target.textContent = text;
    }

    find('#left').textContent = view.alertMaxLength - find('[data-text=NotSubscribed]').value.length;
  };

  const save = async () => {
    app.MainButton.disable().showProgress();

    try {
      await request('PUT', {
        bonusUrl: url.value,
        texts: Object.fromEntries(Object.entries(read).map(([kind, text]) => [kind, text()])),
      });
      app.HapticFeedback.notificationOccurred('success');
      app.disableClosingConfirmation();
      app.close();
    } catch (error) {
      app.HapticFeedback.notificationOccurred('error');
      app.showAlert((error.answer ?? view.failureText).slice(0, POPUP_MAX_LENGTH));
    } finally {
      app.MainButton.hideProgress().enable();
    }
  };

  document.title = find('#title').textContent = view.channelTitle;
  find('#initial').textContent = [...view.channelTitle][0] ?? '';

  if (view.channelUsername) {
    const photo = find('#photo');

    find('#username').textContent = `@${view.channelUsername}`;
    // A channel without a picture gets one pixel from Telegram, and the letter stays.
    photo.addEventListener('load', () => { photo.hidden = photo.naturalWidth < 2; });
    photo.src = `https://t.me/i/userpic/320/${encodeURIComponent(view.channelUsername)}.jpg`;
  }

  url.value = view.bonusUrl;
  url.addEventListener('input', changed);

  for (const host of document.querySelectorAll('[data-editor]'))
    read[host.dataset.editor] = editorOf(host, captions, texts[host.dataset.editor], changed);

  for (const field of document.querySelectorAll('[data-text]')) {
    const text = texts[field.dataset.text];

    field.value = text.value;
    field.placeholder = text.default;
    field.addEventListener('input', changed);
    read[field.dataset.text] = () => field.value;
  }

  find('[data-text=NotSubscribed]').maxLength = view.alertMaxLength;
  for (const element of document.querySelectorAll('[data-caption]')) element.textContent = captions[element.dataset.caption];

  preview();
  find('#form').hidden = false;

  app.MainButton.setParams({ text: captions.saveCaption, is_visible: true }).onClick(save);
}

function paint() {
  document.documentElement.dataset.scheme = app.colorScheme;
}

paint();
app.onEvent('themeChanged', paint);
app.setHeaderColor('secondary_bg_color');
app.setBackgroundColor('secondary_bg_color');
app.expand();
// A swipe down in the middle of a long form scrolls it, and does not take it away.
app.disableVerticalSwipes();

request('GET')
  .then(show)
  .catch(error => {
    find('#refusal').textContent = error.answer ?? error.message;
    find('#refusal').hidden = false;
  })
  .finally(() => app.ready());
