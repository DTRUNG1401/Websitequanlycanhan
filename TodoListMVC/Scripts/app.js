(function ($) {
    'use strict';

    $(document).on('submit', 'form[data-confirm]', function (e) {
        if (!window.confirm($(this).attr('data-confirm'))) {
            e.preventDefault();
        }
    });

    $(document).on('change', 'select[data-auto-submit], input[data-auto-submit]', function () {
        if (this.form) {
            this.form.submit();
        }
    });

    $(document).on('keydown', function (e) {
        if (e.key !== 'n' || e.ctrlKey || e.metaKey || e.altKey) {
            return;
        }
        var tag = (e.target.tagName || '').toLowerCase();
        if (tag === 'input' || tag === 'textarea' || tag === 'select' || e.target.isContentEditable) {
            return;
        }
        var $quick = $('[data-quick-add]');
        if ($quick.length) {
            e.preventDefault();
            $quick.trigger('focus');
        }
    });

    // Thêm nhanh: không gửi khi chưa nhập tên
    $(document).on('submit', '.quick-add', function (e) {
        var $title = $(this).find('[data-quick-add]');
        if ($.trim($title.val()) === '') {
            e.preventDefault();
            $title.trigger('focus');
        }
    });
})(jQuery);
