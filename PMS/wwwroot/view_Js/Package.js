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
    if ($("#amount").val() == '' || $("#qty").val() == '' || $("#itemId").val() == '' || $("#ServiceFrequncy").val() == '') {
        notify("error", "Error", "Please Fill Value");
    } else if ($("#qty").val() <= 0) {
        notify("error", "Error", "Qty Value is Greater Than 0");
        $("#qty").focus();
    } else {
        let sum = parseInt($("#amount").val()) + parseInt($("#tax").val());
        let total = parseInt(sum) * parseInt($("#qty").val());
        let ActionToAppend = '';
        ActionToAppend += '<a id="delete" class="btn table-btns table-delete-button"></a >'; /*<a class="btn table-btns table-view-button"></a > ';*/

        let newRaw = '';
        newRaw += '<tr service="service' + $('#txtservice').val() + '"><td class="hide" id="RoomTypeID' + RowId + '">' + $("#selRoomTypeID").val() + '</td>';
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
    }
}

function getPackageList() {
    $("#packagetable").DataTable({
        "language":
        {
            "processing": "<div class='overlay custom-loader-background'><i class='fa fa-cog fa-spin custom-loader-color'></i></div>"
        },
        "processing": true, // for show progress bar  
        "serverSide": true, // for process server side  
        "filter": false, // this is for disable filter (search box)  
        "orderMulti": false, // for disable multiple column at once  
        "destroy": true,
        "bAutoWidth": true,
        "responsive": true,
        "aLengthMenu": [50, 100, 200, 250],
        //"scrollCollapse": true,
        //"scrollY": "300px",
        //"scrollX": true,
        //"scrollCollapse": true,
        //"fixedColumns": {
        //    leftColumns: 2
        //},
        dom: "Blfrtip",
        buttons: [
            {
                extend: 'copy',
                className: 'copyButton',
            },
            {
                extend: 'csv',
                className: 'csvButton',
                exportOptions: {
                    columns: [1, 2, 3, 4, 5]
                }
            },
            {
                extend: 'excel',
                className: 'excelButton',
            },
            {
                extend: 'pdf',
                className: 'pdfButton',
                footer: true,
            },
            {
                extend: 'print',
                className: 'printButton',
            },
        ],
        "ajax": {
            "url": `/Package/GetPackageList`,
            "type": "POST",
            "datatype": "json"
        },
        "columns": [
            { "data": "rateName", "name": "Package Name" },
            { "data": "rateCode", "name": "Rate Code" },
            { "data": "startDate", "name": "Start Date" },
            { "data": "endDate", "name": "End Date" },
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
            { "data": "pkgNoOfNight", "name": "Night" },
            { "data": "pkgNoOfNight", "name": "Adults" },
            {
                "data": "rateID", "name": "Action", className: "text-align-right",
                "render": function (data, type, row, full, meta) {
                    let action = "<a class='btn table-btns table-update-button' onclick=EditPackageByID('" + row.companyID + "','" + row.propertyID + "','" + row.rateID + "')></a>   <a class='btn table-btns table-delete-button' onclick=DeleteRatecardByID('" + row.rateID + "','" + row.updateLog + "')></a>";

                    return action;
                }
            },
        ]
    });

    $("#packagetable tr");
    $("#packagetable tr").removeClass("even");
}

function DeletePackageByID(PackageID, updateLog) {
    let url = `${baseURL}/Package/DeletePackage?${$.param({ "PackageID": PackageID, "updateLog": updateLog })}`;
    $.ajax({
        url: url,
        type: "GET",
        dataType: 'json',
        cache: false,
        headers: {
            'Authorization': 'Bearer ' + tokenvalue
        },
        success: function (result) {
            notify("success", "Success", res.message);
            getPackageList();
        },
        error: function (error) {
            alert("error")
        }
    });

}

function EditPackageByID(companyID, propertyID, PackageID) {
    let url = `/Package/EditPacakge?${$.param({ "companyID": companyID, "propertyID": propertyID, "PackageID": PackageID })}`;
    window.location.href = url;
}

function setLableText() {
    var lable = $("#ratecard_StayType_Term").val();
    if (lable == 'Daily') {
        $("#stayLable").text('Night');
    }
    else {
        $("#stayLable").text('Month');
    }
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
    var ckValue = CKEDITOR.instances.FullDescription.getData();
    var ckValue1 = CKEDITOR.instances.FullDescription1.getData();
    $("#ratecard_RateDetail").val(ckValue);
    $("#ratecard_Policy").val(ckValue1);
    if ($("#frm_detail").valid()) {
        serviceForm = $("#frm_detail")[0];
        finalSubmitForm(isEdit);
    }
}

function finalSubmitForm(isEdit) {
    let itemList = [];
    let dataArray = $("#tblrateservices").find('tr');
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
            let addWarehouse = { "ItemID": ItemID, "ItemName": ItemName, "SalesPrice": SalesPrice, "TAX": TAX, "Qty": Qty, "TotalAmt": TotalAmt, "service": service, "RoomTypeID": RoomTypeID };
            itemList.push(addWarehouse);
        }
    }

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

        formDataObject.append('rateservicelist[' + j + '].ItemID', itemList[j].ItemID);
        formDataObject.append('rateservicelist[' + j + '].ItemAmt', itemList[j].SalesPrice);
        formDataObject.append('rateservicelist[' + j + '].GSTAmt', itemList[j].TAX);
        formDataObject.append('rateservicelist[' + j + '].Qty', itemList[j].Qty);
        formDataObject.append('rateservicelist[' + j + '].TotalAmt', itemList[j].TotalAmt);
        formDataObject.append('rateservicelist[' + j + '].ServiceFrequencyType_Term', itemList[j].service);
        formDataObject.append('rateservicelist[' + j + '].RoomTypeID', itemList[j].RoomTypeID);
    }
    //  formDataObject.append('itemlist', JSON.stringify(itemList));
    submitForm(formDataObject, isEdit);
}

function submitForm(input, isEdit) {
    if (isEdit) {
        $.ajax({
            url: `${baseURL}/ratecard/UpdatePackageDetail`,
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
                if (res.success) {
                    notify("success", "Success", res.message);
                    redirectToPackageList();
                }
                else {
                    notify("error", "Error", res.message);
                }
            },
            error: function (err) {
            }
        });
    } else {
        $.ajax({
            url: `${baseURL}/RateCard/InsertPackageDetail`,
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
                notify("success", "Success", res.message);
                redirectToPackageList();
            },
            error: function (err) {
            }
        });
    }
}

function redirectToPackageList() {
    window.location.href = "../package/Index";
}

function fnsetExtrarate() {
    var totalserviceamt = 0; var totalservicetax = 0;
    var totalfoodamt = 0; var totalfoodtax = 0;
    $("#tblrateservices tbody tr").each(function () {
        var strroomtype = $(this).find('td:eq(2)').text();
        var amt = parseFloat($(this).find('td:eq(4)').text());
        var tax = parseFloat($(this).find('td:eq(5)').text());
        var service = $(this).attr('service');
        $("#tblratecarddetails tbody tr").each(function () {

            if ($(this).find('td:eq(1) input').val() == strroomtype) {
                if (service == "serviceFOOD") {
                    totalserviceamt = parseFloat(totalserviceamt) + parseFloat(amt);
                    totalservicetax = parseFloat(totalservicetax) + parseFloat(tax);

                    $(this).find("td:eq(5) input").val(totalserviceamt);
                    $(this).find("td:eq(6) input").val(totalservicetax);
                } else {
                    totalfoodamt = parseFloat(totalfoodamt) + parseFloat(amt);
                    totalfoodtax = parseFloat(totalfoodtax) + parseFloat(tax);

                    $(this).find("td:eq(7) input").val(totalfoodamt);
                    $(this).find("td:eq(8) input").val(totalfoodtax);
                }
            }
        });
    });

    fnCalculateTotal();
    closeModal();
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

function fnRecalculateTotal(text) {
    if (isNaN($(text).parent().parent().find("td:eq(9) input").val()))
        $(text).parent().parent().find("td:eq(9) input").val(parseFloat($(text).val()) + parseFloat(0));
    else
        $(text).parent().parent().find("td:eq(9) input").val(parseFloat($(text).val()) + parseFloat($(text).parent().parent().find("td:eq(9) input").val()));
}

function fnSetPostingFrequency(sel) {
    $("#tblrateservices tr").each(function () {
        $(this).find("td:eq(4) select").val($(sel).val());
        $(this).find("td:eq(5) select").val($(sel).val());
    });
}

function openModal(txt, sel, seltxt) {
    $("#myModal").modal('show');
    $('#txtservice').val(txt);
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
});