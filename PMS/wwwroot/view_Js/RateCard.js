const baseURL = getBaseURL();
const tokenvalue = getToken();
let RowId = 0;
var generalForm;
var serviceForm;

function gotoPreviousTab(id, activeTabName) {
    $("#activeTabName").val(activeTabName);
    $("#" + id).click();
}

function gotoTab(tabNumber) {
    if (tabNumber == 0) {
        $("#general").addClass("show active");
        $("#detail").removeClass("show active");
    }
    if (tabNumber == 1) {
        if (!$("#frm_general").valid()) {
            notify("error", "Error", "Please Fillup General Form");
            $("#activeTabName").val("general");
            window.event.cancelBubble = true;
        }
        else {
            $("#general").removeClass("show active");
            $("#detail").addClass("show active");
            $("#activeTabName").val("detail");
        }
    }
}

function getTax() {
    $("#amount").val($("#itemId").find(':selected').attr('amount'));
    $("#tax").val($("#itemId").find(':selected').attr('tax'));
}

function addNewRecord() {
    if ($("#tblrateservices tbody").find('tr').length > 0)
        RowId = $("#tblrateservices tbody").find('tr').length;

    if ($("#amount").val() == '' || $("#qty").val() == '' || $("#itemId").val() == '' || $("#ServiceFrequncy").val() == '') {
        notify("error", "Error", "Please Fill Value");
    } else if ($("#qty").val() <= 0) {
        notify("error", "Error", "Qty Value is Greater Than 0");
        $("#qty").focus();
    } else {
        for (var i = 0; i <= RowId; i++) {
            if ($("#itemId").val() == $("#itemId" + i).text() && $("#RoomTypeID" + i).text() == $("#selRoomTypeID").val()) {
                notify("error", "Error", "Can not Enter Same Service in One Package");
                $("#itemId").focus();
                return false;
            }
        }

        let sum = parseInt($("#amount").val()) + parseInt($("#tax").val());
        let total = parseInt(sum) * parseInt($("#qty").val());
        let ActionToAppend = '';
        ActionToAppend += '<a id="delete" class="btn table-btns table-delete-button"></a >'; /*<a class="btn table-btns table-view-button"></a > ';*/

        let newRaw = '';
        newRaw += '<tr services="' + $("#itemId").find(':selected').attr('itemtype').toUpperCase() + '"><input type="hidden" id="rateservicelist_' + RowId + '__israteservices" value = false><td class="hide" id="RoomTypeID' + RowId + '">' + $("#selRoomTypeID").val() + '</td>';
        newRaw += '<td class="hide" id = "itemId' + RowId + '" >' + $("#itemId").val() + '</td>';
        newRaw += '<td id="roomTypeName' + RowId + '">' + $("#selRoomTypeID").find(':selected').attr('roomTypeName') + '</td>';
        newRaw += '<td id="itemName' + RowId + '">' + $("#itemId").find(':selected').attr('itemName') + '</td>';
        newRaw += '<td id="amount' + RowId + '">' + $("#amount").val() + '</td>';
        newRaw += '<td id="tax' + RowId + '">' + $("#tax").val() + '</td>';
        newRaw += '<td id="qty' + RowId + '">' + $("#qty").val() + '</td>';
        newRaw += '<td id="total' + RowId + '">' + total + '</td>';
        newRaw += '<td id="service' + RowId + '">' + $("#ServiceFrequncy").val() + '</td>';
        newRaw += '<td>' + ActionToAppend + '</td></tr>';

        $("#tblrateservices").append(newRaw);
        RowId = RowId + 1;
        var old = parseInt(($("#total").text() == '') ? 0 : $("#total").text());
        $("#total").text(parseInt(old) + parseInt(total));

        $("#amount").val('');
        $("#tax").val('');
        $("#qty").val(1);
        $("#itemId").val('');
        $("#ServiceFrequncy").val('');
        fnsetExtrarate();
    }
}

function getRatecardList() {
    BindSkeleton('line', $("#ratecardtable").parent());
    let data = {
        CompanyID: getEncryptedCompanyID(),
        PropertyID: gePropertyID(),
        RateType_Term: 'Room Rate',
        PageNum: 1,
        PageSize: 1000
    }
    $.ajax({
        type: "POST",
        data: JSON.stringify(data),
        url: `${baseURL}/RateCard/GetRateCardList`,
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
                RemoveSkeleton($("#ratecardtable").parent());
                if (data != null && data.data.length > 0) {
                    var dataArray = [];
                    for (key in data.data) {
                        // let RawNo = parseInt(key) + 1;
                        var ActionToAppend = "";

                        ActionToAppend += '<a class="btn table-btns table-update-button" onclick="EditRateCardByID(\'' + data.data[key].companyID + '\',\'' + data.data[key].propertyID + '\',\'' + data.data[key].rateID + '\')"></a>' +
                            '<a class="btn table-btns table-delete-button" id="itemObject_' + key + '"data-itemObject=' + JSON.stringify(data.data[key]).replace(/<(?:.|\n)*?>/gm, '') + '  onclick="DeleteRatecardByID(event ,\'' + data.data[key].rateID + '\',\'' + data.data[key].rateCode + '\',\'' + data.data[key].updateLog + '\',\'' + key + '\')"></a> ';

                        dataArray.push({ "rateCode": data.data[key].rateCode, "rateName": data.data[key].rateName, "startDate": data.data[key].startDate, "endDate": data.data[key].endDate, "isAvailableOnIRS": data.data[key].isAvailableOnIRS, "Action": ActionToAppend });

                    }
                    $('#ratecardtable').DataTable({
                        data: dataArray,
                        columns: [
                            { "data": "rateCode" },
                            { "data": "rateName" },
                            { "data": "rateCode" },
                            { "data": "rateCode" },
                            {
                                "data": "isAvailableOnIRS", "name": "IRS",
                                "render": function (data, type, row, full, meta) {
                                    let action = "";
                                    if (row.isAvailableOnIRS) {
                                        action = "<span class='dotgreen'></span>";
                                    }
                                    else {
                                        action = "<span class='dotred'></span>";
                                    }

                                    return action;
                                }
                            },
                            {
                                "data": "Action",
                                className: "text-align-right",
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
                    $('#ratecardtable').hide();

                    $('#norecoadpage').removeClass('hide');
                }
                let actionLogData = {
                    CompanyID: getEncryptedCompanyID(),
                    PropertyID: gePropertyID(),
                    UserID: getUserID(),
                    PageURL: window.location.href,
                    AssociationType_Term: 'RateCard',
                    OperationType_Term: 'SELECT',
                    EntityName: 'pro_ratecard',
                    APIName: `${baseURL}/RateCard/GetRateCardList`,
                    MethodName: 'pro_ratecard_GetList',
                    Narration: 'Get List of Floor'
                }
                actionLog(actionLogData);
            }


        },
        error: function (response) {
            //toastr.error('Error', response);
            notify("error", "Error", response.message);
        }
    });
}

function DeleteRatecardByID(e, rateID, rateCode, updateLog, rowID) {
    let item = $("#itemObject_" + rowID).data("itemobject");

    e.preventDefault();
    Swal.fire({
        title: "<strong> Confirm ?  </strong>",
        icon: "question",
        html:
            "Are you sure want to delete  <b>" + rateCode + "</b> ?",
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
            if (rateID != null && rateID != undefined && rateID != "") {
                $.ajax({
                    type: "GET",
                    url: `${baseURL}/RateCard/DeleteRatecard?${$.param({ "RatecardID": rateID, "updateLog": updateLog })}`,
                    contentType: "application/json;charset=utf-8",
                    dataType: "json",
                    cache: false,
                    beforeSend: function () {
                        //showLoader();
                        BindSkeleton('line', $("#ratecardtable").parent());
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
                                    AssociationID: rateID,
                                    UserID: getUserID(),
                                    PageURL: window.location.href,
                                    AssociationType_Term: 'RateCard',
                                    OperationType_Term: 'DELETE',
                                    EntityName: 'pro_ratecard',
                                    APIName: `${baseURL}/RateCard/DeleteRatecard`,
                                    MethodName: 'pro_ratecard_Delete',
                                    OldJSON: JSON.stringify(item),
                                    Narration: 'RateCard ' + rateCode + ' is Deleted'
                                }
                                actionLog(actionLogData);
                                //hideLoader();
                                RemoveSkeleton($("#ratecardtable").parent());
                                $('#ratecardtable').DataTable().clear().destroy();
                                getRatecardList();
                                //window.location.reload();
                            }
                            else {
                                //hideLoader();
                                RemoveSkeleton($("#ratecardtable").parent());
                                notify("error", "Error", res.message);
                            }
                        }

                    },
                    error: function (err) {
                        //hideLoader();
                        RemoveSkeleton($("#ratecardtable").parent());
                        notify("error", "Error", err.responseText);
                    }
                });
            }
        }
    });
}

function EditRateCardByID(companyID, propertyID, rateID) {
    let url = `/RateCard/EditRatecard?${$.param({ "companyID": companyID, "propertyID": propertyID, "RatecardID": rateID })}`;
    window.location.href = url;
    showLoader();
}

function submitRatecardForm() {
    $("#ratecard_PropertyID").val(gePropertyID());
    $("#ratecard_CompanyID").val(getEncryptedCompanyID());

    if ($("#frm_general").valid()) {
        generalForm = $("#frm_general")[0];
        $("#activeTabName").val("detail");
        $("#nav_detail").click();
    }
}

function submitserviceForm(isEdit) {
    var ckValue = CKEDITOR.instances.ratecard_RateDetail.getData();
    var ckValue1 = CKEDITOR.instances.ratecard_Policy.getData();
    $("#ratecard_RateDetail").val(ckValue);
    $("#ratecard_Policy").val(ckValue1);
    if ($("#frm_detail").valid()) {
        showSpinner("#editRateCard");
        serviceForm = $("#frm_detail")[0];
        finalSubmitForm(isEdit);
    }
}

function finalSubmitForm(isEdit) {
    let itemList = [];
    let dataArray = $("#tblrateservices tbody").find('tr');
    let lenth = parseInt(dataArray.length);
    // Save important data into new Array
    for (var i = 0; i <= lenth; i++) {
        if ($("#itemId" + i).text() != '') {
            let RoomTypeID = $("#RoomTypeID" + i).text();
            let ItemID = $("#itemId" + i).text();
            let ItemName = $("#itemName" + i).text();
            let SalesPrice = $("#amount" + i).text();
            let TAX = $("#tax" + i).text();
            let Qty = $("#qty" + i).text();
            let TotalAmt = $("#total" + i).text();
            let service = $("#service" + i).text();
            let isservice = $("#rateservicelist_" + i + "__israteservices").val();
            let rateServiceID = ($("#rateservicelist_" + i + "__RateServiceID").val() == undefined ? null : $("#rateservicelist_" + i + "__RateServiceID").val());
            let updateLog = ($("#rateservicelist_" + i + "__UpdateLog").val() == undefined ? '' : $("#rateservicelist_" + i + "__UpdateLog").val());
            let addWarehouse = {
                "ItemID": ItemID, "ItemName": ItemName, "SalesPrice": SalesPrice, "TAX": TAX,
                "Qty": Qty, "TotalAmt": TotalAmt, "service": service, "RoomTypeID": RoomTypeID,
                "israteservices": isservice, "RateServiceID": rateServiceID, "UpdateLog": updateLog
            };
            itemList.push(addWarehouse);
        }
    }

    let roomtypeList = [];
    $("#tblratecarddetails tbody tr").each(function () {
        if ($(this).find("td:eq(0) input").is(':checked')) {
            let RoomTypeID = $(this).find("td:eq(1)").attr('roomtypeid');
            let RoomTypeName = $(this).find("td:eq(1)").text();
            let TotalDeposit = $(this).find("td:eq(2) input").val();
            let RackRate = $(this).find("td:eq(3) input").val();
            let RackRateGST = $(this).find("td:eq(4) input").val();
            let FoodRate = $(this).find("td:eq(5) input").val();
            let FoodRateGST = $(this).find("td:eq(6) input").val();
            let ExtraService = $(this).find("td:eq(7) input").val();
            let ExtraServiceGST = $(this).find("td:eq(8) input").val();
            let TotalRate = $(this).find("td:eq(9) input").val();
            let addWarehouse = {
                "RoomTypeID": RoomTypeID, "RoomTypeName": RoomTypeName, "TotalDeposit": TotalDeposit, "RackRate": RackRate, "RackRateGST": RackRateGST,
                "FoodRate": FoodRate, "FoodRateGST": FoodRateGST, "ExtraService": ExtraService, "ExtraServiceGST": ExtraServiceGST, "TotalRate": TotalRate
            };
            roomtypeList.push(addWarehouse);
        }
    });

    if (roomtypeList.length == 0) {
        notify("error", "Error", "Please Select any one Room Type");
        hideSpinner("#editRateCard");
        return false;
    }

    var newjsonobj = [].reduce.call(document.forms['frm_general'].elements, (a, b) => (a[b.name] = b.value, a), {});
    var newjsonobj1 = [].reduce.call(document.forms['frm_detail'].elements, (a, b) => (a[b.name] = b.value, a), {});
    delete newjsonobj.jsonOldData;
    // var json = JSON.stringify(newjsonobj, 0, 4);

    var jsonarre = [];
    jsonarre.push(newjsonobj);
    jsonarre.push(newjsonobj1);
    var json = JSON.stringify(jsonarre);
    var mainForm = [generalForm, serviceForm]
    var formDataObject = new FormData(); // using additional FormData object
    for (var i = 0; i < 2; i++) {
        var form = mainForm[i];
        var data = new FormData(form);
        var formValues = data.entries()
        while (!(ent = formValues.next()).done) {

            // Note the change here
            formDataObject.append(`${ent.value[0]}`, ent.value[1])
        }
    }
    for (var j = 0; j < itemList.length; j++) {

        formDataObject.append('rateservicelist[' + j + '].RateServiceID', itemList[j].RateServiceID);
        formDataObject.append('rateservicelist[' + j + '].ItemID', itemList[j].ItemID);
        formDataObject.append('rateservicelist[' + j + '].ItemAmt', itemList[j].SalesPrice);
        formDataObject.append('rateservicelist[' + j + '].GSTAmt', itemList[j].TAX);
        formDataObject.append('rateservicelist[' + j + '].Qty', itemList[j].Qty);
        formDataObject.append('rateservicelist[' + j + '].TotalAmt', itemList[j].TotalAmt);
        formDataObject.append('rateservicelist[' + j + '].ServiceFrequencyType_Term', itemList[j].service);
        formDataObject.append('rateservicelist[' + j + '].RoomTypeID', itemList[j].RoomTypeID);
        formDataObject.append('rateservicelist[' + j + '].israteservices', itemList[j].israteservices);
        formDataObject.append('rateservicelist[' + j + '].UpdateLog', itemList[j].UpdateLog);
    }

    for (var j = 0; j < roomtypeList.length; j++) {
        formDataObject.append('roomtypelist[' + j + '].RoomTypeID', roomtypeList[j].RoomTypeID);
        formDataObject.append('roomtypelist[' + j + '].RoomTypeName', roomtypeList[j].RoomTypeName);
        formDataObject.append('roomtypelist[' + j + '].TotalDeposit', roomtypeList[j].TotalDeposit);
        formDataObject.append('roomtypelist[' + j + '].RackRate', roomtypeList[j].RackRate);
        formDataObject.append('roomtypelist[' + j + '].RackRateGST', roomtypeList[j].RackRateGST);
        formDataObject.append('roomtypelist[' + j + '].FoodRate', roomtypeList[j].FoodRate);
        formDataObject.append('roomtypelist[' + j + '].FoodRateGST', roomtypeList[j].FoodRateGST);
        formDataObject.append('roomtypelist[' + j + '].ExtraService', roomtypeList[j].ExtraService);
        formDataObject.append('roomtypelist[' + j + '].ExtraServiceGST', roomtypeList[j].ExtraServiceGST);
        formDataObject.append('roomtypelist[' + j + '].TotalRate', roomtypeList[j].TotalRate);
        formDataObject.append('roomtypelist[' + j + '].BedType_Term', 'test');
        formDataObject.append('roomtypelist[' + j + '].MapRoomTypeName_Term', 'test');
    }
    //  formDataObject.append('itemlist', JSON.stringify(itemList));
    submitForm(formDataObject, isEdit, json);
}

function submitForm(input, isEdit, json) {

    if (isEdit) {
        $.ajax({
            url: `${baseURL}/ratecard/UpdateRatecardDetail`,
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
                    notify("success", "Success", res.message);
                    let actionData = {
                        CompanyID: getEncryptedCompanyID(),
                        PropertyID: gePropertyID(),
                        AssociationID: $("#ItemID").val(),
                        UserID: getUserID(),
                        PageURL: window.location.href,
                        AssociationType_Term: 'RateCard',
                        OperationType_Term: 'UPDATE',
                        EntityName: 'pro_ratecard',
                        APIName: `${baseURL}/ratecard/UpdateRatecardDetail`,
                        MethodName: 'pro_ratecard_Update',
                        NewJSON: json,//JSON.stringify(input),
                        OldJSON: $("#ratecard_jsonOldData").val(),
                        Narration: 'RateCard ' + $("#ratecard_RateCode").val() + ' is Updated'
                    }
                    actionLog(actionData);
                    redirectToRatecardList();
                }
                else {
                    hideSpinner("#editRateCard");
                    if (res.statusValueCode != 1) {
                        errorMeassgaeAlert(res.message);
                    }
                    else {
                        notify("error", "Error", res.message);
                    }

                    //hideLoader();
                    //notify("error", "Error", res.message);
                }
            },
            error: function (err) {
                hideSpinner("#editRateCard");
            }
        });
    } else {
        $.ajax({
            url: `${baseURL}/RateCard/InsertRatecardDetail`,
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
                } else if (res.success) {
                    hideLoader();
                    notify("success", "Success", res.message);
                    let actionData = {
                        CompanyID: getEncryptedCompanyID(),
                        PropertyID: gePropertyID(),
                        AssociationID: res.data,
                        UserID: getUserID(),
                        PageURL: window.location.href,
                        AssociationType_Term: 'RateCard',
                        OperationType_Term: 'INSERT',
                        EntityName: 'pro_ratecard',
                        APIName: `${baseURL}/RateCard/InsertRatecardDetail`,
                        MethodName: 'pro_ratecard_Insert',
                        NewJSON: json,//JSON.stringify(input),
                        Narration: 'RateCard ' + $("#ratecard_RateCode").val() + ' is Inserted'
                    }
                    actionLog(actionData);
                    redirectToRatecardList();
                }
                else {
                    hideSpinner("#editRateCard");
                    notify("error", "Error", res.message);
                }
            },
            error: function (err) {
                hideSpinner("#editRateCard");
            }
        });
    }
}

function errorMeassgaeAlert(message) {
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
            showLoader();
            window.location.reload();
            hideLoader();
        }
        else {
            redirectToRatecardList();
        }
    });
}

function redirectToRatecardList() {
    window.location.href = "../ratecard/Index";
}

//function fnsetExtrarate() {
//    var ratecardtr = $("#tblratecarddetails tbody tr:eq(" + $('#trIndex').val() + ")");
//    var foodamt = 0; var foodtax = 0;
//    var extraamt = 0; var extratax = 0;
//    var otheramt = 0; var othertax = 0;

//    if ($("#IsEdit").val()) {
//        $("#tblrateservices tbody tr").each(function () {
//            var strroomtype = $(this).find('td:eq(2)').text();
//            var amt = parseFloat($(this).find('td:eq(4)').text());
//            var tax = parseFloat($(this).find('td:eq(5)').text());

//            if (ratecardtr.find('td:eq(1)').text() == strroomtype) {
//                if ($(this).attr('service') == "FOOD") {
//                    foodamt = parseFloat(foodamt) + parseFloat(amt);
//                    foodtax = parseFloat(foodtax) + parseFloat(tax);
//                } else if ($(this).attr('service') == "EXTRA") {
//                    extraamt = parseFloat(extraamt) + parseFloat(amt);
//                    extratax = parseFloat(extratax) + parseFloat(tax);
//                } else {
//                    otheramt = parseFloat(otheramt) + parseFloat(amt);
//                    othertax = parseFloat(othertax) + parseFloat(tax);
//                }
//            }
//        });

//        ratecardtr.find("td:eq(5) input").val(parseFloat(foodamt) + parseFloat(parseFloat(otheramt) - parseFloat(ratecardtr.find("td:eq(5) input").val())));
//        ratecardtr.find("td:eq(6) input").val(foodtax + parseFloat(ratecardtr.find("td:eq(6) input").val()));
//        ratecardtr.find("td:eq(7) input").val(extraamt + parseFloat(ratecardtr.find("td:eq(7) input").val()));
//        ratecardtr.find("td:eq(8) input").val(extratax + parseFloat(ratecardtr.find("td:eq(8) input").val()));
//    } else {
//        ratecardtr.find("td:eq(5) input").val(0.00);
//        ratecardtr.find("td:eq(6) input").val(0.00);
//        ratecardtr.find("td:eq(7) input").val(0.00);
//        ratecardtr.find("td:eq(8) input").val(0.00);

//        $("#tblrateservices tbody tr").each(function () {
//            var strroomtype = $(this).find('td:eq(2)').text();
//            var amt = parseFloat($(this).find('td:eq(4)').text());
//            var tax = parseFloat($(this).find('td:eq(5)').text());

//            if (ratecardtr.find('td:eq(1)').text() == strroomtype) {
//                if ($(this).attr('service') == "FOOD") {
//                    foodamt = parseFloat(foodamt) + parseFloat(amt);
//                    foodtax = parseFloat(foodtax) + parseFloat(tax);
//                } else if ($(this).attr('service') == "EXTRA") {
//                    extraamt = parseFloat(extraamt) + parseFloat(amt);
//                    extratax = parseFloat(extratax) + parseFloat(tax);
//                }
//            }
//        });

//        ratecardtr.find("td:eq(5) input").val(foodamt);
//        ratecardtr.find("td:eq(6) input").val(foodtax);
//        ratecardtr.find("td:eq(7) input").val(extraamt);
//        ratecardtr.find("td:eq(8) input").val(extratax);
//    }

//    fnCalculateTotal();
//    closeModal();
//}

function fnsetExtrarate(type) {
    var ratecardtr = $("#tblratecarddetails tbody tr:eq(" + $('#trIndex').val() + ")");
    var foodamt = 0; var foodtax = 0;
    var extraamt = 0; var extratax = 0;

    ratecardtr.find("td:eq(5) input").val(0.00);
    ratecardtr.find("td:eq(6) input").val(0.00);
    ratecardtr.find("td:eq(7) input").val(0.00);
    ratecardtr.find("td:eq(8) input").val(0.00);

    $("#tblrateservices tbody tr").each(function () {
        var strroomtype = $(this).find('td:eq(2)').text();
        var amt = parseFloat($(this).find('td:eq(4)').text());
        var tax = parseFloat($(this).find('td:eq(5)').text());

        if (ratecardtr.find('td:eq(1)').text() == strroomtype) {
            if ($(this).attr('services') == "FOOD") {
                foodamt = parseFloat(foodamt) + parseFloat(amt);
                foodtax = parseFloat(foodtax) + parseFloat(tax);
            } else {
                extraamt = parseFloat(extraamt) + parseFloat(amt);
                extratax = parseFloat(extratax) + parseFloat(tax);
            }
        }
    });

    ratecardtr.find("td:eq(5) input").val(foodamt);
    ratecardtr.find("td:eq(6) input").val(foodtax);
    ratecardtr.find("td:eq(7) input").val(extraamt);
    ratecardtr.find("td:eq(8) input").val(extratax);

    fnCalculateTotal();
    if (type == 'Save') {
        closeModal();
    }
}

function fnCalculateTotal() {
    $("#tblratecarddetails tr").each(function () {
        $(this).find("td:eq(9) input").val(0.00);

        $(this).find("td:eq(9) input").val(
            parseFloat($(this).find("td:eq(3) input").val())
            + parseFloat($(this).find("td:eq(4) input").val())
            + parseFloat($(this).find("td:eq(5) input").val())
            + parseFloat($(this).find("td:eq(6) input").val())
            + parseFloat($(this).find("td:eq(7) input").val())
            + parseFloat($(this).find("td:eq(8) input").val())
        );
    });
}

function fnRecalculateTotal(obj) {
    var sum = 0;
    $(obj).parents("tr").find(".calculate-sum").each(function () {
        if ($(this).val() != "") {
            sum = sum + parseFloat($(this).val());
        }
    })
    $(obj).parents("tr").find(".total-amt").val(sum);
    //if (isNaN($(text).parent().parent().find("td:eq(9) input").val()))
    //    $(text).parent().parent().find("td:eq(9) input").val(parseFloat($(text).val()) + parseFloat(0));
    //else
    //    $(text).parent().parent().find("td:eq(9) input").val(parseFloat($(text).val()) + parseFloat($(text).parent().parent().find("td:eq(9) input").val()));

}

function fnSetPostingFrequency(sel) {
    $("#tblrateservices tr").each(function () {
        $(this).find("td:eq(4) select").val($(sel).val());
        $(this).find("td:eq(5) select").val($(sel).val());
    });
}

//function openModal(txt, sel, seltxt, IsEdit, td) {
//    $("#myModal").modal('show');
//    $('#txtservice').val(txt);
//    $('#IsEdit').val(IsEdit);
//    $('#trIndex').val($(td).closest('tr').index());
//    if (sel != "" && sel != null && typeof (sel) != undefined) {
//        $("#selRoomTypeID").val(sel);
//        $("#selRoomTypeID").attr('disabled', 'true');

//        $("#tblrateservices tbody tr").each(function () {
//            if ($(this).find('td:eq(2)').text() != seltxt)
//                $(this).hide();
//        });
//    }
//}

function openModal(sel, seltxt, td) {
    $("#myModal").modal('show');
    $('#trIndex').val($(td).closest('tr').index());

    //$("#itemId option").hide();
    //if ($(td).closest('td').index() == 5) {        
    //    $("#itemId").children("option[services^=FOOD]").show();
    //} else {
    //    $("#itemId").children("option[services^!=FOOD]").show();
    //}

    if (sel != "" && sel != null && typeof (sel) != undefined) {
        $("#selRoomTypeID").val(sel);
        $("#selRoomTypeID").attr('disabled', 'true');

        $("#tblrateservices tbody tr").each(function () {
            if ($(this).find('td:eq(2)').text() != seltxt)
                $(this).hide();
        });
    }
}

function closeModal() {
    $("#tblrateservices tbody tr").each(function () {
        $(this).show();
    });
    $("#selRoomTypeID").val('');
    $("#myModal").modal('hide');
}

$("#tblrateservices").on("click", ".table-delete-button", function () {
    let totalvalue = $(this).closest("tr").find("td:nth-child(6)").text();
    var existingvalue = $("#total").text();
    $("#total").text(parseInt(existingvalue) - parseInt(totalvalue));
    $(this).closest("tr").remove();
    fnsetExtrarate();
});

$("#chkAll").change(function () {
    var table = $("#tblratecarddetails");
    $('td input:checkbox', table).prop('checked', this.checked);
});

$("#amount").change(function () {
    $.ajax({
        url: `${baseURL}/ReservationTransaction/GetItemTax?${$.param({ "ItemID": $("#itemId").val(), "ItemAmt": $("#amount").val() })}`,
        type: "POST",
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
                if (res.data.taxAmount != null && res.data.taxAmount != "" && typeof (res.data.taxAmount) != undefined)
                    $("#tax").val(res.data.taxAmount);
            }
            else {
                if (res.statusValueCode != 1) {
                    errorMeassgaeAlert(res.message);
                }
                else {
                    notify("error", "Error", res.message);
                }
            }
        },
        error: function (err) {
        }
    });
});