(function initUserInvite() {

    const $form = $("#userInviteForm");

    function initValidation() {
        $form.removeData("validator").removeData("unobtrusiveValidation");
        $.validator.unobtrusive.parse($form);
        $form.validate().settings.ignore = ":disabled";
    }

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
                .forEach(input => input.disabled = true);
        });

        const selectedOption = roleDropdown.options[roleDropdown.selectedIndex];
        if (!selectedOption || !selectedOption.value) return;

        const roleCode = $(selectedOption).data("code")?.trim().toUpperCase();
        const selectedSection = roleSections[roleCode];
        if (!selectedSection) return;

        selectedSection.classList.remove("d-none");
        selectedSection.querySelectorAll("input, select, textarea")
            .forEach(input => input.disabled = false);
    }

    function fillDropdown(selector, url, params) {
        const $select = $(selector).html('<option value="">Select</option>');
        if (!url) return;

        $.getJSON(url, params)
            .done(items => items.forEach(x => $select.append(new Option(x.name, x.id))))
            .fail(() => showError("Unable to load the list. Please try again."));
    }

    // Remove handlers left from the last time the popup was opened
    $(document).off(".invite");

    $(document).on("change.invite", "#RoleId", showRoleSection);

    $(document).on("change.invite", "#userInviteForm select", function () {
        $(this).valid();
    });

    $(document).on("change.invite", "#StateId", function () {
        const stateId = this.value;
        fillDropdown("#DistrictId", stateId && "/LookUp/GetDistricts", { stateId });
        fillDropdown("#CityId");
    });

    $(document).on("change.invite", "#DistrictId", function () {
        const districtId = this.value;
        fillDropdown("#CityId", districtId && "/LookUp/GetCities", { districtId });
    });

    $(document).on("submit.invite", "#userInviteForm", function (e) {
        e.preventDefault();

        const $currentForm = $(this);
        if (!$currentForm.valid()) return;

        const button = $("#userInviteBtn");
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

    initValidation();
    showRoleSection();
    fillDropdown("#StateId", "/LookUp/GetStates");
    fillDropdown("#DistrictId");
    fillDropdown("#CityId");
})();