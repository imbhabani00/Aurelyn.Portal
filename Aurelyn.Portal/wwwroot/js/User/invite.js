(function initUserInvite() {

    function showRoleSection() {
        const roleDropdown = document.getElementById("RoleId");
        if (!roleDropdown) return;
        const roleSections = {
            DOCTOR: document.getElementById("doctorFields"),
            PATIENT: document.getElementById("patientFields"),
            RECEPTIONIST: document.getElementById("receptionistFields")
        };
        Object.values(roleSections).forEach(section => {
            if (!section) return;
            section.classList.add("d-none");
            section.querySelectorAll("input, select, textarea")
                .forEach(input => {
                    input.disabled = true;
                });
        });

        const selectedOption =
            roleDropdown.options[roleDropdown.selectedIndex];
        if (!selectedOption || !selectedOption.value) return;
        const roleCode = selectedOption.dataset.code
            ?.trim()
            .toUpperCase();
        const selectedSection = roleSections[roleCode];
        if (!selectedSection) return;
        selectedSection.classList.remove("d-none");
        selectedSection.querySelectorAll("input, select, textarea")
            .forEach(input => {
                input.disabled = false;
            });
    }

    $(document).on("change", "#RoleId", function () {
        showRoleSection();
    });

    $(document).on("submit", "#userInviteForm", function (e) {
        e.preventDefault();
        var form = $(this);
        var button = $("#userInviteBtn");
        setButtonLoading(button, true, "Sending...");

        $.ajax({
            url: "/User/Invite",
            type: "POST",
            data: new FormData(this),
            contentType: false,
            processData: false,
            success: function (response) {
                setButtonLoading(button, false);
                if (response.status === true) {
                    showSuccess(response.message);
                    closePopup();
                    UsersList();

                } else {
                    showError(response.message);
                }
            },

            error: function () {
                setButtonLoading(button, false);
                showError("Unable to send invitation. Please try again.");
            }
        });
    });
    showRoleSection();
})();
