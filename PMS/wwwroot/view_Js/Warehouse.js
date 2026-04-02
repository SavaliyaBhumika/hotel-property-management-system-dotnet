let baseURL = getBaseURL();
let tokenvalue = getToken();

$(document).ready(function () {
    WarehouseList();
    LocationsList();
});

function redirectToWarehouseList() {
    window.location.href = "../Warehouse/WarehouseList";
}
function redirectTolocationsList() {
    window.location.href = "../Warehouse/LocationsList";
}


function WarehouseList() {
    BindSkeleton('line', $("#WarehouseTable").parent());
    let data = {
        CompanyID: getEncryptedCompanyID(),
        PropertyID: gePropertyID(),
        PageNum: 1,
        PageSize: 1000
    }
    $.ajax({
        type: "POST",
        data: JSON.stringify(data),
        url: `${baseURL}/Warehouse/GetWarehouseList`,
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
                RemoveSkeleton($("#WarehouseTable").parent());
                if (data != null && data.data.length > 0) {
                    var dataArray = [];
                    for (key in data.data) {

                        var ActionToAppend = "";

                        if (data.data[key].isDefault != true) {
                            ActionToAppend += '<a class="btn table-btns table-update-button" onclick="openWarehouseModel(\'' + data.data[key].warehouseID + '\',\'' + false + '\')"></a>';
                            ActionToAppend += '<a class="btn table-btns table-delete-button" id = "itemObject_' + key + '" data - itemObject=' + JSON.stringify(data.data[key].trim) + '  onclick = "Deletewarehouse(event,\'' + data.data[key].warehouseID + '\',\'' + data.data[key].warehouseName + '\',\'' + key + '\')" ></a > ';
                        }
                        dataArray.push({ "warehouseName": data.data[key].warehouseName,"Action": ActionToAppend });

                    }

                    $('#WarehouseTable').DataTable({
                        data: dataArray,
                        columns: [
                            { "data": "warehouseName" },
                            {
                                "data": "Action",
                                className: "text-align-right",
                                orderable: false
                            }
                        ],
                        retrieve: true
                    });
                }
                else {
                    $('#WarehouseTable').hide();

                    $('#norecoadpage').removeClass('hide');
                }
            }

        },
        error: function (response) {
            notify("error", "Error", response.message);
            RemoveSkeleton($("#WarehouseTable").parent());
        }
    });
}


function openWarehouseModel(warehouseID, isNew) {
    BindSkeleton('line', $("#WarehouseTable").parent());
    let data = {
        'companyId': getCompanyID(),
        'propertyid': gePropertyID(),
        'warehouseID': warehouseID,
        // 'updateLog': updateLog,
        'isNew': isNew
    };
    $.ajax({
        type: "POST",
        url: `/backoffice/Warehouse/Warehouse`,
        data: data,
        headers: {
            'Authorization': 'Bearer ' + tokenvalue
        },
        success: function (data) {
            $('#modelWarehouse').html(data);
            $("#modelWarehouse").modal('show');
            $("#frmWarehouse").removeData('validator');
            $("#frmWarehouse").removeData('unobtrusiveValidation');
            $.validator.unobtrusive.parse("#frmWarehouse");
            if (isNew == true) {
                $("#Edit").addClass('hide');
                $("#Add").removeClass('hide');
            }
            else {
                $("#Add").addClass('hide');
                $("#Edit").removeClass('hide');
            }
            RemoveSkeleton($("#WarehouseTable").parent());
        },
        error: function () {
            notify("error", "Error", "Content Load Fail");
            RemoveSkeleton($("#WarehouseTable").parent());
        }
    });
}
function closeWarehouseModal() {
    $('#modelWarehouse').html('');
    $("#modelWarehouse").modal('hide');
}

function Deletewarehouse(e, warehouseID, warehouseName, rowID) {
    let item = $("#itemObject_" + rowID).data("itemobject");
    e.preventDefault();
    Swal.fire({
        title: "<strong> Confirm ?  </strong>",
        icon: "question",
        html:
            "Are you sure want to delete  <b>" + warehouseName + "</b> ?",
        showCloseButton: true,
        showCancelButton: true,
        focusConfirm: false,
        focusCancel: false,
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
            if (warehouseID != null && warehouseID != undefined && warehouseID != "") {
                $.ajax({
                    type: "GET",
                    url: `${baseURL}/Warehouse/DeleteWarehouse?${$.param({ "warehouseID": warehouseID })}`,
                    contentType: "application/json;charset=utf-8",
                    dataType: "json",
                    cache: false,
                    beforeSend: function () {
                        //showLoader();
                        BindSkeleton('line', $("#WarehouseTable").parent());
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
                                RemoveSkeleton($("#WarehouseTable").parent());
                                $('#WarehouseTable').DataTable().clear().destroy();
                                redirectTolocationsList();
                            }
                            else {
                                //hideLoader();
                                RemoveSkeleton($("#WarehouseTable").parent());
                                notify("error", "Error", res.message);
                            }
                        }

                    },
                    error: function (err) {
                        //hideLoader();
                        RemoveSkeleton($("#WarehouseTable").parent());
                        notify("error", "Error", err.responseText);
                    }
                });
            }
        }
    });
}

function SubmitForm() {
    let data = $("#frmWarehouse").serialize();
    var newjsonobj = [].reduce.call(document.forms['frmWarehouse'].elements, (a, b) => (a[b.name] = b.value, a), {});
    delete newjsonobj.jsonOldData;
    var json = JSON.stringify(newjsonobj, 0, 4);
    let WarehouseID = $("#WarehouseID").val();
    //data.push('CompanyID': getEncryptedCompanyID());
    if ($("#frmWarehouse").valid()) {
        if (WarehouseID == null || WarehouseID == '') {
            BindSkeleton('line', $("#WarehouseTable").parent());
            $.ajax({
                type: "POST",
                url: `${baseURL}/Warehouse/InsertWarehouse`,
                dataType: 'json',
                contentType: 'application/x-www-form-urlencoded; charset=UTF-8',
                data: data,
                headers: {
                    'Authorization': 'Bearer ' + tokenvalue
                },
                beforeSend: function () {
                    showSwitchDashboardSpinner("#btn_save");
                },
                success: function (res) {
                    if (res.statusCode == 401) {
                        UnAuthorized();
                    }
                    else if (res.success) {
                        hideSpinner("#btn_save");
                        $('#modelWarehouse').html('');
                        $("#modelWarehouse").modal('hide');
                        notify("success", "Success", res.message);
                        RemoveSkeleton($("#WarehouseTable").parent());
                        $('#WarehouseTable').DataTable().clear().destroy();
                        redirectToWarehouseList();
                    }
                    else {
                        RemoveSkeleton($("#WarehouseTable").parent());
                        notify("error", "Error", res.message);
                        hideSpinner("#btn_save");
                    }
                },
                error: function (response) {
                    notify("error", "Error", response.message);
                    RemoveSkeleton($("#WarehouseTable").parent());
                    hideSpinner("#btn_save");
                   
                }
            });
        }
        else {
            BindSkeleton('line', $("#WarehouseTable").parent());
            $.ajax({
                type: "POST",
                url: `${baseURL}/Warehouse/UpdateWarehouse`,
                dataType: 'json',
                contentType: 'application/x-www-form-urlencoded; charset=UTF-8',
                data: data,
                headers: {
                    'Authorization': 'Bearer ' + tokenvalue
                },
                beforeSend: function () {
                    showSwitchDashboardSpinner("#btn_save");
                },
                success: function (res) {
                    if (res.statusCode == 401) {
                        UnAuthorized();
                    }
                    else if (res.success) {
                        hideSpinner("#btn_save");
                        $('#modelWarehouse').html('');
                        $("#modelWarehouse").modal('hide');
                        notify("success", "Success", res.message);
                        RemoveSkeleton($("#WarehouseTable").parent());
                        $('#EmailConfigDatatable').DataTable().clear().destroy();
                        redirectToWarehouseList();
                    }
                    else {
                            RemoveSkeleton($("#WarehouseTable").parent());
                            notify("error", "Error", res.message);
                            hideSpinner("#btn_save");
                    }

                },
                error: function (response) {
                    notify("error", "Error", response.message);
                    RemoveSkeleton($("#WarehouseTable").parent());
                    hideSpinner("#btn_save");
                }
            });
        }
    }
       
}


function openLocationsModel(locationID, isNew) {
    BindSkeleton('line', $("#locationsTable").parent());
    let data = {
        'companyId': getCompanyID(),
        'propertyid': gePropertyID(),
        'LocationID': locationID,
        // 'updateLog': updateLog,
        'isNew': isNew
    };
    $.ajax({
        type: "POST",
        url: `/backoffice/Warehouse/Locations`,
        data: data,
        headers: {
            'Authorization': 'Bearer ' + tokenvalue
        },
        success: function (data) {
            $('#modelLocations').html(data);
            $("#modelLocations").modal('show');
            $("#frmLocation").removeData('validator');
            $("#frmLocation").removeData('unobtrusiveValidation');
            $.validator.unobtrusive.parse("#frmLocation");
            if (isNew == true) {
                $("#Edit").addClass('hide');
                $("#Add").removeClass('hide');
            }
            else {
                $("#Add").addClass('hide');
                $("#Edit").removeClass('hide');
            }
            RemoveSkeleton($("#locationsTable").parent());
        },
        error: function () {
            RemoveSkeleton($("#locationsTable").parent());
            notify("error", "Error", "Content Load Fail");
        }
    });
}
function closeModal() {
    $('#modelLocations').html('');
    $("#modelLocations").modal('hide');
}



function submitLocation() {
    let data = $("#frmLocations").serialize();
    var newjsonobj = [].reduce.call(document.forms['frmLocations'].elements, (a, b) => (a[b.name] = b.value, a), {});
    delete newjsonobj.jsonOldData;
    var json = JSON.stringify(newjsonobj, 0, 4);
    let LocationID = $("#locations_LocationID").val();
    //data.push('CompanyID': getEncryptedCompanyID());
    if ($("#frmLocations").valid()) {
        if (LocationID == null || LocationID == '') {
            BindSkeleton('line', $("#locationsTable").parent());
            $.ajax({
                type: "POST",
                url: `${baseURL}/Warehouse/Insertlocations`,
                dataType: 'json',
                contentType: 'application/x-www-form-urlencoded; charset=UTF-8',
                data: data,
                headers: {
                    'Authorization': 'Bearer ' + tokenvalue
                },
                beforeSend: function () {
                    showSwitchDashboardSpinner("#btn_save");
                },
                success: function (res) {
                    if (res.statusCode == 401) {
                        UnAuthorized();
                    }
                    else if (res.success) {
                        hideSpinner("#btn_save");
                        $('#modelWarehouse').html('');
                        $("#modelWarehouse").modal('hide');
                        notify("success", "Success", res.message);
                        RemoveSkeleton($("#locationsTable").parent());
                        $('#locationsTable').DataTable().clear().destroy();
                        redirectTolocationsList();
                    }
                    else {
                        RemoveSkeleton($("#locationsTable").parent());
                        notify("error", "Error", res.message);
                        hideSpinner("#btn_save");
                    }
                },
                error: function (response) {
                    notify("error", "Error", response.message);
                    RemoveSkeleton($("#locationsTable").parent());
                    hideSpinner("#btn_save");

                }
            });
        }
        else {
            BindSkeleton('line', $("#locationsTable").parent());
            $.ajax({
                type: "POST",
                url: `${baseURL}/Warehouse/Updatelocations`,
                dataType: 'json',
                contentType: 'application/x-www-form-urlencoded; charset=UTF-8',
                data: data,
                headers: {
                    'Authorization': 'Bearer ' + tokenvalue
                },
                beforeSend: function () {
                    showSwitchDashboardSpinner("#btn_save");
                },
                success: function (res) {
                    if (res.statusCode == 401) {
                        UnAuthorized();
                    }
                    else if (res.success) {
                        hideSpinner("#btn_save");
                        $('#modelWarehouse').html('');
                        $("#modelWarehouse").modal('hide');
                        notify("success", "Success", res.message);
                        RemoveSkeleton($("#locationsTable").parent());
                        $('#locationsTable').DataTable().clear().destroy();
                        redirectTolocationsList();
                    }
                    else {
                            RemoveSkeleton($("#locationsTable").parent());
                            notify("error", "Error", res.message);
                            hideSpinner("#btn_save");
                    }

                },
                error: function (response) {
                    notify("error", "Error", response.message);
                    RemoveSkeleton($("#locationsTable").parent());
                    hideSpinner("#btn_save");
                }
            });
        }
    }

}

function LocationsList() {
    BindSkeleton('line', $("#locationsTable").parent());
    let data = {
        CompanyID: getEncryptedCompanyID(),
        //PropertyID: gePropertyID(),
        PageNum: 1,
        PageSize: 1000
    }
    $.ajax({
        type: "POST",
        data: JSON.stringify(data),
        url: `${baseURL}/Warehouse/GetlocationsList`,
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
                RemoveSkeleton($("#locationsTable").parent());
                if (data != null && data.data.length > 0) {
                    var dataArray = [];
                    for (key in data.data) {

                        var ActionToAppend = "";

                        if (data.data[key].isDefault != true) {
                            ActionToAppend += '<a class="btn table-btns table-update-button" onclick="openLocationsModel(\'' + data.data[key].locationID + '\',\'' + false + '\')"></a>';
                            ActionToAppend += '<a class="btn table-btns table-delete-button" id = "itemObject_' + key + '" data - itemObject=' + JSON.stringify(data.data[key].trim) + '  onclick = "DeleteLocations(event,\'' + data.data[key].locationID + '\',\'' + data.data[key].locationCode + '\',\'' + key + '\')" ></a > ';
                        }
                        dataArray.push({ "locationCode": data.data[key].locationCode, "locationName": data.data[key].locationName, "Action": ActionToAppend });

                    }

                    $('#locationsTable').DataTable({
                        data: dataArray,
                        columns: [
                            { "data": "locationCode" },
                            { "data": "locationName" },
                            
                            {
                                "data": "Action",
                                className: "text-align-right",
                                orderable: false
                            }
                        ],
                        retrieve: true
                    });
                }
                else {
                    $('#locationsTable').hide();

                    $('#norecoadpage').removeClass('hide');
                }
            }

        },
        error: function (response) {
            notify("error", "Error", response.message);
            RemoveSkeleton($("#locationsTable").parent());
        }
    });
}



function DeleteLocations(e, locationID, locationCode,rowID) {
    let item = $("#itemObject_" + rowID).data("itemobject");
    e.preventDefault();
    Swal.fire({
        title: "<strong> Confirm ?  </strong>",
        icon: "question",
        html:
            "Are you sure want to delete  <b>" + locationCode + "</b> ?",
        showCloseButton: true,
        showCancelButton: true,
        focusConfirm: false,
        focusCancel: false,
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
            if (locationID != null && locationID != undefined && locationID != "") {
                $.ajax({
                    type: "GET",
                    url: `${baseURL}/Warehouse/DeleteLocations?${$.param({ "locationID": locationID})}`,
                    contentType: "application/json;charset=utf-8",
                    dataType: "json",
                    cache: false,
                    beforeSend: function () {
                        //showLoader();
                        BindSkeleton('line', $("#locationsTable").parent());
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
                                RemoveSkeleton($("#locationsTable").parent());
                                $('#locationsTable').DataTable().clear().destroy();
                                redirectTolocationsList();
                            }
                            else {
                                //hideLoader();
                                RemoveSkeleton($("#locationsTable").parent());
                                notify("error", "Error", res.message);
                            }
                        }

                    },
                    error: function (err) {
                        //hideLoader();
                        RemoveSkeleton($("#locationsTable").parent());
                        notify("error", "Error", err.responseText);
                    }
                });
            }
        }
    });
}