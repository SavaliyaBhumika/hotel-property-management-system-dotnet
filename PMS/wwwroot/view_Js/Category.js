let baseURL = getBaseURL();
let tokenvalue = getToken();


$(window).on('load', function () {
    categoryList();
});

function categoryList() {
    BindSkeleton('line', $("#CategoryDatatable").parent());
    let data = {
        CompanyID: getEncryptedCompanyID(),
        PropertyID: gePropertyID(),
        PageNum: 1,
        PageSize: 10
    }
    $.ajax({
        type: "POST",
        data: JSON.stringify(data),
        url: `${baseURL}/Category/GetCategoryList`,
        contentType: "application/json;charset=utf-8",
        dataType: "json",
        headers: {
            'Authorization': 'Bearer ' + tokenvalue
        },
        success: function (data) {
            if (data.statusCode == 401) {
                UnAuthorized();
            }
            else {
                RemoveSkeleton($("#CategoryDatatable").parent());
                if (data != null && data.data.length > 0) {
                    var dataArray = [];
                    for (key in data.data) {

                        let RawNo = parseInt(key) + 1;
                        var ActionToAppend = "";
                        var CircleToAppend = "";

                        if (data.data[key].status_Term == 'Active') {
                            CircleToAppend += "<label class='switch'><input type='checkbox' onclick=UpdateStatus('" + data.data[key].categoryID + "',this) id='" + data.data[key].categoryID + "' checked=true><span class='slider round'></span></label>";
                        }
                        else {
                            CircleToAppend += "<label class='switch'><input type='checkbox' onclick=UpdateStatus('" + data.data[key].categoryID + "',this) id='status_Term' ><span class='slider round'></span></label>";
                        }

                        ActionToAppend += '<a class="btn table-btns table-update-button" onclick="openModal(\'' + data.data[key].categoryID + '\',\'' + false + '\')"></a> <a class="btn table-btns table-delete-button" id="itemObject_' + key + '" data-itemObject=' + JSON.stringify(data.data[key]) + ' onclick="DeleteCategory( event  ,\'' + data.data[key].categoryID + '\',\'' + data.data[key].categoryName + '\',\'' + data.data[key].updateLog + '\',\'' + key + '\')"></a >'; /*<a class="btn table-btns table-view-button"></a > ';*/
                        dataArray.push({ "Rownumber": RawNo, "code": data.data[key].code, "ctegoryname": data.data[key].categoryName, "refCategoryID": data.data[key].refCategoryName, "status": CircleToAppend, "Action": ActionToAppend });

                    }

                    $('#CategoryDatatable').DataTable({
                        data: dataArray,
                        columns: [
                            { "data": "Rownumber" },
                            { "data": "code" },
                            { "data": "ctegoryname" },
                            { "data": "refCategoryID" },
                            { "data": "status" },
                            {
                                "data": "Action",
                                className: "text-align-right",
                                //defaultContent: '<a class="btn btn-primary pull-right" onclick = openModal("' + data.companyID + '","' + data.eMailTemplateID +'")>Update</a> <a class="btn btn-danger pull-right">Delete</a> ',
                                orderable: false
                            }
                        ],
                        retrieve: true,
                    });
                }
                else {
                    $('#CategoryDatatable').hide();

                    $('#norecoadpage').removeClass('hide');
                }
                let actionLogData = {
                    CompanyID: getEncryptedCompanyID(),
                    PropertyID: gePropertyID(),
                    UserID: getUserID(),
                    PageURL: window.location.href,
                    AssociationType_Term: 'Category',
                    OperationType_Term: 'SELECT',
                    EntityName: 'mst_category',
                    APIName: `${baseURL}/Category/GetCategoryList`,
                    MethodName: 'mst_category_GetList',
                    Narration: 'Get List of Category'
                }
                actionLog(actionLogData);
            }


        },
        error: function (response) {
            //toastr.error('Error', response);
            notify("error", "Error", response.message);
            RemoveSkeleton($("#CategoryDatatable").parent());
        }
    });
}
function openModal(categoryId, isNew) {
    let data = {
        'companyId': getEncryptedCompanyID(),
        'propertyid': gePropertyID(),
        'categoryId': categoryId,
        'isNew': isNew
    };
    //showLoader();
    BindSkeleton('line', $("#CategoryDatatable").parent());
    $.ajax({
        type: "POST",
        url: '/Category/CategoryCreate',
        //contentType: "application/json;charset=utf-8",
        data: data,
        //datatype: "json",
        success: function (data) {
            $('#myModal').html(data);
            $("#myModal").modal('show');
            $("#frmCategory").removeData('validator');
            $("#frmCategory").removeData('unobtrusiveValidation');
            $.validator.unobtrusive.parse("#frmCategory");
            if (isNew == true) {
                $("#Edit").addClass('hide');
                $("#Add").removeClass('hide');
            }
            else {
                $("#Add").addClass('hide');
                $("#Edit").removeClass('hide');
            }
            //hideLoader();
            RemoveSkeleton($("#CategoryDatatable").parent());
        },
        error: function () {
            notify("error", "Error", "Contain Load Fail");
            RemoveSkeleton($("#CategoryDatatable").parent());
            //hideLoader();
        }
    });
}
function closeModal() {
    $('#myModal').html('');
    $("#myModal").modal('hide');
}

function submitCategory(isSaveNew) {
    $("#PropertyID").val(gePropertyID());
    $("#CompanyID").val(getEncryptedCompanyID());

    var form = $("#frmCategory")[0];
    var input = new FormData(form);
    var newjsonobj = [].reduce.call(document.forms['frmCategory'].elements, (a, b) => (a[b.name] = b.value, a), {});
    delete newjsonobj.jsonOldData;
    var json = JSON.stringify(newjsonobj, 0, 4);
    let categoryId = $("#CategoryID").val();
    //data.push('CompanyID': getEncryptedCompanyID());
    if ($("#frmCategory").valid()) {
        if (isSaveNew) {
            showSpinner("#saveNewCategory");
            $('#saveCategory').prop('disabled', true);
        }
        else {
            showSpinner("#saveCategory");
            $('#saveNewCategory').prop('disabled', true);
        }
        if (categoryId == null || categoryId == '') {
            //showLoader();
            BindSkeleton('line', $("#CategoryDatatable").parent());
            $.ajax({
                type: "POST",
                url: `${baseURL}/Category/InsertCategory`,
                //dataType: 'json',
                //contentType: 'application/x-www-form-urlencoded; charset=UTF-8',
                processData: false,
                contentType: false,
                cache: false,
                data: input,
                headers: {
                    'Authorization': 'Bearer ' + tokenvalue
                },
                success: function (res) {
                    if (res.statusCode == 401) {
                        UnAuthorized();
                    }
                    else if (res.success) {
                        let actionData = {
                            CompanyID: getEncryptedCompanyID(),
                            PropertyID: gePropertyID(),
                            AssociationID: res.data,
                            UserID: getUserID(),
                            PageURL: window.location.href,
                            AssociationType_Term: 'Category',
                            OperationType_Term: 'INSERT',
                            EntityName: 'mst_category',
                            APIName: `${baseURL}/Category/InsertCategory`,
                            MethodName: 'mst_category_Insert',
                            NewJSON: json,
                            Narration: 'Category ' + $("#CategoryName").val() + ' is Inserted'
                        }
                        actionLog(actionData);
                        if (isSaveNew) {
                            $('#myModal form')[0].reset();
                            hideSpinner("#saveNewCategory");
                            $('#saveCategory').prop('disabled', false);
                        }
                        else {
                            closeModal();
                            //window.location.reload();
                        }
                        //hideLoader();
                        notify("success", "Success", res.message);
                        RemoveSkeleton($("#CategoryDatatable").parent());
                        $('#CategoryDatatable').DataTable().clear().destroy();
                        categoryList();
                    }
                    else {
                        //hideLoader();
                        if (isSaveNew) {
                            hideSpinner("#saveNewCategory");
                            $('#saveCategory').prop('disabled', false);
                        }
                        else {
                            hideSpinner("#saveCategory");
                            $('#saveNewCategory').prop('disabled', false);
                        }
                        RemoveSkeleton($("#CategoryDatatable").parent());
                        notify("error", "Error", res.message);
                    }
                },
                error: function (response) {
                    //hideLoader();
                    if (isSaveNew) {
                        hideSpinner("#saveNewCategory");
                        $('#saveCategory').prop('disabled', false);
                    }
                    else {
                        hideSpinner("#saveCategory");
                        $('#saveNewCategory').prop('disabled', false);
                    }
                    RemoveSkeleton($("#CategoryDatatable").parent());
                    notify("error", "Error", response.message);
                }
            });
        }
        else {
            //showLoader();
            BindSkeleton('line', $("#CategoryDatatable").parent());
            $.ajax({
                type: "POST",
                url: `${baseURL}/Category/UpdateCategory`,
                //dataType: 'json',
                //contentType: 'application/x-www-form-urlencoded; charset=UTF-8',
                processData: false,
                contentType: false,
                cache: false,
                data: input,
                headers: {
                    'Authorization': 'Bearer ' + tokenvalue
                },
                success: function (res) {
                    if (res.statusCode == 401) {
                        UnAuthorized();
                    }
                    else if (res.success) {
                        let actionData = {
                            CompanyID: getEncryptedCompanyID(),
                            PropertyID: gePropertyID(),
                            AssociationID: $("#CategoryID").val(),
                            UserID: getUserID(),
                            PageURL: window.location.href,
                            AssociationType_Term: 'Category',
                            OperationType_Term: 'UPDATE',
                            EntityName: 'mst_category',
                            APIName: `${baseURL}/Category/UpdateCategory`,
                            MethodName: 'mst_category_Update',
                            NewJSON: json,
                            OldJSON: $("#jsonOldData").val(),
                            Narration: 'Category ' + $("#CategoryName").val() + ' is Updated'
                        }
                        actionLog(actionData);
                        if (isSaveNew) {
                            $('#myModal form')[0].reset();
                            hideSpinner("#saveNewCategory");
                            $('#saveCategory').prop('disabled', false);
                        }
                        else {
                            closeModal();
                            //window.location.reload();
                        }
                        //hideLoader();
                        notify("success", "Success", res.message);
                        RemoveSkeleton($("#CategoryDatatable").parent());
                        $('#CategoryDatatable').DataTable().clear().destroy();
                        categoryList();
                    }
                    else {
                        //hideLoader();
                        if (res.statusValueCode != 1) {
                            errorMeassgaeAlert(categoryId, res.message);
                        }
                        else {
                            RemoveSkeleton($("#CategoryDatatable").parent());
                            notify("error", "Error", res.message);
                        }
                        if (isSaveNew) {
                            hideSpinner("#saveNewCategory");
                            $('#saveCategory').prop('disabled', false);
                        }
                        else {
                            hideSpinner("#saveCategory");
                            $('#saveNewCategory').prop('disabled', false);
                        }

                    }
                },
                error: function (response) {
                    //hideLoader();
                    if (isSaveNew) {
                        hideSpinner("#saveNewCategory");
                        $('#saveCategory').prop('disabled', false);
                    }
                    else {
                        hideSpinner("#saveCategory");
                        $('#saveNewCategory').prop('disabled', false);
                    }

                    RemoveSkeleton($("#CategoryDatatable").parent());
                    notify("error", "Error", response.message);
                }
            });
        }
    }

}

function errorMeassgaeAlert(categoryId, message) {
    Swal.fire({
        title: "<strong> Alert ?  </strong>",
        icon: "warning",
        html: message,
        showCloseButton: true,
        showCancelButton: true,
        focusConfirm: false,
        confirmButtonText: "Reload",
        confirmButtonAriaLabel: "Thumbs up, great!",
        cancelButtonText: "Cancel",
        cancelButtonAriaLabel: "No",
        iconColor: '#eb090b',
        customClass: {
            confirmButton: 'swal2-deny' //insert class here
        }
    }).then((result) => {
        if (result.isConfirmed) {
            openModal(categoryId, false)
        }
        else {
            $('#myModal').html('');
            $("#myModal").modal('hide');
            RemoveSkeleton($("#CategoryDatatable").parent());
            $('#CategoryDatatable').DataTable().clear().destroy();
            categoryList();
        }
    });
}


function DeleteCategory(e, categoryId, categoryName, updateLog, rowID) {
    let item = $("#itemObject_" + rowID).data("itemobject");
    e.preventDefault();
    Swal.fire({
        title: "<strong> Confirm ?  </strong>",
        icon: "question",
        html:
            "Are you sure want to delete  <b>" + categoryName + "</b> ?",
        showCloseButton: true,
        showCancelButton: true,
        focusConfirm: false,
        confirmButtonText: "Yes",
        confirmButtonAriaLabel: "Thumbs up, great!",
        cancelButtonText: "Cancel",
        cancelButtonAriaLabel: "No",
        iconColor: '#eb090b',
        customClass: {
            confirmButton: 'swal2-deny' //insert class here
        }
    }).then((result) => {
        if (result.isConfirmed) {
            if (categoryId != null && categoryId != undefined && categoryId != "") {
                $.ajax({
                    type: "GET",
                    url: `${baseURL}/Category/DeleteCategory?${$.param({ "CategoryId": categoryId, "updateLog": updateLog })}`,
                    contentType: "application/json;charset=utf-8",
                    dataType: "json",
                    cache: false,
                    beforeSend: function () {
                        //showLoader();
                        BindSkeleton('line', $("#CategoryDatatable").parent());
                    },
                    headers: {
                        'Authorization': 'Bearer ' + tokenvalue
                    },
                    success: function (res) {
                        if (res.statusCode == 401) {
                            UnAuthorized();
                        }
                        else {
                            if (res.success) {
                                notify("success", "Success", res.message);
                                let actionLogData = {
                                    CompanyID: getEncryptedCompanyID(),
                                    PropertyID: gePropertyID(),
                                    AssociationID: categoryId,
                                    UserID: getUserID(),
                                    PageURL: window.location.href,
                                    AssociationType_Term: 'Category',
                                    OperationType_Term: 'DELETE',
                                    EntityName: 'mst_category',
                                    APIName: `${baseURL}/Category/DeleteCategory`,
                                    MethodName: 'mst_category_Delete',
                                    OldJSON: JSON.stringify(item),
                                    Narration: 'categoryName ' + categoryName + ' is Deleted'
                                }
                                actionLog(actionLogData);
                                //window.location.reload();
                                RemoveSkeleton($("#CategoryDatatable").parent());
                                $('#CategoryDatatable').DataTable().clear().destroy();
                                categoryList();
                            }
                            else {
                                //hideLoader();
                                RemoveSkeleton($("#CategoryDatatable").parent());
                                notify("error", "Error", res.message);
                            }
                        }

                    },
                    error: function (err) {
                        //hideLoader();
                        RemoveSkeleton($("#CategoryDatatable").parent());
                        notify("error", "Error", err.responseText);
                    }
                });
            }
        }
    });
}

function UpdateStatus(input, checkbox) {
    let activecheck = $('#' + checkbox.id).is(':checked');
    let status_Term;
    if (activecheck == true) {
        status_Term = 'Active';
    }
    else {
        status_Term = 'Block';
    }
    let data = {
        'TableName': 'mst_category',
        'UpdateColumnName': 'Status_Term',
        'UpdateColumnValue': status_Term,
        'Primarykey': 'CategoryID',
        'PrimarykeyValue': input
    };
    $.ajax({
        type: "POST",
        url: `${baseURL}/Common/UpdateStatusTerm`,
        //dataType: 'json',
        //contentType: 'application/x-www-form-urlencoded; charset=UTF-8',
        data: data,
        headers: {
            'Authorization': 'Bearer ' + tokenvalue
        },
        success: function (data) {
            notify("success", "Success", data.message);
        },
        error: function (response) {
            notify("error", "Error", response.message);
        }
    });
}