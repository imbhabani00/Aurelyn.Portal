$(document).on("submit", "#roleActiveInactiveForm", function (e) {
    e.preventDefault();

    var button = $("#roleActiveInactiveBtn");

    var roleId = $("#RoleId").val();
    var isActive = $("#roleNewIsActive").val();

    console.log("RoleId:", roleId);
    console.log("IsActive:", isActive);

    setButtonLoading(button, true, "Processing...");

    $.ajax({
        url: "/RolesPermission/ActiveInactive",
        type: "POST",
        data: {
            roleId: roleId,
            isActive: isActive
        },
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
            showError("Unable to update role status. Please try again.");
        }
    });
});