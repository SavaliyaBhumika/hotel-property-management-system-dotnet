const baseURL = getBaseURL();
const tokenvalue = getToken();

$(window).on('load', function () {
    //PropertyList();
    FloorList();
});

function FloorList() {
    BindSkeleton('line', $("#FloorDatatable").parent());
    let data = {
        CompanyID: getEncryptedCompanyID(),
        PropertyID: gePropertyID(),
        PageNum: 1,
        PageSize: 1000
    }
    $.ajax({
        type: "POST",
        data: JSON.stringify(data),
        url: `${baseURL}/Floor/GetFloorList`,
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
                        ActionToAppend += '<a class="btn table-btns table-update-button" onclick="openModal(\'' + data.data[key].floorID + '\',\'' + false + '\')"></a>' +
                            '<a class="btn table-btns table-delete-button" id="itemObject_' + key + '" data-itemObject=' + JSON.stringify(data.data[key]) + '  onclick="DeleteFloor( event  ,\'' + data.data[key].floorID + '\',\'' + data.data[key].floorNo + '\',\'' + data.data[key].updateLog + '\',\'' + key + '\')"></a> ';
                        dataArray.push({ "Rownumber": RawNo, "floorNo": data.data[key].floorNo, "Action": ActionToAppend });

                    }
                    $('#FloorDatatable').DataTable({
                        data: dataArray,
                        columns: [
                            {
                                "data": "Rownumber",
                                "ordering": false
                            },
                            { "data": "floorNo" },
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
            }


        },
        error: function (response) {
            //toastr.error('Error', response);
            notify("error", "Error", response.message);
            RemoveSkeleton($("#FloorDatatable").parent());
        }
    });
}
function openModal(Floorid, isNew) {
    let data = {
        'companyId': getEncryptedCompanyID(),
        'propertyid': gePropertyID(),
        'Floorid': Floorid,
        'isNew': isNew
    };
    //showLoader();
    BindSkeleton('line', $("#FloorDatatable").parent());
    $.ajax({
        type: "POST",
        url: '/Floor/FloorCreate',
        //contentType: "application/json;charset=utf-8",
        data: data,
        //datatype: "json",
        success: function (data) {
            $('#myModal').html(data);
            $("#myModal").modal('show');
            $("#frmFloor").removeData('validator');
            $("#frmFloor").removeData('unobtrusiveValidation');
            $.validator.unobtrusive.parse("#frmFloor");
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
            RemoveSkeleton($("#FloorDatatable").parent());
            notify("error", "Error", "Content Load Fail");
            //hideLoader();
        }
    });
}
function closeModal() {
    $('#myModal').html('');
    $("#myModal").modal('hide');
}

function submitFloor(isSaveNew) {
    //$("#login_spinner").removeClass('hide');
    let input = $("#frmFloor").serialize();
    var newjsonobj = [].reduce.call(document.forms['frmFloor'].elements, (a, b) => (a[b.name] = b.value, a), {});
    delete newjsonobj.jsonOldData;
    var json = JSON.stringify(newjsonobj, 0, 4);
    let floorId = $("#FloorID").val();
    //data.push('CompanyID': getEncryptedCompanyID());
    if ($("#frmFloor").valid()) {
        if (isSaveNew) {
            showSpinner("#saveNewFloor");
            $('#saveFloor').prop('disabled', true);
        }
        else {
            showSpinner("#saveFloor");
            $('#saveNewFloor').prop('disabled', true);
        }
        if (floorId == null || floorId == '') {
            //showLoader();
            BindSkeleton('line', $("#FloorDatatable").parent());
            $.ajax({
                type: "POST",
                url: `${baseURL}/Floor/InsertFloor`,
                dataType: 'json',
                contentType: 'application/x-www-form-urlencoded; charset=UTF-8',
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
                            AssociationType_Term: 'FLOOR',
                            OperationType_Term: 'INSERT',
                            EntityName: 'pro_floor',
                            APIName: `${baseURL}/Floor/InsertFloor`,
                            MethodName: 'pro_floor_Insert',
                            NewJSON: json,//JSON.stringify(input),
                            Narration: 'Floor ' + $("#floorNo").val() + ' is Inserted'
                        }
                        actionLog(actionData);
                        if (isSaveNew) {
                            $('#myModal form')[0].reset();
                            hideSpinner("#saveNewFloor");
                            $('#saveFloor').prop('disabled', false);
                        }
                        else {
                            closeModal();
                            //window.location.reload();
                        }
                        //hideLoader();
                        notify("success", "Success", data.message);
                        RemoveSkeleton($("#FloorDatatable").parent());
                        $('#FloorDatatable').DataTable().clear().destroy();
                        FloorList();
                    }
                    else {
                        //hideLoader();
                        if (isSaveNew) {
                            hideSpinner("#saveNewFloor");
                            $('#saveFloor').prop('disabled', false);
                        }
                        else {
                            hideSpinner("#saveFloor");
                            $('#saveNewFloor').prop('disabled', false);
                        }
                        if (data.statusValueCode != 1) {
                            errorMeassgaeAlert(floorId, data.message);
                        }
                        else {
                            RemoveSkeleton($("#FloorDatatable").parent());
                            notify("error", "Error", data.message);
                        }
                    }
                },
                error: function (err) {
                    // hideLoader();
                    if (isSaveNew) {
                        hideSpinner("#saveNewFloor");
                        $('#saveFloor').prop('disabled', false);
                    }
                    else {
                        hideSpinner("#saveFloor");
                        $('#saveNewFloor').prop('disabled', false);
                    }
                    RemoveSkeleton($("#FloorDatatable").parent());
                    notify("error", "Error", err.message);

                }
            });

        }
        else {
            BindSkeleton('line', $("#FloorDatatable").parent());
            //showLoader();
            $.ajax({
                type: "POST",
                url: `${baseURL}/Floor/UpdateFloor`,
                dataType: 'json',
                contentType: 'application/x-www-form-urlencoded; charset=UTF-8',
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
                            AssociationID: $("#FloorID").val(),
                            UserID: getUserID(),
                            PageURL: window.location.href,
                            AssociationType_Term: 'FLOOR',
                            OperationType_Term: 'UPDATE',
                            EntityName: 'pro_floor',
                            APIName: `${baseURL}/Floor/UpdateFloor`,
                            MethodName: 'pro_floor_Update',
                            NewJSON: json,//JSON.stringify(input),
                            OldJSON: $("#jsonOldData").val(),
                            Narration: 'Floor ' + $("#floorNo").val() + ' is Updated'
                        }
                        actionLog(actionData);
                        if (isSaveNew) {
                            hideSpinner("#saveNewFloor");
                            $('#saveFloor').prop('disabled', false);
                            $('.floor')[0].reset();
                            // $('#floorNo').val("");
                            //$('#termName').val("");
                        }
                        else {
                            closeModal();
                            //window.location.reload();
                        }
                        // hideLoader();
                        notify("success", "Success", data.message);
                        RemoveSkeleton($("#FloorDatatable").parent());
                        $('#FloorDatatable').DataTable().clear().destroy();
                        FloorList();
                    }
                    else {
                        if (isSaveNew) {
                            hideSpinner("#saveNewFloor");
                            $('#saveFloor').prop('disabled', false);
                        }
                        else {
                            hideSpinner("#saveFloor");
                            $('#saveNewFloor').prop('disabled', false);
                        }
                        if (data.statusValueCode != 1) {
                            errorMeassgaeAlert(floorId, data.message);
                        }
                        else {
                            RemoveSkeleton($("#FloorDatatable").parent());
                            notify("error", "Error", data.message);
                        }
                        //hideLoader();

                    }

                },
                error: function (err) {
                    //hideLoader();
                    if (isSaveNew) {
                        hideSpinner("#saveNewFloor");
                        $('#saveFloor').prop('disabled', false);
                    }
                    else {
                        hideSpinner("#saveFloor");
                        $('#saveNewFloor').prop('disabled', false);
                    }
                    RemoveSkeleton($("#FloorDatatable").parent());
                    notify("error", "Error", err.message);

                }
            });

        }
    }

}

function errorMeassgaeAlert(floorId, message) {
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
            openModal(floorId, false)
        }
        else {
            $('#myModal').html('');
            $("#myModal").modal('hide');
            RemoveSkeleton($("#FloorDatatable").parent());
            $('#FloorDatatable').DataTable().clear().destroy();
            FloorList();
        }
    });
}

function DeleteFloor(e, floorId, floorNo, updateLog, rowID) {
    let item = $("#itemObject_" + rowID).data("itemobject");

    e.preventDefault();
    Swal.fire({
        title: "<strong> Confirm ?  </strong>",
        icon: "question",
        html:
            "Are you sure want to delete  <b>" + floorNo + "</b> ?",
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
            if (floorId != null && floorId != undefined && floorId != "") {
                $.ajax({
                    type: "GET",
                    url: `${baseURL}/Floor/DeleteFloor?${$.param({ "floorId": floorId, "updateLog": updateLog })}`,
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
                                    AssociationID: floorId,
                                    UserID: getUserID(),
                                    PageURL: window.location.href,
                                    AssociationType_Term: 'FLOOR',
                                    OperationType_Term: 'DELETE',
                                    EntityName: 'pro_floor',
                                    APIName: `${baseURL}/Floor/DeleteFloor`,
                                    MethodName: 'pro_floor_Delete',
                                    OldJSON: JSON.stringify(item),
                                    Narration: 'Floor ' + floorNo + ' is Deleted'
                                }
                                actionLog(actionLogData);
                                //hideLoader();
                                RemoveSkeleton($("#FloorDatatable").parent());
                                $('#FloorDatatable').DataTable().clear().destroy();
                                FloorList();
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

