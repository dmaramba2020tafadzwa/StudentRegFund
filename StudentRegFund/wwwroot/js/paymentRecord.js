var dataTable;
jQuery(document).ready(function () {
    loadDataTable();
});

function loadDataTable() {
    dataTable = $('#tblData').DataTable({
        "ajax": { url: '/PaymentRecord/getall' },
        "columns": [
            { data: 'fullName', "width": "20%" },
            { data: 'regNo', "width": "20%" },
            { data: 'amount', "width": "15%" },
            { data: 'ecocashNumber', "width": "20%" },
            { data: 'bankAccount', "width": "20%" },
            {
                data: 'id',
                "render": function (data) {
                    return `<div class="w-75 btn-group" role="group">                     
                     <a onClick=Delete('/PaymentRecord/delete/${data}') class="text-danger mx-2"> <i class="fa fa-trash"></i> </a>
                    </div>`
                },
                "width": "5%"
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