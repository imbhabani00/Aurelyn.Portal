$(document).ready(function () {
    AppointmentsList();
});

function AppointmentsList() {
    let pageNumber = $("#hdn_AppointmentPage").val();
    let pageSize = $("#hdn_AppointmentPageSize").val();
    let searchString = $("#appointmentSearchInput").val();
    let sortParameter = $("#hdn_AppointmentSortParameter").val();
    let sortDirection = $("#hdn_AppointmentSortDirection").val();

    $("#appointmentsList .lm-table-wrap").addClass("is-loading");
    $.ajax({
        url: '/Appointment/List',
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
            $("#appointmentsList").html(response);
        },
        error: function (xhr, status, error) {
            $("#appointmentsList .lm-table-wrap").removeClass("is-loading");
            if (window.toastr) {
                toastr.error("Unable to load appointments. Please try again.");
            }
        }
    });
}

$(document).on("input", "#appointmentSearchInput", function () {
    $("#hdn_AppointmentPage").val(1);
    clearTimeout(window.appointmentSearchTimer);
    window.appointmentSearchTimer = setTimeout(AppointmentsList, 400);
});

$(document).on("click", "#appointmentsList th.sortable", function () {
    let column = $(this).data("sort");
    let currentColumn = $("#hdn_AppointmentSortParameter").val();
    let currentDirection = ($("#hdn_AppointmentSortDirection").val() || "ASC").toUpperCase();

    let newDirection = (column === currentColumn && currentDirection === "ASC") ? "DESC" : "ASC";

    $("#hdn_AppointmentSortParameter").val(column);
    $("#hdn_AppointmentSortDirection").val(newDirection);
    $("#hdn_AppointmentPage").val(1);
    AppointmentsList();
});

$(document).on("click", ".lm-page-link", function (e) {
    e.preventDefault();
    let pageNumber = $(this).data("page");
    if (!pageNumber || $(this).closest("li").hasClass("disabled")) {
        return;
    }
    $("#hdn_AppointmentPage").val(pageNumber);
    AppointmentsList();
});

$(document).on("change", ".lm-page-size", function () {
    let selectedSize = $(this).val();
    $("#hdn_AppointmentPageSize").val(selectedSize);
    $("#hdn_AppointmentPage").val(1);
    AppointmentsList();
});