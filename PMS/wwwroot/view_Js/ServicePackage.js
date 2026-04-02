let baseURL = getBaseURL();
let tokenvalue = getToken();
let RowId = 0;
var generalForm;
var serviceForm;

$(window).on('load', function () {
    hideLoader();
    $("#activeTabName").val("general");
    $('.selectpicker').selectpicker();
    $("#ratecard_CompanyID").val(getCompanyID());
    $("#ratecard_PropertyID").val(gePropertyID());
    $("#qty").val(1);

    $("#amount").keyup(function (event) {
        if (event.which != 8 && isNaN(event.key)) {
            event.preventDefault(); //stop character from entering input
        }
        else {
            let amount = $("#amount").val();
            let itemId = $("#itemId").val();
            $.ajax({
                type: "POST",
                url: `${baseURL}/Common/GetItemTax?${$.param({ "itemId": itemId, "amount": amount })}`,
                contentType: "application/json;charset=utf-8",
                dataType: "json",
                headers: {
                    'Authorization': 'Bearer ' + tokenvalue
                },
                success: function (data) {
                    $("#tax").val(data.data);
                },
                error: function (response) {
                    //notify("error", "Error", response.message);
                }
            });
        }
    });

    let dataArray = $("#tblrateservices tbody").find('tr');
    RowId = parseInt(dataArray.length);

    $("#tblrateservices").on("click", ".table-delete-button", function () {
        let totalvalue = $(this).closest("tr").find("td:nth-child(6)").text();
        var existingvalue = $("#total").text();
        $("#total").text(parseInt(existingvalue) - parseInt(totalvalue));
        $(this).closest("tr").remove();

    });
});

function submitGeneralForm() {
    if ($("#frm_general").valid()) {
        generalForm = $("#frm_general")[0];
        $("#activeTabName").val("detail");
        $("#nav_detail").click();
    }

}

function submitserviceForm(type) {
    var ckValue = CKEDITOR.instances.FullDescription.getData();
    var ckValue1 = CKEDITOR.instances.FullDescription1.getData();
    $("#ratecard_RateDetail").val(ckValue);
    $("#ratecard_Policy").val(ckValue1);
    if ($("#frm_detail").valid()) {
        showSpinner("#saveService");
        serviceForm = $("#frm_detail")[0];
        finalSubmitForm(type);
    }
}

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
    if ($("#amount").val() == '' || $("#qty").val() == '' || $("#itemId").val() == '' || $("#ServiceFrequncy").val() == '') {
        notify("error", "Error", "Please Fill Value");
        return false;
    }
    if ($("#amount").val() == 0) {
        notify("error", "Error", "Amount Shuld not be Zero");
        $("#amount").focus();
        return false;
    }
    else if ($("#qty").val() <= 0) {
        notify("error", "Error", "Qty Value is Greater Than 0");
        $("#qty").focus();
        return false;
    }
    else {
        let dataArray = $("#tblrateservices").find('tr');
        let lenth = parseInt(dataArray.length);
        for (var i = 0; i <= lenth; i++) {
            if ($("#itemId").val() == $("#rateservicelist_" + i + "__ItemID").val()) {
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
        newRaw += '<tr><input type=hidden id="rateservicelist_' + RowId + '__ItemID" value="' + $("#itemId").val() + '"><td class="hide" id="itemId' + RowId + '">' + $("#itemId").val() + '</td><td id="itemName' + RowId + '">' + $("#itemId").find(':selected').attr('itemName') + '</td><td id="amount' + RowId + '"> ' + $("#amount").val() + '</td><td id="tax' + RowId + '">' + $("#tax").val() + '</td><td id="qty' + RowId + '">' + $("#qty").val() + '</td><td id="total' + RowId + '">' + total + '</td><td id="service' + RowId + '">' + $("#ServiceFrequncy").val() + '</td><td> ' + ActionToAppend + ' </td></tr>';
        $("#tblrateservices").append(newRaw);
        RowId = RowId + 1;
        var old = parseInt(($("#total").text() == '') ? 0 : $("#total").text());
        $("#total").text(parseInt(old) + parseInt(total));

        $("#amount").val('');
        $("#tax").val('');
        $("#qty").val(1);
        $("#itemId").val('');
        $("#ServiceFrequncy").val('');
    }

}

function finalSubmitForm(type) {

    let itemList = [];
    let dataArray = $("#tblrateservices").find('tr');
    let lenth = parseInt(dataArray.length);
    // Save important data into new Array
    for (var i = 0; i <= lenth; i++) {
        if ($("#itemId" + i).text() != '') {
            let ItemID = '';
            if (type) {
                ItemID = $("#itemId" + i).text();
            }
            else {
                ItemID = $("#rateservicelist_" + i + "__ItemID").val();
            }
            let ItemName = $("#itemName" + i).text();
            let SalesPrice = $("#amount" + i).text();
            let TAX = $("#tax" + i).text();
            let Qty = $("#qty" + i).text();
            let TotalAmt = $("#total" + i).text();
            let service = $("#service" + i).text();
            let isservice = ($("#rateservicelist_" + i + "__israteservices").val() == undefined ? false : $("#rateservicelist_" + i + "__israteservices").val());
            let rateServiceID = ($("#rateservicelist_" + i + "__RateServiceID").val() == undefined ? null : $("#rateservicelist_" + i + "__RateServiceID").val());
            let updateLog = ($("#rateservicelist_" + i + "__UpdateLog").val() == undefined ? '' : $("#rateservicelist_" + i + "__UpdateLog").val());

            let addWarehouse = {
                "ItemID": ItemID, "ItemName": ItemName, "SalesPrice": SalesPrice, "TAX": TAX,
                "Qty": Qty, "TotalAmt": TotalAmt, "service": service, "israteservices": isservice, "RateServiceID": rateServiceID, "UpdateLog": updateLog
            };
            itemList.push(addWarehouse);
        }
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
        formDataObject.append('rateservicelist[' + j + '].israteservices', itemList[j].israteservices);
        formDataObject.append('rateservicelist[' + j + '].UpdateLog', itemList[j].UpdateLog);

    }
    //  formDataObject.append('itemlist', JSON.stringify(itemList));
    submitServicePackageForm(formDataObject, type, json);
}

function submitServicePackageForm(input, type, json) {
    if (type) {
        $.ajax({
            url: `${baseURL}/RateCard/InsertServiceRateCard`,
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
                        AssociationType_Term: 'ServicePackag',
                        OperationType_Term: 'INSERT',
                        EntityName: 'pro_ratecard',
                        APIName: `${baseURL}/RateCard/InsertServiceRateCard`,
                        MethodName: 'pro_ratecard_Insert',
                        NewJSON: json,//JSON.stringify(input),
                        Narration: 'ServicePackag ' + $("#ratecard_RateName").val() + ' is Inserted'
                    }
                    actionLog(actionData);
                    notify("success", "Success", res.message);
                    redirectToServiceList();
                }
                else {
                    hideSpinner("#saveService");
                    notify("error", "Error", res.message);
                }


            },
            error: function (err) {
                hideSpinner("#saveService");
                notify("error", "Error", err.message);
            }
        });
    }
    else {
        $.ajax({
            url: `${baseURL}/RateCard/UpdateServiceRateCard`,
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
                        AssociationID: $("#ratecard_RateID").val(),
                        UserID: getUserID(),
                        PageURL: window.location.href,
                        AssociationType_Term: 'ServicePackag',
                        OperationType_Term: 'UPDATE',
                        EntityName: 'pro_ratecard',
                        APIName: `${baseURL}/RateCard/UpdateServiceRateCard`,
                        MethodName: 'pro_ratecard_Update',
                        NewJSON: json,//JSON.stringify(input),
                        OldJSON: $("#ratecard_jsonOldData").val(),
                        Narration: 'ServicePackag ' + $("#ratecard_RateName").val() + ' is Updated'
                    }
                    actionLog(actionData);
                    notify("success", "Success", res.message);
                    redirectToServiceList();
                }
                else {
                    hideSpinner("#saveService");
                    if (res.statusValueCode != 1) {
                        var rateCartId = $("#ratecard_RateID").val();
                        errorMeassgaeAlert(rateCartId, res.message);
                    }
                    else {
                        notify("error", "Error", res.message);
                    }

                    //hideLoader();
                    //notify("error", "Error", res.message);
                }
            },
            error: function (err) {
                hideSpinner("#saveService");
                notify("error", "Error", err.message);
            }
        });
    }

}

function redirectToServiceList() {
    window.location.href = "../Service/Index";
}

function errorMeassgaeAlert(rateCartId, message) {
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
            //var base_url = window.location.origin;
            //window.location.href = base_url +`/Service/ServicePackageEdit?${$.param({ "companyID": companyID, "propertyID": propertyID, "RatecardID": rateCartId })}`;
        }
        else {
            redirectToServiceList();
        }
    });
}
