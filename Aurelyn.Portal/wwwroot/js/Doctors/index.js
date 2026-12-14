$(document).ready(function () {
    DoctorsList();
});

function DoctorsList() {
    let pageNumber = $("#hdn_DoctorPage").val();
    let pageSize = $("#hdn_DoctorPageSize").val();
    let searchString = $("#doctorsSearchInput").val();
    let sortParameter = $("#hdn_DoctorSortParameter").val();
    let sortDirection = $("#hdn_DoctorSortDirection").val();

    $("#doctorsList .lm-table-wrap").addClass("is-loading");
    $.ajax({
        url: '/Doctor/List',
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
            $("#doctorsList").html(response);
        },
        error: function (xhr, status, error) {
            $("#doctorsList .lm-table-wrap").removeClass("is-loading");
            if (window.toastr) {
                toastr.error("Unable to load doctors. Please try again.");
            }
        }
    });
}

$(document).on("input", "#doctorsSearchInput", function () {
    $("#hdn_DoctorPage").val(1);
    clearTimeout(window.doctorSearchTimer);
    window.doctorSearchTimer = setTimeout(DoctorsList, 400);
});

$(document).on("click", "#doctorsList th.sortable", function () {
    let column = $(this).data("sort");
    let currentColumn = $("#hdn_DoctorSortParameter").val();
    let currentDirection = ($("#hdn_DoctorSortDirection").val() || "ASC").toUpperCase();

    let newDirection = (column === currentColumn && currentDirection === "ASC") ? "DESC" : "ASC";

    $("#hdn_DoctorSortParameter").val(column);
    $("#hdn_DoctorSortDirection").val(newDirection);
    $("#hdn_DoctorPage").val(1);
    DoctorsList();
});

$(document).on("click", ".lm-page-link", function (e) {
    e.preventDefault();
    let pageNumber = $(this).data("page");
    if (!pageNumber || $(this).closest("li").hasClass("disabled")) {
        return;
    }
    $("#hdn_DoctorPage").val(pageNumber);
    DoctorsList();
});

$(document).on("change", ".lm-page-size", function () {
    let selectedSize = $(this).val();
    $("#hdn_DoctorPageSize").val(selectedSize);
    $("#hdn_DoctorPage").val(1);
    DoctorsList();
});