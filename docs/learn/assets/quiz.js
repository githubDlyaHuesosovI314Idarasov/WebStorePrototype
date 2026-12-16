/* ==========================================================================
   quiz.js — переиспользуемый виджет квиза с немедленной обратной связью
   --------------------------------------------------------------------------
   Использование:

     <div id="quiz-1"></div>
     <script src="../assets/quiz.js"></script>
     <script>
       Quiz.mount('#quiz-1', {
         questions: [
           {
             q: 'Текст вопроса?',
             options: ['Вариант A', 'Вариант B', 'Вариант C', 'Вариант D'],
             correct: 1,
             why: 'Почему это верно — одно-два предложения.'
           }
         ]
       });
     </script>

   Правила составления вопросов (см. SKILL.md):
   - все варианты одинаковой длины (по словам и символам), насколько возможно;
   - правильный ответ в разных позициях в разных вопросах;
   - никаких подсказок через форматирование или порядок.
   ========================================================================== */

(function () {
  'use strict';

  var STYLE_ID = 'quiz-styles';

  function injectStyles() {
    if (document.getElementById(STYLE_ID)) return;
    var css = ''
      + '.quiz{font-family:var(--sans,sans-serif);font-size:.88rem;line-height:1.5;'
      + 'border:1px solid var(--rule,#ddd8ce);border-radius:4px;background:var(--paper,#fdfcf9);'
      + 'padding:1.1rem 1.15rem 1.2rem;margin:0 0 1.6rem}'
      + '.quiz__head{display:flex;justify-content:space-between;align-items:baseline;gap:1rem;'
      + 'margin-bottom:.7rem;font-size:.68rem;letter-spacing:.1em;text-transform:uppercase;'
      + 'color:var(--muted,#6b6b63)}'
      + '.quiz__q{font-family:var(--serif,Georgia,serif);font-size:1.02rem;line-height:1.4;'
      + 'margin:0 0 .9rem;color:var(--ink,#1c1c1a);font-weight:600}'
      + '.quiz__opts{display:grid;gap:.4rem;margin:0 0 .9rem;padding:0;list-style:none}'
      + '.quiz__opt{width:100%;text-align:left;font:inherit;color:var(--ink,#1c1c1a);'
      + 'background:var(--paper,#fdfcf9);border:1px solid var(--rule,#ddd8ce);border-radius:3px;'
      + 'padding:.55rem .7rem;cursor:pointer;transition:background .12s,border-color .12s}'
      + '.quiz__opt:hover:not([disabled]){border-color:var(--accent,#8a3324);'
      + 'background:var(--accent-soft,#f3e6e1)}'
      + '.quiz__opt:focus-visible{outline:2px solid var(--accent,#8a3324);outline-offset:2px}'
      + '.quiz__opt[disabled]{cursor:default;opacity:1}'
      + '.quiz__opt--correct{border-color:var(--ok,#1f6f43);background:var(--ok-soft,#e6f1ea)}'
      + '.quiz__opt--wrong{border-color:var(--bad,#a02c2c);background:var(--bad-soft,#f8e7e5)}'
      + '.quiz__opt--muted{color:var(--muted,#6b6b63)}'
      + '.quiz__why{font-size:.83rem;line-height:1.5;margin:0 0 .9rem;padding:.6rem .75rem;'
      + 'border-left:3px solid var(--accent,#8a3324);background:var(--paper-alt,#f5f2ea);'
      + 'border-radius:0 3px 3px 0}'
      + '.quiz__why[hidden]{display:none}'
      + '.quiz__actions{display:flex;gap:.6rem;align-items:center;flex-wrap:wrap}'
      + '.quiz__btn{font:inherit;font-weight:600;font-size:.82rem;cursor:pointer;'
      + 'background:var(--ink,#1c1c1a);color:var(--paper,#fdfcf9);border:1px solid var(--ink,#1c1c1a);'
      + 'border-radius:3px;padding:.42rem .9rem}'
      + '.quiz__btn--ghost{background:transparent;color:var(--ink,#1c1c1a)}'
      + '.quiz__btn:focus-visible{outline:2px solid var(--accent,#8a3324);outline-offset:2px}'
      + '.quiz__score{font-family:var(--serif,Georgia,serif);font-size:1rem;margin:0 0 .8rem}'
      + '.quiz__verdict{font-size:.83rem;color:var(--muted,#6b6b63);margin:0 0 1rem}';
    var el = document.createElement('style');
    el.id = STYLE_ID;
    el.textContent = css;
    document.head.appendChild(el);
  }

  function el(tag, cls, text) {
    var node = document.createElement(tag);
    if (cls) node.className = cls;
    if (text != null) node.textContent = text;
    return node;
  }

  function mount(target, config) {
    var root = typeof target === 'string' ? document.querySelector(target) : target;
    if (!root) return;
    if (!config || !Array.isArray(config.questions) || !config.questions.length) return;

    injectStyles();

    var questions = config.questions;
    var index = 0;
    var picked = new Array(questions.length).fill(null);

    root.classList.add('quiz');
    root.setAttribute('role', 'group');
    root.setAttribute('aria-label', config.label || 'Проверка знаний');

    function score() {
      return picked.reduce(function (acc, value, i) {
        return acc + (value === questions[i].correct ? 1 : 0);
      }, 0);
    }

    function renderResult() {
      root.innerHTML = '';
      var s = score();
      var head = el('div', 'quiz__head');
      head.appendChild(el('span', null, 'Итог'));
      head.appendChild(el('span', null, s + ' / ' + questions.length));
      root.appendChild(head);

      var line = el('p', 'quiz__score');
      line.textContent = s === questions.length
        ? 'Всё верно — модель усвоена.'
        : s === 0
          ? 'Пока мимо. Перечитайте раздел про три вопроса.'
          : 'Частично. Разберите объяснения к промахам.';
      root.appendChild(line);

      var verdict = el('p', 'quiz__verdict');
      verdict.textContent = 'Вернитесь к этому квизу завтра — вспоминание через день '
        + 'даёт больше, чем повторение сегодня.';
      root.appendChild(verdict);

      var actions = el('div', 'quiz__actions');
      var retry = el('button', 'quiz__btn quiz__btn--ghost quiz__retry', 'Пройти заново');
      retry.type = 'button';
      retry.addEventListener('click', function () {
        index = 0;
        picked = new Array(questions.length).fill(null);
        renderQuestion();
      });
      actions.appendChild(retry);
      root.appendChild(actions);
    }

    function renderQuestion() {
      var q = questions[index];
      root.innerHTML = '';

      var head = el('div', 'quiz__head');
      head.appendChild(el('span', null, 'Вопрос ' + (index + 1) + ' из ' + questions.length));
      head.appendChild(el('span', null, 'Вспомните, не угадывайте'));
      root.appendChild(head);

      var text = el('p', 'quiz__q', q.q);
      text.id = 'quiz-q-' + index;
      root.appendChild(text);

      var list = el('ul', 'quiz__opts');
      list.setAttribute('role', 'radiogroup');
      list.setAttribute('aria-labelledby', text.id);

      var answered = picked[index] !== null;
      var buttons = [];

      q.options.forEach(function (option, i) {
        var li = el('li');
        var btn = el('button', 'quiz__opt', option);
        btn.type = 'button';
        btn.setAttribute('role', 'radio');
        btn.setAttribute('aria-checked', String(picked[index] === i));

        if (answered) {
          btn.disabled = true;
          if (i === q.correct) btn.classList.add('quiz__opt--correct');
          else if (picked[index] === i) btn.classList.add('quiz__opt--wrong');
          else btn.classList.add('quiz__opt--muted');
        }

        btn.addEventListener('click', function () {
          if (picked[index] !== null) return;
          picked[index] = i;
          renderQuestion();
        });

        buttons.push(btn);
        li.appendChild(btn);
        list.appendChild(li);
      });

      root.appendChild(list);

      var why = el('div', 'quiz__why');
      why.setAttribute('aria-live', 'polite');
      if (answered) {
        var ok = picked[index] === q.correct;
        why.innerHTML = '<strong>' + (ok ? 'Верно. ' : 'Нет. ') + '</strong>' + q.why;
      } else {
        why.hidden = true;
      }
      root.appendChild(why);

      var actions = el('div', 'quiz__actions');
      if (answered) {
        var next = el('button', 'quiz__btn',
          index === questions.length - 1 ? 'Показать итог' : 'Дальше');
        next.type = 'button';
        next.addEventListener('click', function () {
          if (index === questions.length - 1) renderResult();
          else { index += 1; renderQuestion(); }
        });
        actions.appendChild(next);
        next.focus();
      } else {
        var hint = el('span', 'quiz__verdict', 'Выберите один вариант.');
        hint.style.margin = '0';
        actions.appendChild(hint);
      }
      root.appendChild(actions);
    }

    renderQuestion();
  }

  window.Quiz = { mount: mount };
})();
