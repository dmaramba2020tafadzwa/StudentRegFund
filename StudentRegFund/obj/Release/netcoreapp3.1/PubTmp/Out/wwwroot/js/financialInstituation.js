var dataTable;
jQuery(document).ready(function () {
    loadDataTable();
});

function loadDataTable() {
    dataTable = $('#tblData').DataTable({
        "ajax": { url: '/FinancialInstitution/getall' },
        "columns": [
            { data: 'name', "width": "70%" },
            {
                data: 'financialAidCapability',
                "width": "20%",
                "render": function (data) {
                    return data === true ? '<span class="blue-tick"><i class="fa fa-check-circle" style="color: green; font-size: 24px;"></i></span>' : '<span class="red-x"><i class="fa fa-close" style="color: red; font-size: 24px;"></i></span>';
                },
            },
            
            {
                data: 'id',
                "render": function (data) {
                    return `<div class="w-75 btn-group" role="group">
                     <a href="/FinancialInstitution/Edit?id=${data}" class="text-secondary mx-2"> <i class="fa fa-pencil"></i> </a>
                       <a href="/FinancialInstitution/Details?id=${data}" class="text-success mx-2"> <i class="fa fa-list-ul"></i> </a>
                     <a onClick=Delete('/FinancialInstitution/delete/${data}') class="text-danger mx-2"> <i class="fa fa-trash"></i> </a>
                    </div>`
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