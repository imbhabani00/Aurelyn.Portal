$(document).on("change", "#RoleTypeId", function () {
    $(this).valid();
});

$(document).on("submit", "#rolesSaveForm", function (e) {
    e.preventDefault();
    var form = $(this);
    var button = $("#roleSaveBtn");

    if (!form.valid()) return;

    setButtonLoading(button, true, "Saving...");

    $.ajax({
        url: "/RolesPermission/Create",
        type: "POST",
        data: new FormData(this),
        contentType: false,
        processData: false,
        success: function (response) {
            setButtonLoading(button, false);
            if (response.status === true) {
                showSuccess(response.message);
                closePopup();
                RolesPermissionList();
            } else {
                showError(response.message);
            }
        },
        error: function () {
            setButtonLoading(button, false);
            showError("Unable to save role. Please try again.");
        }
    });
});