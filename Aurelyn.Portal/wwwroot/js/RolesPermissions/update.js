$(document).on("change", "#RoleTypeId", function () {
    debugger
    $(this).valid();
});

$(document).on("submit", "#roleUpdateForm", function (e) {
    debugger
    e.preventDefault();
    var form = $(this);
    var button = $("#roleUpdateBtn");

    if (!form.valid()) return;

    setButtonLoading(button, true, "Saving...");

    $.ajax({
        url: "/RolesPermission/Update",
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
            showError("Unable to update role. Please try again.");
        }
    });
});