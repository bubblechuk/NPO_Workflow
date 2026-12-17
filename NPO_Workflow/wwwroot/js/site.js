const antiforgeryToken = $('#antiforgery-token input[name="__RequestVerificationToken"]').val();

$.ajaxSetup({
    headers: {
        'RequestVerificationToken': antiforgeryToken
    }
});

$(document).ready(() => {
    const controller = $("#crud-container").data("controller");
    const isCalendarReadOnly = $("#crud-container").data("readonly") === true;

    $('#btn-crud-create').click(function () {
        const url = '/' + controller + '/Create';
        const title = $('#crud-container').data('create-title') || 'Новая запись';

        $('#modalTitle').text(title);

        $('#modalBodyContainer').load(url, function () {
            $('#createModal').modal('show');
        });
    });

    $('#crud-container').on('click', '.btn-crud-modal', function (e) {
        e.stopPropagation();

        const action = $(this).data('action');
        const id = $(this).data('id');
        const title = $(this).data('title') || 'Окно редактирования';
        const url = '/' + controller + '/' + action + (id ? '/' + id : '');
        $('#modalTitle').text(title);
        $('#modalBodyContainer').load(url, function () {
            $('#createModal').modal('show');
        });
    });

    $('.tbody-users').on('click', '.btn-crud-toggle', function (e) {
        e.stopPropagation();

        const userId = $(this).data('id');
        const isActive = $(this).data('active') === true || $(this).data('active') === 'True';
        const action = isActive ? 'заблокировать' : 'разблокировать';
        
        if (!confirm(`Вы уверены, что хотите ${action} пользователя?`)) {
            return;
        }
        console.log(userId + " " + isActive + " " + action);
        $.ajax({
            url: '/' + controller + '/ToggleActive',
            type: 'POST',
            data: { id: userId },
            success: function () {
                window.location.reload();
            },
            error: function (xhr) {
                const errorMessage = xhr.responseJSON?.message || xhr.responseText || 'Не удалось изменить статус пользователя.';
                alert(xhr.responseJSON?.message);
                alert(xhr.responseText);
            }
        });
    });

    $('#createModal').on('submit', 'form', function (e) {
        e.preventDefault();

        const $form = $(this);
        const url = $form.attr('action');
        const currentUrl = window.location.href;
        const formData = $form.serialize();

        let requestUrl = url;

        if (currentUrl.includes("Technologies/Operations")) {
            requestUrl += '?techid=' + currentUrl.split("/")[5];
        }

        $.ajax({
            url: requestUrl,
            type: 'POST',
            data: formData,
            success: function (response) {
                if (response && response.indexOf('<form') !== -1) {
                    $('#modalBodyContainer').html(response);

                    const $newForm = $('#modalBodyContainer').find('form');

                    if (typeof $.validator !== 'undefined' && $.validator.unobtrusive) {
                        $.validator.unobtrusive.parse($newForm);
                    }
                } else {
                    $('#createModal').modal('hide');
                    window.location.reload();
                }
            },
            error: function (xhr, status, error) {
                const errorMessage = xhr.responseText || error;
                alert("Ошибка при отправке данных: " + errorMessage);
            }
        });
    });
});
