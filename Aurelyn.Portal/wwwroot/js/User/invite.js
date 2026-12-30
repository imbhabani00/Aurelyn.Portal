(function initUserInvite() {

    const $form = $("#userInviteForm");
    if (!$form.length) return;

    let locations = [];

    function initValidation() {
        // Make "required" treat 0 (the Select option) as empty
        if (!$.validator.zeroAsEmpty) {
            const originalRequired = $.validator.methods.required;

            $.validator.methods.required = function (value, element, param) {
                if (element.nodeName === "SELECT" && value === "0") return false;
                return originalRequired.call(this, value, element, param);
            };

            $.validator.zeroAsEmpty = true;
        }

        $form.removeData("validator").removeData("unobtrusiveValidation");
        $.validator.unobtrusive.parse($form);
        $form.validate().settings.ignore = ":disabled";
    }

    function initLocationDropdowns() {
        if (!$.fn.select2) {
            console.error("Select2 is not loaded.");
            return;
        }
        $form.addClass("position-relative");
        $("#StateId, #DistrictId, #CityId").select2({
            width: "100%",
            dropdownParent: $form
        });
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

        // Keep child dropdowns disabled until the parent is selected
        if (!$("#StateId").val()) $("#DistrictId").prop("disabled", true);
        if (!$("#DistrictId").val()) $("#CityId").prop("disabled", true);
    }

    function fillDropdown(selector, type, parentId) {
        const $select = $(selector).html('<option value="">Select</option>');

        locations
            .filter(x =>
                String(x.locationType || x.LocationType).toUpperCase() === type &&
                (!parentId || Number(x.parentLocationId ?? x.ParentLocationId) === Number(parentId)))
            .forEach(x => $select.append(new Option(x.name || x.Name, x.id || x.Id)));

        if (type !== "STATE") $select.prop("disabled", !parentId);

        // Refresh the Select2 display
        $select.trigger("change.select2");
    }

    function validateForm($currentForm) {
        return $currentForm.valid();
    }

    $(document).off(".invite");

    $(document).on("change.invite", "#RoleId", showRoleSection);

    $(document).on("change.invite", "#userInviteForm select", function () {
        $(this).valid();
    });

    $(document).on("change.invite", "#StateId", function () {
        fillDropdown("#DistrictId", "DISTRICT", this.value);
        fillDropdown("#CityId", "CITY");
    });

    $(document).on("change.invite", "#DistrictId", function () {
        fillDropdown("#CityId", "CITY", this.value);
    });

    $(document).on("submit.invite", "#userInviteForm", function (e) {
        e.preventDefault();

        if (!validateForm($(this))) return;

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
    initLocationDropdowns();
    showRoleSection();

    $.getJSON("/LookUp/GetLocations")
        .done(response => {
            locations = response.lookUps || response.LookUps || [];
            fillDropdown("#StateId", "STATE");
        })
        .fail(() => showError("Unable to load locations."));
})();