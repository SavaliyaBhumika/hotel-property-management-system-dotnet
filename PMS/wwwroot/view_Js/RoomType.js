let baseURL = getBaseURL();
let tokenvalue = getToken();

$(document).ready(function () {
    hideLoader();
    $("#ImageBrowser").change(function (event) {
        var reader = new FileReader();
        reader.onload = function () {
            $("#sampleImageBrowser").attr("src", reader.result);
        };
        reader.readAsDataURL(event.target.files[0]);
    });
})

function checkPercentage(input) {
    var amountid = input.id;
    var isDepositid = amountid.replace("DepositAmount", "IsDepositFlat");
    if ($("#" + isDepositid).prop('checked') == false) {
        if (parseInt(input.value) > 100) {
            notify("error", "Error", "Value Not Greater Then 100");
            $("#" + amountid).val(100);

        }
    }

}

function submitRoomType() {
    let baseURL = getBaseURL();
    let tokenvalue = getToken();
    $("#PropertyID").val(gePropertyID());
    $("#CompanyID").val(getEncryptedCompanyID());
    if ($("#frmRoomtype").valid()) {
        showSpinner("#saveRoomType");
        var form1 = $("#frmRoomtype")[0];
        var newjsonobj = [].reduce.call(document.forms['frmRoomtype'].elements, (a, b) => (a[b.name] = b.value, a), {});
        delete newjsonobj.jsonOldData;
        var json = JSON.stringify(newjsonobj, 0, 4);
        var input = new FormData(form1);
        var ckValue = CKEDITOR.instances.Content.getData();
        input.append('RoomTypeDetail', ckValue);
        showLoader();
        $.ajax({
            url: `${baseURL}/RoomType/InsertRoomType`,
            type: "POST",
            data: input,
            enctype: 'multipart/form-data',
            processData: false,
            contentType: false,
            cache: false,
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
                        AssociationType_Term: 'RoomType',
                        OperationType_Term: 'INSERT',
                        EntityName: 'pro_roomtypes',
                        APIName: `${baseURL}/RoomType/InsertRoomType`,
                        MethodName: 'pro_roomtypes_Insert',
                        NewJSON: json,
                        Narration: 'RoomType ' + $("#RoomTypeName").val() + ' is Inserted'
                    }
                    actionLog(actionData);
                    window.location.href = "/RoomType/RoomTypeList";
                    notify("success", "Success", res.message);
                    hideLoader();
                    hideSpinner("#saveRoomType");
                }
                else {
                    hideSpinner("#saveRoomType");
                    hideLoader();
                    notify("error", "Error", res.message);
                }
            },
            error: function (err) {
                hideSpinner("#saveRoomType");

                notify("error", "Error", err.message);
                hideLoader();
            }
        });
    }
}

function canclePage() {
    var base_url = window.location.origin;
    var url = base_url + '/RoomType/RoomTypeList';
    window.location.href = url;

}

function openModal() {
    $("#myModal").modal('show');
}

function closeModal() {
    $("#myModal").modal('hide');
    let input = {
        CompanyID: getEncryptedCompanyID(),
        PropertyID: gePropertyID(),
        AssociationID: $("#RoomTypeID").val()
    }
    $.ajax({
        type: "POST",
        data: JSON.stringify(input),
        url: `${baseURL}/Document/GetDocumentByID`,
        contentType: "application/json;charset=utf-8",
        dataType: "json",
        headers: {
            'Authorization': 'Bearer ' + tokenvalue
        },
        success: function (data) {
            var dataArray = [];

            $("#imageList").html('');
            for (key in data.data) {

                var ActionToAppend = "";
                //var url = baseURL.replace('api/v1', '');
                //var originalPath = url + '/Upload/' + data.data[key].companyID + '/Property/' + data.data[key].propertyID + '/RoomType/' + data.data[key].associattionID + '/' + data.data[key].fileName + '';
                //var imagePath = url + '/Upload/' + data.data[key].companyID + '/Property/' + data.data[key].propertyID + '/RoomType/' + data.data[key].associattionID + '/thumb/' + data.data[key].fileName + '';

                ActionToAppend += ' <a class="position-relative mx-2" href="' + data.data[key].documentPath + '" target="_blank">' +
                    ' <img class="mr-1" width="50" height="50" src="' + data.data[key].thumbnail + '" id="' + data.data[key].fileName + '" name="' + data.data[key].fileName + '" />' +
                    '  <span class="btn table-btns roomTypeDelete-btn" onclick ="DeleteImage(\'' + data.data[key].documentID + '\',\'' + data.data[key].fileName + '\')"><i class="fas fa-times"></i></span> ' +
                    ' </a>';

                //'<a class="btn table-btns table-update-button" onclick="editPage(\'' + data.data[key].roomTypeID + '\')"></a> <a class="btn table-btns table-delete-button" onclick="DeleteRoomType(event  ,\'' + data.data[key].roomTypeID + '\',\'' + data.data[key].roomTypeName + '\',\'' + data.data[key].updateLog + '\')"></a >'; /*<a class="btn table-btns table-view-button"></a > ';*/
                //dataArray.append(ActionToAppend);
                $("#imageList").append(ActionToAppend);
            }
        },
        error: function (response) {
            //toastr.error('Error', response);
            notify("error", "Error", response.message);
        }
    });
}

function DeleteImage(documentId, fileName) {
    let data = {
        CompanyID: getEncryptedCompanyID(),
        PropertyID: gePropertyID(),
        DocumentID: documentId,
        AssociationID: $('#RoomTypeID').val(),
        FileName: fileName,
        AssociationType_Term: 'ROOMTYPE'
    }
    $.ajax({
        url: `${baseURL}/Document/DeleteDocumentByID`,
        type: "DELETE",
        data: JSON.stringify(data),
        contentType: "application/json;charset=utf-8",
        dataType: "json",
        headers: {
            'Authorization': 'Bearer ' + tokenvalue
        },
        success: function (res) {
            notify("success", "Success", res.message);
            closeModal();
        },
        error: function (err) {
            notify("error", "Error", err.message);
        }
    });
}

function submitEditRoomType() {
    if ($("#frmRoomtype").valid()) {
        showSpinner("#editRoomType");
        var file = $("#fileUpload");
        var form1 = $("#frmRoomtype")[0];
        var newjsonobj = [].reduce.call(document.forms['frmRoomtype'].elements, (a, b) => (a[b.name] = b.value, a), {});
        delete newjsonobj.jsonOldData;
        var json = JSON.stringify(newjsonobj, 0, 4);
        //var form = $("#frmRoomtype").serialize();
        //var form2 = $("#frmImage")[0];
        var input = new FormData(form1);
        var ckValue = CKEDITOR.instances.FullDescription.getData();
        input.append('RoomTypeDetail', ckValue);

        $.ajax({
            url: `${baseURL}/RoomType/UpdateRoomType`,
            type: "POST",
            data: input,
            enctype: 'multipart/form-data',
            processData: false,
            contentType: false,
            cache: false,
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
                        AssociationID: $("#RoomTypeID").val(),
                        UserID: getUserID(),
                        PageURL: window.location.href,
                        AssociationType_Term: 'RoomType',
                        OperationType_Term: 'UPDATE',
                        EntityName: 'pro_roomtypes',
                        APIName: `${baseURL}/RoomType/UpdateRoomType`,
                        MethodName: 'pro_roomtypes_Update',
                        NewJSON: JSON.stringify(input),
                        OldJSON: $("#jsonOldData").val(),
                        Narration: 'RoomType' + $("#RoomTypeName").val() + ' is Updated'
                    }
                    actionLog(actionData);
                    hideSpinner("#editRoomType");
                    notify("success", "Success", res.message);
                    window.location.href = "/RoomType/RoomTypeList";
                }
                else {
                    hideSpinner("#editRoomType");
                    if (res.statusValueCode != 1) {
                        errorMeassgaeAlert(roomTypeId, res.message);
                    }
                    else {
                        notify("error", "Error", res.message);
                    }
                }
            },
            error: function (err) {
                notify("error", "Error", err.message);
                hideSpinner("#editRoomType");
            }
        });
    }
}

function errorMeassgaeAlert(roomTypeId, message) {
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
            var propertyId = gePropertyID();
            var base_url = window.location.origin;
            window.location.href = base_url + `/RoomType/RoomTypeEdit?${$.param({ "roomTypeId": roomTypeId, "propertyId": propertyId })}`;
        }
        else {
            canclePage();
        }
    });
}
