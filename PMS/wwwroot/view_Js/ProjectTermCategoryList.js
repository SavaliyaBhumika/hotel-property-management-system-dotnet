
let baseURL = "https://localhost:44384/api/v1";
$(document).ready(function () {
    let data = {
        CompanyID: 'c64492ec-b9ff-11eb-9273-1866da8a03e9',
        PageNum: 1,
        PageSize: 10
    }
    $.ajax({
        type: "POST",
        data: JSON.stringify(data),
        url: `${baseURL}/ProjectTermCategory​/GetProjectTermCategoryList`,
        contentType: "application/json;charset=utf-8",
        dataType: "json",
        success: function (data) {
            if (data.statusCode == 401) {
                UnAuthorized();
            }
            else {
                $('#CategoryDatatable').DataTable({
                    data: data.data,
                    columns: [

                        { "data": "termCode" },
                        { "data": "termName" },
                        {
                            "data": null,
                            //className: "dt-center editor-edit",
                            defaultContent: '<a class="btn btn-primary pull-right">Update</a> <a class="btn btn-danger pull-right" onclick="DeleteCustomer(5);">Delete</a> ',
                            orderable: false
                        }
                    ],
                });
            }
           
        },
        error: function (response) {
            //toastr.error('Error', response);
            alert("Error Occure");
        }
    });
});
