let baseURL = getBaseURL();
let tokenvalue = getToken();

$(window).on('load', function () {
    //PropertyList();
    WingList();
});

function WingList() {
    BindSkeleton('line', $("#FloorDatatable").parent());
    let data = {
        CompanyID: getEncryptedCompanyID(),
        PropertyID: gePropertyID(),
        PageNum: 1,
        PageSize: 100
    }
    $.ajax({
        type: "POST",
        data: JSON.stringify(data),
        url: `${baseURL}/Wing/GetWingList`,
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
                RemoveSkeleton($("#FloorDatatable").parent());
                if (data != null && data.data.length > 0) {
                    var dataArray = [];
                    for (key in data.data) {
                        let RawNo = parseInt(key) + 1;
                        var ActionToAppend = "";
                        ActionToAppend += '<a class="btn table-btns table-update-button" onclick="openModal(\'' + data.data[key].wingID + '\',\'' + false + '\')"></a>' +
                            '<a class="btn table-btns table-delete-button" id="itemObject_' + key + '" data-itemObject=' + JSON.stringify(data.data[key]) + ' onclick="DeleteWing( event  ,\'' + data.data[key].wingID + '\',\'' + data.data[key].wingName + '\',\'' + data.data[key].updateLog + '\',\'' + key + '\')"></a> ';
                        dataArray.push({ "Rownumber": RawNo, "wingname": data.data[key].wingName, "noFloor": data.data[key].wingName, "Action": ActionToAppend });

                    }
                    $('#FloorDatatable').DataTable({
                        data: dataArray,
                        columns: [
                            { "data": "Rownumber" },
                            { "data": "wingname" },
                            {
                                "data": "noFloor",
                                className: "hide"
                            },
                            {
                                "data": "Action",
                                className: "text-align-right",
                                //defaultContent: '<a class="btn btn-primary pull-right" onclick = openModal("' + data.companyID + '","' + data.eMailTemplateID +'")>Update</a> <a class="btn btn-danger pull-right">Delete</a> ',
                                orderable: false
                            }
                        ],
                        order: [[1, 'asc']],
                        columnDefs: [
                            { orderable: false, targets: 0 },
                            { orderable: false, targets: -1 }
                        ],
                        retrieve: true,
                    });
                }
                else {
                    $('#FloorDatatable').hide();

                    $('#norecoadpage').removeClass('hide');
                }
                let actionLogData = {
                    CompanyID: getEncryptedCompanyID(),
                    PropertyID: gePropertyID(),
                    UserID: getUserID(),
                    PageURL: window.location.href,
                    AssociationType_Term: 'Wing',
                    OperationType_Term: 'SELECT',
                    EntityName: 'pro_wing',
                    APIName: `${baseURL}/Wing/GetWingList`,
                    MethodName: 'pro_wing_GetList',
                    Narration: 'Get List of wing'
                }
                actionLog(actionLogData);
            }


        },
        error: function (response) {
            //toastr.error('Error', response);
            notify("error", "Error", "Error in Datatable Load");
            RemoveSkeleton($("#FloorDatatable").parent());
        }
    });
}
function openModal(wingId, isNew) {
    let data = {
        'companyId': getEncryptedCompanyID(),
        'propertyid': gePropertyID(),
        'wingId': wingId,
        'isNew': isNew
    };
    //showLoader();
    BindSkeleton('line', $("#FloorDatatable").parent());
    $.ajax({
        type: "POST",
        url: '/Wing/WingCreate',
        //contentType: "application/json;charset=utf-8",
        data: data,
        //datatype: "json",
        success: function (data) {
            $('#myModal').html(data);
            $("#myModal").modal('show');
            $("#frmWing").removeData('validator');
            $("#frmWing").removeData('unobtrusiveValidation');
            $.validator.unobtrusive.parse("#frmWing");
            if (isNew == true) {
                $("#Edit").addClass('hide');
                $("#Add").removeClass('hide');
            }
            else {
                $("#Add").addClass('hide');
                $("#Edit").removeClass('hide');
            }
            //hideLoader();
            RemoveSkeleton($("#FloorDatatable").parent());
        },
        error: function () {
            notify("error", "Error", "Content Load Fail");
            //hideLoader();
            RemoveSkeleton($("#FloorDatatable").parent());
        }
    });
}
function closeModal() {
    $('#myModal').html('');
    $("#myModal").modal('hide');
}

function submitWing(isSaveNew) {
    var form = $("#frmWing")[0];
    //let JSONdata = $("#frmWing").serialize();
    var newjsonobj = [].reduce.call(document.forms['frmWing'].elements, (a, b) => (a[b.name] = b.value, a), {});
    delete newjsonobj.jsonOldData;
    var json = JSON.stringify(newjsonobj, 0, 4);
    var input = new FormData(form);
    let wingId = $("#WingID").val();
    //data.push('CompanyID': getEncryptedCompanyID());
    if ($("#frmWing").valid()) {
        if (isSaveNew) {
            showSpinner("#saveNewWing");
            $('#saveWing').prop('disabled', true);
        }
        else {
            showSpinner("#saveWing");
            $('#saveNewWing').prop('disabled', true);
        }
        if (wingId == null || wingId == '') {
            //showLoader();
            BindSkeleton('line', $("#FloorDatatable").parent());
            $.ajax({
                type: "POST",
                url: `${baseURL}/Wing/InsertWing`,
                dataType: 'json',
                contentType: 'application/x-www-form-urlencoded; charset=UTF-8',
                processData: false,
                contentType: false,
                cache: false,
                data: input,
                headers: {
                    'Authorization': 'Bearer ' + tokenvalue
                },
                success: function (data) {
                    if (data.statusCode == 401) {
                        UnAuthorized();
                    }
                    else if (data.success) {
                        let actionData = {
                            CompanyID: getEncryptedCompanyID(),
                            PropertyID: gePropertyID(),
                            AssociationID: data.data,
                            UserID: getUserID(),
                            PageURL: window.location.href,
                            AssociationType_Term: 'Wing',
                            OperationType_Term: 'INSERT',
                            EntityName: 'pro_wing',
                            APIName: `${baseURL}/Floor/InsertFloor`,
                            MethodName: 'pro_wing_Insert',
                            NewJSON: json,
                            Narration: 'wing ' + $("#WingName").val() + ' is Inserted'
                        }
                        actionLog(actionData);
                        if (isSaveNew) {
                            $('#myModal form')[0].reset();
                            hideSpinner("#saveNewWing");
                            $('#saveWing').prop('disabled', false);
                        }
                        else {
                            closeModal();

                            //window.location.reload();
                        }
                        //hideLoader();
                        notify("success", "Success", data.message);
                        RemoveSkeleton($("#FloorDatatable").parent());
                        $('#FloorDatatable').DataTable().clear().destroy();
                        WingList();
                    }
                    else {
                        //hideLoader();
                        if (isSaveNew) {
                            hideSpinner("#saveNewWing");
                            $('#saveWing').prop('disabled', false);
                        }
                        else {
                            hideSpinner("#saveWing");
                            $('#saveNewWing').prop('disabled', false);
                        }
                        RemoveSkeleton($("#FloorDatatable").parent());
                        notify("error", "Error", data.message);
                    }
                },
                error: function (err) {
                    //hideLoader();
                    if (isSaveNew) {
                        hideSpinner("#saveNewWing");
                        $('#saveWing').prop('disabled', false);
                    }
                    else {
                        hideSpinner("#saveWing");
                        $('#saveNewWing').prop('disabled', false);
                    }
                    RemoveSkeleton($("#FloorDatatable").parent());
                    notify("error", "Error", err.message);

                }
            });

        }
        else {
            //showLoader();
            BindSkeleton('line', $("#FloorDatatable").parent());
            $.ajax({
                type: "POST",
                url: `${baseURL}/Wing/UpdateWing`,
                dataType: 'json',
                contentType: 'application/x-www-form-urlencoded; charset=UTF-8',
                processData: false,
                contentType: false,
                cache: false,
                data: input,
                headers: {
                    'Authorization': 'Bearer ' + tokenvalue
                },
                success: function (data) {
                    if (data.statusCode == 401) {
                        UnAuthorized();
                    }
                    else if (data.success) {
                        let actionData = {
                            CompanyID: getEncryptedCompanyID(),
                            PropertyID: gePropertyID(),
                            AssociationID: $("#WingID").val(),
                            UserID: getUserID(),
                            PageURL: window.location.href,
                            AssociationType_Term: 'wing',
                            OperationType_Term: 'UPDATE',
                            EntityName: 'pro_wing',
                            APIName: `${baseURL}/Wing/UpdateWing`,
                            MethodName: 'pro_wing_Update',
                            NewJSON: json,
                            OldJSON: $("#jsonOldData").val(),
                            Narration: 'wing ' + $("#WingName").val() + ' is Updated'
                        }
                        actionLog(actionData);
                        if (isSaveNew) {
                            //$('#myModal form')[0].reset();
                            hideSpinner("#saveNewWing");
                            $('#saveWing').prop('disabled', false);
                            $("#WingName").val("");
                            $("#TermName").val("");
                        }
                        else {
                            closeModal();
                            //window.location.reload();
                        }
                        //hideLoader();
                        notify("success", "Success", data.message);
                        RemoveSkeleton($("#FloorDatatable").parent());
                        $('#FloorDatatable').DataTable().clear().destroy();
                        WingList();

                    }
                    else {
                        if (data.statusValueCode != 1) {
                            errorMeassgaeAlert(wingId, data.message);
                        }
                        else {
                            RemoveSkeleton($("#FloorDatatable").parent());
                            notify("error", "Error", data.message);
                        }
                        //hideLoader();
                        if (isSaveNew) {
                            hideSpinner("#saveNewWing");
                            $('#saveWing').prop('disabled', false);
                        }
                        else {
                            hideSpinner("#saveWing");
                            $('#saveNewWing').prop('disabled', false);
                        }
                    }
                },
                error: function (err) {
                    //hideLoader();
                    if (isSaveNew) {
                        hideSpinner("#saveNewWing");
                        $('#saveWing').prop('disabled', false);
                    }
                    else {
                        hideSpinner("#saveWing");
                        $('#saveNewWing').prop('disabled', false);
                    }
                    RemoveSkeleton($("#FloorDatatable").parent());
                    notify("error", "Error", err.message);

                }
            });

        }
    }

}


function errorMeassgaeAlert(wingId, message) {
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
            openModal(wingId, false)
        }
        else {
            $('#myModal').html('');
            $("#myModal").modal('hide');
            RemoveSkeleton($("#FloorDatatable").parent());
            $('#FloorDatatable').DataTable().clear().destroy();
            WingList();
        }
    });
}


function DeleteWing(e, wingId, wingName, updateLog, rowID) {
    let item = $("#itemObject_" + rowID).data("itemobject");
    e.preventDefault();
    Swal.fire({
        title: "<strong> Confirm ?  </strong>",
        icon: "question",
        html:
            "Are you sure want to delete  <b>" + wingName + "</b> ?",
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
            if (wingId != null && wingId != undefined && wingId != "") {
                $.ajax({
                    type: "GET",
                    url: `${baseURL}/Wing/DeleteWing?${$.param({ "WingId": wingId, "updateLog": updateLog })}`,
                    contentType: "application/json;charset=utf-8",
                    dataType: "json",
                    cache: false,
                    beforeSend: function () {
                        //showLoader();
                        BindSkeleton('line', $("#FloorDatatable").parent());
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
                                    AssociationID: wingId,
                                    UserID: getUserID(),
                                    PageURL: window.location.href,
                                    AssociationType_Term: 'wing',
                                    OperationType_Term: 'DELETE',
                                    EntityName: 'pro_wing',
                                    APIName: `${baseURL}/Wing/DeleteWing`,
                                    MethodName: 'pro_wing_Delete',
                                    OldJSON: JSON.stringify(item),
                                    Narration: 'wingName ' + wingName + ' is Deleted'
                                }
                                actionLog(actionLogData);
                                RemoveSkeleton($("#FloorDatatable").parent());
                                $('#FloorDatatable').DataTable().clear().destroy();
                                WingList();
                                //window.location.reload();
                            }

                            else {
                                //hideLoader();
                                RemoveSkeleton($("#FloorDatatable").parent());
                                notify("error", "Error", res.message);
                            }
                        }

                    },
                    error: function (err) {
                        //hideLoader();
                        RemoveSkeleton($("#FloorDatatable").parent());
                        notify("error", "Error", err.responseText);
                    }
                });
            }
        }
    });
}