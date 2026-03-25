var dataTable;
jQuery(document).ready(function () {
    loadDataTable();
});
function loadDataTable() {
    var isAuthenticated = $('#tblData').data('authenticated');
    var userEmail = $('#tblData').data('user-email');
    dataTable = $('#tblData').DataTable({
        "ajax": { url: '/Student/getall' },
        "columns": [
            { data: 'firstName', "width": "20%" },
            { data: 'lastName', "width": "20%" },
            { data: 'email', "width": "20%" },
            { data: 'level', "width": "10%" },
            { data: 'studentRegNo', "width": "10%" },           
            {
                data: 'studentStatus',
                "width": "10%",
                "render": function (data) {
                    return data === true ? '<span class="blue-tick"><i class="fa fa-check-circle" style="color: green; font-size: 24px;"></i></span>' : '<span class="red-x"><i class="fa fa-close" style="color: red; font-size: 24px;"></i></span>';
                },
            },
            {
                data: 'id',
                "render": function (data) {
                    if (isAuthenticated && userEmail == "admin@gmail.com") {
                        return `<div class="w-75 btn-group" role="group">                                   
                       <a href="/Student/Details?id=${data}" class="text-success mx-2"> <i class="fa fa-list-ul"></i> </a>
                     <a onClick=Delete('/Student/delete/${data}') class="text-danger mx-2"> <i class="fa fa-trash"></i> </a>
                    </div>`
                    }
                    else {
                        return `<div class="w-75 btn-group" role="group">
                           <a href="/Student/Details?id=${data}" class="text-success mx-2"> <i class="fa fa-list-ul"></i> </a>
                             </div>`
					}
                   
                },
                "width": "10%"
            }
        ]
    });
}

function Delete(url) {
    Swal.fire({
        title: 'Are you sure?',
        text: "You won't be able to revert this!",
        icon: 'warning',
        showCancelButton: true,
        confirmButtonColor: '#3085d6',
        cancelButtonColor: '#d33',
        confirmButtonText: 'Yes, delete it!'
    }).then((result) => {
        if (result.isConfirmed) {
            $.ajax({
                url: url,
                type: 'DELETE',
                success: function (data) {
                    dataTable.ajax.reload();
                    toastr.success(data.message);
                }
            })
        }
    })
}