$(document).ready(function () {
    $(document).on("submit", "#rolesSaveForm", function (e) {
        e.preventDefault();
        SaveRole();
    });
});

function SaveRole() {

    var form = $("#rolesSaveForm");
    var formData = new FormData(form[0]);
    var button = form.find('button[type="submit"]');

    setButtonLoading(button, true, "Saving...");

    $.ajax({
        url: "/RolesPermission/Create",
        type: "POST",
        data: formData,
        contentType: false,
        processData: false,
        headers: {
            RequestVerificationToken: getAntiForgeryToken(form),
            Authorization: "Bearer " + getAccessToken()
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
        error: function (xhr) {

            setButtonLoading(button, false);

            console.log(xhr.responseText);
            showError("Unable to save role. Please try again.");
        }
    });
}