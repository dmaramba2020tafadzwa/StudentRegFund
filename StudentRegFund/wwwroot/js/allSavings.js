var dataTable;
jQuery(document).ready(function () {
    loadDataTable();
});

function loadDataTable() {
    dataTable = $('#tblData').DataTable({
        "ajax": { url: '/Saving/getAllSavings' },
        "columns": [
            { data: 'studentName', "width": "20%" },          
            { data: 'fundAmountInRTG', "width": "10%" },
            { data: 'fundAmountInUSD', "width": "10%" },        
            { data: 'totalBalance', "width": "55%" },        
            {
                data: 'id',
                "render": function (data) {
                    return `<div class="w-75 btn-group" role="group">                     
                     <a onClick=Delete('/Saving/delete/${data}') class="text-danger mx-2"> <i class="fa fa-trash"></i> </a>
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