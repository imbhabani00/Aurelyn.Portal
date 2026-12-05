$(document).on("change", ".perm-row-all", function () {
    var row = $(this).closest("tr");
    var isChecked = $(this).is(":checked");
    row.find(".perm-check:not(:disabled)")
        .prop("checked", isChecked);
});

$(document).on("change", ".perm-check", function () {
    var row = $(this).closest("tr");
    var checkboxes = row.find(".perm-check:not(:disabled)");
    var checkedCount = checkboxes.filter(":checked").length;
    row.find(".perm-row-all").prop(
        "checked",
        checkboxes.length > 0 && checkedCount === checkboxes.length
    );
});

$(document).on("submit", "#permissionsSaveForm", function (e) {
    e.preventDefault();
    var roleId = $("#RoleId").val();
    var permissionIds = $(".perm-check:checked")
        .map(function () {
            return $(this).val();
        }).get();
    permissionIds = permissionIds.join(",");
    button = $("#permissionsSaveBtn");
    if (button.prop("disabled")) return;
    setButtonLoading(button, true, "Saving...");
    $.ajax({
        url: "/RolesPermission/PermissionsSave",
        type: "POST",
        data: {
            RoleId: roleId,
            PermissionIds: permissionIds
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
        error: function (xhr) {

            setButtonLoading(button, false);

            showError("Unable to save permissions. Please try again.");
        }
    });
});