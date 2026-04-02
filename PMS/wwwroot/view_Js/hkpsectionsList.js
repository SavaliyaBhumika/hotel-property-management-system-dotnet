let baseURL = getBaseURL();
let tokenvalue = getToken();

let HKPSection = [];

$(window).on('load', function () {
    hkpsectionsList();
});


function chnageManager(selectedManagerID) {
    if (selectedManagerID.value != "") {
        let managerID = selectedManagerID.value;
        $("#DisplayName").val($("#Manager option:selected").text());

        $('#houseKeeper').empty();
        $('#houseKeeper').append();
        $('#houseKeeper').selectpicker('refresh');

        var hkpSectionID = $('#hkpsectionsmodel_HKPSectionID').val();


        let data = {
            HKPSectionID: hkpSectionID,
            CompanyID: getCompanyID(),
            PropertyID: gePropertyID(),
            SectionManagerID: managerID,
            p_UserType_Term: '',
        }
        $.ajax({
            type: "POST",
            data: JSON.stringify(data),
            url: `${baseURL}/hkpsections/GethkpsectionsDropdown`,
            contentType: "application/json;charset=utf-8",
            dataType: "json",
            headers: {
                'Authorization': 'Bearer ' + tokenvalue
            },
            success: function (res) {
                if (res.success) {
                    if (res.data.hkpSectionHouseKeeperList != null && res.data.hkpSectionHouseKeeperList.length > 0) {
                        res.data.hkpSectionHouseKeeperList.forEach(function (ele, ind) {

                            if (ele.IsSelected) {
                               // alert(IsSelected);
                                $('#houseKeeper').append(
                                    `<option value="${ele.userID}" selected="selected">${ele.DisplayName}</option>`);
                            } else {
                                $('#houseKeeper').append(
                                    `<option value="${ele.userID}">${ele.DisplayName}</option>`);
                            }


                        });

                        $('#houseKeeper').selectpicker('refresh');

                    }
                }
                else {
                    notify("error", "Error", res.message);
                }
                hideLoader();

            },
            error: function (response) {
                notify("error", "Error", response.message);

            }
        });
    }
    else {
        $("#managerID").val("");
        $("#TransactionPointID").val("");
        $("#Location_Term").val("");
    }
}

function hkpsectionsList() {
    BindSkeleton('line', $("#hkpsectionstable").parent());
    let data = {
        CompanyID: getCompanyID(),
        PropertyID: gePropertyID(),
        PageNum: 1,
        PageSize: 999
    }
    $.ajax({
        type: "POST",
        data: JSON.stringify(data),
        url: `${baseURL}/hkpsections/GethkpsectionsList`,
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
                RemoveSkeleton($("#hkpsectionstable").parent());
                if (data != null && data.data.length > 0) {
                    var dataArray = [];
                    for (key in data.data) {

                        var ActionToAppend = "";

                        ActionToAppend += '<a class="btn table-btns table-update-button" onclick="EdithkpsectionsByID(\'' + data.data[key].companyID + '\',\'' + data.data[key].propertyID + '\',\'' + data.data[key].hkpSectionID + '\')")"></a >';
                        ActionToAppend += '<a class="btn table-btns table-delete-button" id="itemObject_' + key + '" data-itemObject=' + JSON.stringify(data.data[key]).replace(/<(?:.|\n)*?>/gm, '') + ' onclick="DeletehkpSection(event,\'' + data.data[key].hkpSectionID + '\',\'' + data.data[key].sectionName + '\',\'' + data.data[key].updateLog + '\',\'' + key + '\')"></a >';
                        dataArray.push({ "sectionName": data.data[key].sectionName, "totalHouseKeepers": data.data[key].totalHouseKeepers, "totalRoomAssigns": data.data[key].totalRoomAssigns, "Action": ActionToAppend });

                    }

                    $('#hkpsectionstable').DataTable({
                        data: dataArray,
                        columns: [
                            { "data": "sectionName" },
                            { "data": "totalHouseKeepers" },
                            { "data": "totalRoomAssigns" },
                            {
                                "data": "Action",
                                className: "text-align-right",

                                orderable: false
                            }
                        ],
                        retrieve: true,
                    });
                }
                else {
                    $('#hkpsectionstable').hide();

                    $('#norecoadpage').removeClass('hide');
                    //Error: Message = "no recoad found";

                }
            }

        },
        error: function (response) {
            RemoveSkeleton($("#hkpsectionstable").parent());
            notify("error", "Error", response.message);

        }
    });
}

function EdithkpsectionsByID(companyID, propertyID, hkpSectionID, isNew) {
    let url = `/housekeeping/HkpDashboard/hkpsections?${$.param({ "companyID": companyID, "propertyID": propertyID, "HKPSectionID": hkpSectionID, "isNew": false })}`;
    window.location.href = url;
    showLoader();
}

function remove() {
    var base_url = window.location.origin;
    var url = base_url + `/housekeeping/HkpDashboard/hkpsectionsList`;
    window.location.href = url;
}

function Addhkpsections() {
    let url = `/housekeeping/HkpDashboard/hkpsections?${$.param({ "isNew": true })}`;
    window.location.href = url;
    showLoader();
}

function redirectToList() {
    var base_url = window.location.origin;
    var url = base_url + `/housekeeping/HkpDashboard/hkpsectionsList`;
    window.location.href = url;
}




function submithkpsections() {
    var selectedHouseKeeper = $("#houseKeeper").val().join(',');

    $("#sectionhousekeepers_selectedHouseKeeperId").val(selectedHouseKeeper);

    var HouseKeeperRoom = $("#houseKeeperRoom").val().join(',');

    $("#selectedroomId_selectedHouseKeeperroomid").val(HouseKeeperRoom);
    
    var ckValue = CKEDITOR.instances.FullDescription.getData();
    $("#hkpsectionsmodel_SectionDetail").val(ckValue);
    let input = $("#frm_hkpsections").serialize();
    var newjsonobj = [].reduce.call(document.forms['frm_hkpsections'].elements, (a, b) => (a[b.name] = b.value, a), {});
    delete newjsonobj.jsonOldData;
    var json = JSON.stringify(newjsonobj, 0, 4);

    let HKPSectionID = $("#hkpsectionsmodel_HKPSectionID").val();

    if ($("#frm_hkpsections").valid()) {
        if (HKPSectionID == null || HKPSectionID == '') {
            $.ajax({
                type: "POST",
                url: `${baseURL}/hkpsections/Inserthkpsections`,
                dataType: 'json',
                contentType: 'application/x-www-form-urlencoded; charset=UTF-8',
                data: input,
                headers: {
                    'Authorization': 'Bearer ' + tokenvalue
                },
                beforeSend: function () {
                    showSwitchDashboardSpinner("#btn_save");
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
                            AssociationType_Term: 'hkpsections',
                            OperationType_Term: 'INSERT',
                            EntityName: 'hkp_hkpsections',
                            APIName: `${baseURL}/hkpsections/Inserthkpsections`,
                            MethodName: 'hkp_hkpsections_Insert',
                            NewJSON: json,//JSON.stringify(input),
                            Narration: 'hkpsections ' + $("#hkpsectionsmodel_SectionName").val() + ' is Inserted'
                        }
                        actionLog(actionData);
                        notify("success", "Success", data.message);
                        RemoveSkeleton($("#hkpsectionstable").parent());
                        $('#hkpsectionstable').DataTable().clear().destroy();
                        redirectToList();
                    }
                    else {
                        if (res.statusValueCode != 1) {
                            errorMeassgaeAlert(HKPSectionID, res.message);
                        }
                        else {
                            hideSpinner("#btn_save");
                            RemoveSkeleton($("#hkpsectionstable").parent());
                            notify("error", "Error", data.message);
                        }
                        
                    }

                },
                error: function (err) {
                    hideSpinner("#btn_save");
                    notify("error", "Error", err.message);
                }
            });
        }
        else {
            $.ajax({
                type: "POST",
                url: `${baseURL}/hkpsections/Updatehkpsections`,
                dataType: 'json',
                contentType: 'application/x-www-form-urlencoded; charset=UTF-8',
                data: input,
                headers: {
                    'Authorization': 'Bearer ' + tokenvalue
                },
                beforeSend: function () {
                    showSwitchDashboardSpinner("#btn_save");
                },
                success: function (data) {
                    if (data.statusCode == 401) {
                        UnAuthorized();
                    }
                    else if (data.success) {
                        let actionData = {
                            CompanyID: getEncryptedCompanyID(),
                            PropertyID: gePropertyID(),
                            AssociationID: $("#hkpsectionsmodel_HKPSectionID").val(),
                            UserID: getUserID(),
                            PageURL: window.location.href,
                            AssociationType_Term: 'hkpsections',
                            OperationType_Term: 'UPDATE',
                            EntityName: 'hkp_hkpsections',
                            APIName: `${baseURL}/hkpsections/Updatehkpsections`,
                            MethodName: 'hkp_hkpsections_Update',
                            NewJSON: json,
                            OldJSON: $("#jsonOldData").val(),
                            Narration: 'hkpsections ' + $("#hkpsectionsmodel_SectionName").val() + ' is Updated'
                        }
                        actionLog(actionData);
                        notify("success", "Success", data.message);
                        $('#hkpsectionstable').DataTable().clear().destroy();
                        redirectToList();
                    }
                    else {
                        if (data.statusValueCode != 1) {
                            errorMeassgaeAlert(HKPSectionID, data.message);
                        }
                        else {
                            hideSpinner("#btn_save");
                            notify("error", "Error", data.message);
                        }
                        
                    }

                },
                error: function (err) {
                    hideSpinner("#btn_save");
                    notify("error", "Error", err.message);

                }
            });

        }
    }

}
function errorMeassgaeAlert(HKPSectionID, message) {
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
            openModal(HKPSectionID, false)
        }
        else {
            RemoveSkeleton($("#hkpsectionstable").parent());
            $('#hkpsectionstable').DataTable().clear().destroy();
            redirectToList();
        }
    });
}

function DeletehkpSection(e, hkpSectionID, sectionName, updateLog, rowID) {
    let item = $("#itemObject_" + rowID).data("itemobject");

    e.preventDefault();
    Swal.fire({
        title: "<strong> Confirm ?  </strong>",
        icon: "question",
        html:
            "Are you sure want to delete  <b>" + sectionName + "</b> ?",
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
            if (hkpSectionID != null && hkpSectionID != undefined && hkpSectionID != "") {
                $.ajax({
                    type: "GET",
                    url: `${baseURL}/hkpsections/Deletehkpsections?${$.param({ "HKPSectionID": hkpSectionID, "UpdateLog": updateLog })}`,
                    contentType: "application/json;charset=utf-8",
                    dataType: "json",
                    cache: false,
                    beforeSend: function () {
                        //showLoader();
                        BindSkeleton('line', $("#hkpsectionstable").parent());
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
                                    AssociationType_Term: 'hkpsections',
                                    OperationType_Term: 'DELETE',
                                    EntityName: 'hkp_hkpsections',
                                    APIName: `${baseURL}/hkpsections/Deletehkpsections`,
                                    MethodName: 'hkp_hkpsections_Delete',
                                    OldJSON: JSON.stringify(item),
                                    Narration: 'hkpsections ' + sectionName + ' is Deleted'
                                }
                                actionLog(actionLogData);
                                RemoveSkeleton($("#hkpsectionstable").parent());
                                $('#hkpsectionstable').DataTable().clear().destroy();
                                redirectToList();

                            }
                            else {
                                RemoveSkeleton($("#hkpsectionstable").parent());
                                notify("error", "Error", res.message);
                            }
                        }

                    },
                    error: function (err) {
                        RemoveSkeleton($("#hkpsectionstable").parent());
                        notify("error", "Error", err.responseText);
                    }
                });
            }
        }
    });
}