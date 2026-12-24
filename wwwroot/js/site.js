// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.

// Gallery lightbox: populate the Bootstrap modal from the clicked photo card.
document.addEventListener('DOMContentLoaded', function () {
    var lightbox = document.getElementById('galleryLightbox');
    if (!lightbox) return;
    lightbox.addEventListener('show.bs.modal', function (event) {
        var card = event.relatedTarget;
        if (!card) return;
        var image = document.getElementById('galleryLightboxImage');
        image.src = card.getAttribute('data-gallery-image') || '';
        image.alt = card.getAttribute('data-gallery-title') || 'Parasmani Classes gallery photo';
        document.getElementById('galleryLightboxTitle').textContent = card.getAttribute('data-gallery-title') || 'Gallery';
        document.getElementById('galleryLightboxCaption').textContent = card.getAttribute('data-gallery-caption') || '';
    });
});

// 3D tilt + scroll reveal
document.addEventListener('DOMContentLoaded', function () {
    if (window.matchMedia('(prefers-reduced-motion: reduce)').matches) return;
    document.querySelectorAll('.tilt, .course-card, .google-review-card, .gallery-card').forEach(function (el) {
        el.addEventListener('mousemove', function (e) {
            var r = el.getBoundingClientRect();
            var x = (e.clientX - r.left) / r.width - .5, y = (e.clientY - r.top) / r.height - .5;
            el.style.transform = 'perspective(900px) rotateY(' + (x * 12) + 'deg) rotateX(' + (-y * 12) + 'deg) translateY(-6px)';
        });
        el.addEventListener('mouseleave', function () { el.style.transform = ''; });
    });
    var io = new IntersectionObserver(function (es) {
        es.forEach(function (e) { if (e.isIntersecting) { e.target.classList.add('in'); io.unobserve(e.target); } });
    }, { threshold: .12 });
    document.querySelectorAll('.course-card, .google-review-card, .gallery-card, .result-card, .section-title').forEach(function (el) {
        el.classList.add('reveal'); io.observe(el);
    });
});
