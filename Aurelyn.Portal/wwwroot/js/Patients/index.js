$(document).ready(function () {
    PatientsList();
});

function PatientsList() {
    let pageNumber = $("#hdn_PatientPage").val();
    let pageSize = $("#hdn_PatientPageSize").val();
    let searchString = $("#patientSearchInput").val();
    let sortParameter = $("#hdn_PatientSortParameter").val();
    let sortDirection = $("#hdn_PatientSortDirection").val();

    $("#patientsList .lm-table-wrap").addClass("is-loading");
    $.ajax({
        url: '/Patient/List',
        type: 'GET',
        data: {
            PageNumber: pageNumber,
            PageSize: pageSize,
            SearchString: searchString,
            SortParameter: sortParameter,
            SortDirection: sortDirection
        },
        cache: false,
        success: function (response) {
            $("#patientsList").html(response);
        },
        error: function (xhr, status, error) {
            $("#patientsList .lm-table-wrap").removeClass("is-loading");
            if (window.toastr) {
                toastr.error("Unable to load patients. Please try again.");
            }
        }
    });
}

$(document).on("input", "#patientSearchInput", function () {
    $("#hdn_PatientPage").val(1);
    clearTimeout(window.patientSearchTimer);
    window.patientSearchTimer = setTimeout(PatientsList, 400);
});

$(document).on("click", "#patientsList th.sortable", function () {
    let column = $(this).data("sort");
    let currentColumn = $("#hdn_PatientSortParameter").val();
    let currentDirection = ($("#hdn_PatientSortDirection").val() || "ASC").toUpperCase();

    let newDirection = (column === currentColumn && currentDirection === "ASC") ? "DESC" : "ASC";

    $("#hdn_PatientSortParameter").val(column);
    $("#hdn_PatientSortDirection").val(newDirection);
    $("#hdn_PatientPage").val(1);
    PatientsList();
});

$(document).on("click", ".lm-page-link", function (e) {
    e.preventDefault();
    let pageNumber = $(this).data("page");
    if (!pageNumber || $(this).closest("li").hasClass("disabled")) {
        return;
    }
    $("#hdn_PatientPage").val(pageNumber);
    PatientsList();
});

$(document).on("change", ".lm-page-size", function () {
    let selectedSize = $(this).val();
    $("#hdn_PatientPageSize").val(selectedSize);
    $("#hdn_PatientPage").val(1);
    PatientsList();
});