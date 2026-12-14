$(document).ready(function () {
    UsersList();
});

function UsersList() {
    let pageNumber = $("#hdn_UserPage").val();
    let pageSize = $("#hdn_UserPageSize").val();
    let searchString = $("#userSearchInput").val();
    let sortParameter = $("#hdn_UserSortParameter").val();
    let sortDirection = $("#hdn_UserSortDirection").val();

    $("#usersList .lm-table-wrap").addClass("is-loading");
    $.ajax({
        url: '/User/List',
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
            $("#usersList").html(response);
        },
        error: function (xhr, status, error) {
            $("#usersList .lm-table-wrap").removeClass("is-loading");
            if (window.toastr) {
                toastr.error("Unable to load users. Please try again.");
            }
        }
    });
}

$(document).on("input", "#userSearchInput", function () {
    $("#hdn_UserPage").val(1);
    clearTimeout(window.userSearchTimer);
    window.userSearchTimer = setTimeout(UsersList, 400);
});

$(document).on("click", "#usersList th.sortable", function () {
    let column = $(this).data("sort");
    let currentColumn = $("#hdn_UserSortParameter").val();
    let currentDirection = ($("#hdn_UserSortDirection").val() || "ASC").toUpperCase();

    let newDirection = (column === currentColumn && currentDirection === "ASC") ? "DESC" : "ASC";

    $("#hdn_UserSortParameter").val(column);
    $("#hdn_UserSortDirection").val(newDirection);
    $("#hdn_UserPage").val(1);
    UsersList();
});

$(document).on("click", ".lm-page-link", function (e) {
    e.preventDefault();
    let pageNumber = $(this).data("page");
    if (!pageNumber || $(this).closest("li").hasClass("disabled")) {
        return;
    }
    $("#hdn_UserPage").val(pageNumber);
    UsersList();
});

$(document).on("change", ".lm-page-size", function () {
    let selectedSize = $(this).val();
    $("#hdn_UserPageSize").val(selectedSize);
    $("#hdn_UserPage").val(1);
    UsersList();
});