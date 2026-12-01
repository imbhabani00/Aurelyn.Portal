$(document).ready(function () {
    RolesPermissionList();
});

function RolesPermissionList() {
    let pageNumber = $("#hdn_RolePage").val();
    let pageSize = $("#hdn_RolePageSize").val(); 

    let searchString = $("#rolesSearchInput").val();
    let sortParameter = $("#hdn_RoleSortParameter").val();
    let sortDirection = $("#hdn_RoleSortDirection").val();

    $("#rolesPermissionsList .lm-table-wrap").addClass("is-loading");
    console.log("AJAX PageSize:", pageSize);
    $.ajax({
        url: '/RolesPermission/GetRolesPermissions',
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
            $("#rolesPermissionsList").html(response);
            updateRoleSortIndicators();
        },
        error: function (xhr, status, error) {
            $("#rolesPermissionsList .lm-table-wrap").removeClass("is-loading");
            if (window.toastr) {
                toastr.error("Unable to load roles. Please try again.");
            }
            console.log("Error fetching roles: " + error);
        }
    });
}

// Highlight the active sort column (the partial is re-rendered on every load)
function updateRoleSortIndicators() {
    let sortParameter = $("#hdn_RoleSortParameter").val();
    let sortDirection = ($("#hdn_RoleSortDirection").val() || "ASC").toUpperCase();

    $("#rolesPermissionsList th.sortable")
        .removeClass("sorted-asc sorted-desc")
        .filter(function () { return $(this).data("sort") === sortParameter; })
        .addClass(sortDirection === "ASC" ? "sorted-asc" : "sorted-desc");
}

// Search (debounced)
$(document).on("input", "#rolesSearchInput", function () {
    $("#hdn_RolePage").val(1);
    clearTimeout(window.rolesSearchTimer);
    window.rolesSearchTimer = setTimeout(RolesPermissionList, 400);
});

// Sorting: same column toggles direction, new column starts ASC
$(document).on("click", "#rolesPermissionsList th.sortable", function () {
    let column = $(this).data("sort");
    let currentColumn = $("#hdn_RoleSortParameter").val();
    let currentDirection = ($("#hdn_RoleSortDirection").val() || "ASC").toUpperCase();

    let newDirection = (column === currentColumn && currentDirection === "ASC") ? "DESC" : "ASC";

    $("#hdn_RoleSortParameter").val(column);
    $("#hdn_RoleSortDirection").val(newDirection);
    $("#hdn_RolePage").val(1);
    RolesPermissionList();
});

// Pagination
$(document).on("click", ".lm-page-link", function (e) {
    e.preventDefault();
    let pageNumber = $(this).data("page");
    if (!pageNumber || $(this).closest("li").hasClass("disabled")) {
        return;
    }
    $("#hdn_RolePage").val(pageNumber);
    RolesPermissionList();
});

$(document).on("change", ".lm-page-size", function () {
    let selectedSize = $(this).val();
    $("#hdn_RolePageSize").val(selectedSize);
    $("#hdn_RolePage").val(1);
    RolesPermissionList();
});