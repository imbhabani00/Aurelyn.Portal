$(function () {
    $(document).on("change", ".perm-row-all", function () {

        var row = $(this).closest("tr");
        var isChecked = $(this).is(":checked");

        row.find(".perm-check:not(:disabled)").prop("checked", isChecked);

    });

    $(document).on("change", ".perm-check", function () {

        var row = $(this).closest("tr");

        if (!row.length) return;

        var boxes = row.find(".perm-check:not(:disabled)");
        var selectAll = row.find(".perm-row-all");

        if (selectAll.length) {
            selectAll.prop(
                "checked",
                boxes.length > 0 &&
                boxes.filter(":checked").length === boxes.length
            );
        }

    });

    $(document).on("submit", "#permissionsSaveForm", function (e) {

        e.preventDefault();

        var button = $("#permissionsSaveBtn");

        if (button.prop("disabled")) return;

        setButtonLoading(button, true, "Saving...");

        $.ajax({
            url: "/RolesPermission/SavePermissions",
            type: "POST",
            data: new FormData(this),
            processData: false,
            contentType: false,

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

                showError("Unable to save permissions. Please try again.");

            }
        });

    });

});
