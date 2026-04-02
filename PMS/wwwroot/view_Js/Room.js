let baseURL = getBaseURL();
let tokenvalue = getToken();
let minValue;
let fullvalue;

$(document).ready(function () {
    $('#miniHKP1').click(function () {
        minValue = $("#miniHKP1").is(":checked");
        if (fullvalue == true) {
            $("#fullHKP1").prop("checked", false);
        }
    });

    $('#fullHKP1').click(function () {
        if (minValue == true) {
            $("#miniHKP1").prop("checked", false);
        }
        fullvalue = $("#fullHKP1").is(":checked");
    });

    $('#miniHKP2').click(function () {
        minValue = $("#miniHKP2").is(":checked");
        if (fullvalue == true) {
            $("#fullHKP2").prop("checked", false);
        }
    });

    $('#fullHKP2').click(function () {
        if (minValue == true) {
            $("#miniHKP2").prop("checked", false);
        }
        fullvalue = $("#fullHKP2").is(":checked");
    });

    $('#miniHKP3').click(function () {
        minValue = $("#miniHKP3").is(":checked");
        if (fullvalue == true) {
            $("#fullHKP3").prop("checked", false);
        }
    });

    $('#fullHKP3').click(function () {
        if (minValue == true) {
            $("#miniHKP3").prop("checked", false);
        }
        fullvalue = $("#fullHKP3").is(":checked");
    });

    $('#miniHKP4').click(function () {
        minValue = $("#miniHKP4").is(":checked");
        if (fullvalue == true) {
            $("#fullHKP4").prop("checked", false);
        }
    });

    $('#fullHKP4').click(function () {
        if (minValue == true) {
            $("#miniHKP4").prop("checked", false);
        }
        fullvalue = $("#fullHKP4").is(":checked");
    });

    $('#miniHKP5').click(function () {
        minValue = $("#miniHKP5").is(":checked");
        if (fullvalue == true) {
            $("#fullHKP5").prop("checked", false);
        }
    });

    $('#fullHKP5').click(function () {
        if (minValue == true) {
            $("#miniHKP5").prop("checked", false);
        }
        fullvalue = $("#fullHKP5").is(":checked");
    });

    $('#miniHKP6').click(function () {
        minValue = $("#miniHKP6").is(":checked");
        if (fullvalue == true) {
            $("#fullHKP6").prop("checked", false);
        }
    });

    $('#fullHKP6').click(function () {
        if (minValue == true) {
            $("#miniHKP6").prop("checked", false);
        }
        fullvalue = $("#fullHKP6").is(":checked");
    });

    $('#miniHKP7').click(function () {
        minValue = $("#miniHKP7").is(":checked");
        if (fullvalue == true) {
            $("#fullHKP7").prop("checked", false);
        }
    });

    $('#fullHKP7').click(function () {
        if (minValue == true) {
            $("#miniHKP7").prop("checked", false);
        }
        fullvalue = $("#fullHKP7").is(":checked");
    });
})

function fillFloorList() {
    let wingId = $('#RoomModel_WingID').val();
    let CompanyID = getEncryptedCompanyID();
    var data = {
        "CompanyID": CompanyID,
        "WingID": wingId,
        "PropertyID": gePropertyID()
    }

    $.ajax({
        type: "POST",
        url: `${baseURL}/Wing/GetWingByID`,
        contentType: "application/json;charset=utf-8",
        dataType: "json",
        data: JSON.stringify(data),
        headers: {
            'Authorization': 'Bearer ' + tokenvalue
        },
        success: function (data) {
            $('#RoomModel_FloorID').empty();

            $.each(data.data.wingFloorList, function (index, value) {
                $('#RoomModel_FloorID').append(`<option value="${data.data.wingFloorList[index].floorID}">       ${data.data.wingFloorList[index].floorNo}</option>`);
            });
        },
        error: function (response) {
            //toastr.error('Error', response);
            notify("error", "Error", response.message);
        }
    });
}

function fillKey() {
    $("#RoomModel_KeyNo").val($("#RoomModel_RoomNo").val())
}

function openImgModal() {
    $("#imgModal").modal('show');
}

function closeImgModal() {
    $("#imgModal").modal('hide');
    let input = {
        CompanyID: getEncryptedCompanyID(),
        PropertyID: gePropertyID(),
        AssociationID: $("#RoomModel_RoomID").val()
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
                //var originalPath = url + '/Upload/' + data.data[key].companyID + '/Property/' + data.data[key].propertyID + '/Room/' + data.data[key].associattionID + '/' + data.data[key].fileName + '';
                //var imagePath = url + '/Upload/' + data.data[key].companyID + '/Property/' + data.data[key].propertyID + '/Room/' + data.data[key].associattionID + '/thumb/' + data.data[key].fileName + '';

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
        AssociationID: $('#RoomModel_RoomID').val(),
        FileName: fileName,
        AssociationType_Term: 'ROOM'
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
            closeImgModal()
        },
        error: function (err) {
            notify("error", "Error", err.message);
        }
    });
}

function opendbedPopup() {
    var roomId = $("#RoomModel_RoomID").val();
    var data = '';
    $.ajax({
        type: "POST",
        url: `/Room/AddBed?${$.param({ "roomId": roomId })}`,
        //contentType: "application/json;charset=utf-8",
        data: data,
        //datatype: "json",
        headers: {
            'Authorization': 'Bearer ' + tokenvalue
        },
        success: function (data) {
            $('#myModal').html(data);
            $("#myModal").modal('show');
            $("#frmBed").removeData('validator');
            $("#frmBed").removeData('unobtrusiveValidation');
            $.validator.unobtrusive.parse("#frmBed");
        },
        error: function (response) {
            notify("error", "Error", response.message);
        }
    });
}

function copyroommodel() {
    var data = '';
    $.ajax({
        type: "POST",
        url: `/Room/CopyRoom`,
        //contentType: "application/json;charset=utf-8",
        data: data,
        //datatype: "json",
        headers: {
            'Authorization': 'Bearer ' + tokenvalue
        },
        success: function (data) {
            $('#copyroommodel').html(data);
            $("#copyroommodel").modal('show');
            $("#frmCopyRoom").removeData('validator');
            $("#frmCopyRoom").removeData('unobtrusiveValidation');
            $.validator.unobtrusive.parse("#frmCopyRoom");
        },
        error: function (response) {
            notify("error", "Error", response.message);
        }
    });
}

function closeModal() {
    $('#myModal').html('');
    $("#myModal").modal('hide');
}

function closeRoomModal() {
    $('#copyroommodel').html('');
    $("#copyroommodel").modal('hide');
}

function submitEditRoom() {
    let baseURL = getBaseURL();
    let tokenvalue = getToken();
    let minimalHKP = [];
    let fullHKP = [];
    for (var i = 1; i <= 7; i++) {
        if ($("#miniHKP" + i).prop('checked') == true) {
            minimalHKP.push($("#minilabel" + i).text());
        }

        if ($("#fullHKP" + i).prop('checked') == true) {
            fullHKP.push($("#fulllabel" + i).text());
        }

    }
    if ($("#frmRoom").valid()) {
        showSpinner("#editRoom");
        var form1 = $("#frmRoom")[0];
        var input = new FormData(form1);
        var newjsonobj = [].reduce.call(document.forms['frmRoom'].elements, (a, b) => (a[b.name] = b.value, a), {});
        delete newjsonobj.jsonOldData;
        var json = JSON.stringify(newjsonobj, 0, 4);
        input.append("RoomModel.MinimalHKPDays_Term", minimalHKP);
        input.append("RoomModel.FullHKPDays_Term", fullHKP);
        $.ajax({
            url: `${baseURL}/Room/UpdateRoom`,
            type: "POST",
            data: input,
            enctype: 'multipart/form-data',
            processData: false,
            contentType: false,
            cache: false,
            headers: {
                'Authorization': 'Bearer ' + tokenvalue
            },
            success: function (result) {
                if (result.statusCode == 401) {
                    UnAuthorized();
                }
                else if (result.success) {
                    let actionData = {
                        CompanyID: getEncryptedCompanyID(),
                        PropertyID: gePropertyID(),
                        AssociationID: $("#RoomModel_RoomID").val(),
                        UserID: getUserID(),
                        PageURL: window.location.href,
                        AssociationType_Term: 'Room',
                        OperationType_Term: 'UPDATE',
                        EntityName: 'pro_rooms',
                        APIName: `${baseURL}/Room/UpdateRoom`,
                        MethodName: 'pro_rooms_Update',
                        NewJSON: json,//JSON.stringify(input),
                        OldJSON: $("#RoomModel_jsonOldData").val(),
                        Narration: 'RoomNo ' + $("#RoomModel_RoomNo").val() + ' is Updated'
                    }
                    actionLog(actionData);
                    hideSpinner("#editRoom");
                    notify("success", "Success", result.message);
                    window.location.href = "/Room/RoomList";


                }
                else {
                    if (result.statusValueCode != 1) {
                        errorMeassgaeAlert(roomId, result.message);
                    }
                    else {
                        notify("error", "Error", result.message);
                    }
                    hideSpinner("#editRoom");
                }
            },
            error: function (err) {
                hideSpinner("#editRoom");
                notify("error", "Error", err.message);

            }
        });
    }
}

function canclePage() {
    var base_url = window.location.origin;
    var url = base_url + '/Room/RoomList';
    window.location.href = url;

}

function AddNewBed() {
    //if ($('#isFirst').val()) {
    //    let beds = $('#RoomModel_NoOfBeds').val();
    //    beds = parseInt(beds) + 1;
    //    $('#RoomModel_NoOfBeds').val(beds);
    //    $('#BedsNo').text(beds);
    //}
    $("#RoomModel_IsAddNewBed").val(true);
    var form1 = $("#frmRoom")[0];
    var input = new FormData(form1);
    $.ajax({
        url: `${baseURL}/Room/InsertRoom`,
        type: "POST",
        data: input,
        enctype: 'multipart/form-data',
        processData: false,
        contentType: false,
        cache: false,
        headers: {
            'Authorization': 'Bearer ' + tokenvalue
        },
        success: function (result) {
            if (result.success) {
                notify("success", "Success", result.message);
                let beds = $('#RoomModel_NoOfBeds').val();
                beds = parseInt(beds) + 1;
                $('#RoomModel_NoOfBeds').val(beds);
                $('#BedsNo').text(beds);
                $('#isFirst').val(false);

                opendbedPopup();
            }
            else {
                notify("error", "Error", result.message);
            }
        },
        error: function (err) {
            notify("error", "Error", err.message);
            hideLoader();
        }
    });
    hideLoader();
}

function DeleteBed(roomId, updateLog) {
    $.ajax({
        type: "GET",
        url: `${baseURL}/Room/DeleteRoom?${$.param({ "RoomId": roomId, "updateLog": updateLog })}`,
        contentType: "application/json;charset=utf-8",
        dataType: "json",
        headers: {
            'Authorization': 'Bearer ' + tokenvalue
        },
        success: function (data) {
            notify("success", "Success", data.message);
            let beds = $('#RoomModel_NoOfBeds').val();
            beds = parseInt(beds) - 1;
            $('#RoomModel_NoOfBeds').val(beds);
            $('#BedsNo').text(beds);

            opendbedPopup();
        },
        error: function (response) {
            //toastr.error('Error', response);
            notify("error", "Error", response.message);
        }
    });
}

function submitCopyRoom() {
    $("#CompanyID").val(getEncryptedCompanyID());
    $("#PropertyID").val(gePropertyID());
    let data = $("#frmCopyRoom").serialize();
    $.ajax({
        type: "POST",
        url: `${baseURL}/Room/CopyRoom`,
        dataType: 'json',
        contentType: 'application/x-www-form-urlencoded; charset=UTF-8',
        data: data,
        beforeSend: function () {
            showSpinner("#copyRoom");
        },
        headers: {
            'Authorization': 'Bearer ' + tokenvalue
        },
        success: function (data) {
            hideSpinner('#copyRoom');
            notify("success", "Success", data.message);
            closeRoomModal();
            //window.location.reload();
        },
        error: function (data) {
            hideSpinner('#copyRoom');
            notify("error", "Error", data.message);
        }
    });
}

function submitRoom() {
    let minimalHKP = [];
    let fullHKP = [];
    for (var i = 1; i <= 7; i++) {
        if ($("#miniHKP" + i).prop('checked') == true) {
            minimalHKP.push($("#minilabel" + i).text());
        }

        if ($("#fullHKP" + i).prop('checked') == true) {
            fullHKP.push($("#fulllabel" + i).text());
        }

    }
    if ($("#frmRoom").valid()) {
        showSpinner("#saveRoom");
        $("#RoomModel_PropertyID").val(gePropertyID());
        $("#RoomModel_CompanyID").val(getEncryptedCompanyID());
        var form1 = $("#frmRoom")[0];
        var input = new FormData(form1);
        var newjsonobj = [].reduce.call(document.forms['frmRoom'].elements, (a, b) => (a[b.name] = b.value, a), {});
        delete newjsonobj.jsonOldData;
        var json = JSON.stringify(newjsonobj, 0, 4);
        input.append("RoomModel.MinimalHKPDays_Term", minimalHKP);
        input.append("RoomModel.FullHKPDays_Term", fullHKP);
        $.ajax({
            url: `${baseURL}/Room/InsertRoom`,
            type: "POST",
            data: input,
            enctype: 'multipart/form-data',
            processData: false,
            contentType: false,
            cache: false,
            headers: {
                'Authorization': 'Bearer ' + tokenvalue
            },
            success: function (result) {
                if (result.statusCode == 401) {
                    UnAuthorized();
                }
                else if (result.success) {
                    let actionData = {
                        CompanyID: getEncryptedCompanyID(),
                        PropertyID: gePropertyID(),
                        AssociationID: result.data,
                        UserID: getUserID(),
                        PageURL: window.location.href,
                        AssociationType_Term: 'Room',
                        OperationType_Term: 'INSERT',
                        EntityName: 'pro_rooms',
                        APIName: `${baseURL}/Room/InsertRoom`,
                        MethodName: 'pro_rooms_Insert',
                        NewJSON: json,//JSON.stringify(input),
                        Narration: 'RoomNo ' + $("#RoomModel_RoomNo").val() + ' is Inserted'
                    }
                    actionLog(actionData);
                    hideSpinner("#saveRoom");
                    notify("success", "Success", result.message);
                    window.location.href = "/Room/RoomList";

                }
                else {
                    hideSpinner("#saveRoom");
                    notify("error", "Error", result.message);
                }
            },
            error: function (err) {
                hideSpinner("#saveRoom");
                notify("error", "Error", err.message);

            }
        });
    }
}

function errorMeassgaeAlert(roomId, message) {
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
            var base_url = window.location.origin;
            window.location.href = base_url + `/Room/RoomEdit?${$.param({ "roomId": roomId })}`;
        }
        else {
            canclePage();
        }
    });
}