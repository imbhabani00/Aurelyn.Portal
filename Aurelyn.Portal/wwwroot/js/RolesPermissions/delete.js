$(document).on("submit", "#roleDeleteForm", function (e) {
    e.preventDefault();

    var button = $("#roleDeleteBtn");
    var roleId = $("#DeleteRoleId").val();

    setButtonLoading(button, true, "Deleting...");

    $.ajax({
        url: "/RolesPermission/Delete",
        type: "POST",
        data: {
            roleId: roleId
        },
        success: function (response) {
            setButtonLoading(button, false);

            if (response.status === true) {
                showSuccess(response.message);
                closePopup();
                RolesPermissionList();
            }
            else {
                showError(response.message);
            }
        },
        error: function () {
            setButtonLoading(button, false);
            showError("Unable to delete role. Please try again.");
        }
    });
});