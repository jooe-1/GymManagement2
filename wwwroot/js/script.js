// IronYard home page behaviour: sticky nav, mobile menu, count-up numbers, live meter, scroll reveal.
(function () {
    var $ = function (s) { return document.querySelector(s); };
    var $$ = function (s) { return Array.prototype.slice.call(document.querySelectorAll(s)); };
    var reduce = window.matchMedia('(prefers-reduced-motion: reduce)').matches;

    // Nav: border appears after scrolling, menu toggle on mobile
    var nav = $('.nav');
    window.addEventListener('scroll', function () { nav.classList.toggle('stuck', window.scrollY > 8); }, { passive: true });
    var btn = $('.menu-btn'), links = $('.links');
    btn.addEventListener('click', function () {
        var open = links.classList.toggle('open');
        btn.setAttribute('aria-expanded', open);
    });
    links.addEventListener('click', function () { links.classList.remove('open'); btn.setAttribute('aria-expanded', false); });

    // Count-up for every number with data-count
    function countUp(el) {
        var end = parseInt(el.dataset.count, 10) || 0, start = performance.now(), dur = 1200;
        if (reduce) { el.textContent = end; return; }
        (function tick(now) {
            var p = Math.min(1, (now - start) / dur), eased = 1 - Math.pow(1 - p, 3);
            el.textContent = Math.round(end * eased);
            if (p < 1) requestAnimationFrame(tick);
        })(start);
    }
    $$('[data-count]').forEach(countUp);

    // Live occupancy meter (value and capacity come from data attributes, replace with @Model later)
    var now = $('.now'), meter = $('.meter i'), cap = parseInt(now.dataset.capacity, 10) || 60;
    var inside = parseInt(now.dataset.count, 10) || 0;
    setTimeout(function () { meter.style.width = Math.min(100, inside * 100 / cap) + '%'; }, 150);
    $('#cap-text').textContent = inside + ' of ' + cap + ' capacity';

    // Reveal sections as they scroll into view
    var items = $$('.reveal');
    if ('IntersectionObserver' in window && !reduce) {
        var io = new IntersectionObserver(function (entries) {
            entries.forEach(function (e) { if (e.isIntersecting) { e.target.classList.add('in'); io.unobserve(e.target); } });
        }, { threshold: .15 });
        items.forEach(function (el) { io.observe(el); });
    } else { items.forEach(function (el) { el.classList.add('in'); }); }

    $('#year').textContent = new Date().getFullYear();
})();
