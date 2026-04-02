let baseURL = getBaseURL();
let tokenvalue = getToken();

$(window).on('load', function () {
    getAccountList();
});

let date = new Date();
let firstDate = new Date(date.getFullYear(), date.getMonth(), 1);
let lastDate = new Date(date.getFullYear(), date.getMonth() + 1, 0);

$('#dateRangePicker').daterangepicker({
    "showDropdowns": true,
    ranges: {
        'Today': [moment(), moment()],
        'Yesterday': [moment().subtract(1, 'days'), moment().subtract(1, 'days')],
        'Last 7 Days': [moment().subtract(6, 'days'), moment()],
        'Last 30 Days': [moment().subtract(29, 'days'), moment()],
        'This Month': [moment().startOf('month'), moment().endOf('month')],
        'Last Month': [moment().subtract(1, 'month').startOf('month'), moment().subtract(1, 'month').endOf('month')]
    },
    "alwaysShowCalendars": true,
    "startDate": firstDate,
    "endDate": lastDate,
    "cancelClass": "btn-secondary"
}, function (start, end, label) {
    console.log('New date range selected: ' + start.format('YYYY-MM-DD') + ' to ' + end.format('YYYY-MM-DD') + ' (predefined range: ' + label + ')');
    firstDate = start.format('YYYY-MM-DD');
    lastDate = end.format('YYYY-MM-DD');
});

function openModal(acctID, isNew, Type) {
    let data = {
        'companyId': getEncryptedCompanyID(),
        'propertyid': gePropertyID(),
        'acctID': acctID,
        'isNew': isNew
    };
    showLoader();

    $.ajax({
        type: "POST",
        url: '/BackOffice/Account/AccountCreate',
        //contentType: "application/json;charset=utf-8",
        data: data,
        //datatype: "json",
        success: function (data) {
            $('#myModal').html(data);
            $("#myModal").modal('show');
            $("#frmAccount").removeData('validator');
            $("#frmAccount").removeData('unobtrusiveValidation');
            $.validator.unobtrusive.parse("#frmAccount");
            if (isNew == true) {
                $("#Edit").addClass('hide');
                $("#Add").removeClass('hide');
            }
            else {
                $("#Add").addClass('hide');
                $("#Edit").removeClass('hide');
            }
            if (Type != null) {
                if (Type.toUpperCase() == "LIABILITY" || Type.toUpperCase() == "ASSET") {
                    $("#Taxdiv").css("display", "none")
                }
                else {
                    $("#Taxdiv").css("display", "")
                }
            }

            hideLoader();
        },
        error: function () {
            notify("error", "Error", "Content Load Fail");
            hideLoader();
        }
    });
}

function openAccountLedger(acctID, accName) {

    $('#accName').text(accName);
    $('#accId').val(acctID);
    $("#dateSelectionModal").modal('show');
}
function getAccountList() {

    $("#accounttable").DataTable({
        "language":
        {
            "processing": "<div class='overlay custom-loader-background'><i class='fa fa-cog fa-spin custom-loader-color'></i></div>"
        },
        "language": {
            "processing": "Wait Data Are Loading...!!!"
        },
        //"serverSide": true,
        "ordering": false,
        "orderMulti": false,
        "destroy": true,
        "bAutoWidth": true,
        "responsive": true,
        "bPaginate": false,
        //"dom": "rtip",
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
                exportOptions: {
                    columns: [0,1, 2, 3]
                }
            },
        ],
        "ajax": {
            "url": `/Account/GetAccountList`,
            "type": "POST",
            "datatype": "json"
        },
        "columns": [
            { "data": "accountCode", "name": "AccountCode" },
            { "data": "accountName", "name": "AccountName" },
            { "data": "currentBalance", "name": "Balance", "className": "text-align-right", "render": $.fn.dataTable.render.number('', '.', 2, '') },
            { "data": "accountPurpose_Term", "name": "Type" },
            {
                "data": "acctID", "name": "Action", className: "text-align-right",
                "render": function (data, type, row, full, meta) {
                    let Action = '';
                    if (row.isDefaultAccount == true) {

                        //action = '<a class="btn table-btns table-update-button" onclick="openModal(\'' + row.acctID + '\',\'' + false + '\',\'' + row.subGroupName + '\')"></a> ';
                        Action += '<div class="dropdown dropleft show">';
                        Action += '<a class="btn action-dropdown-btn p-0" href = "#" role = "button" id = "dropdownMenuLink" data-toggle="dropdown" aria-haspopup="true" aria - expanded="false">';
                        Action += '<img src="../../media/local-images/icons/option-menu-icon.svg" />';
                        Action += '</a>';
                        Action += ' <div class="dropdown-menu action-dropdown dropdown-actionMenu" aria-labelledby="dropdownMenuLink" >';
                        Action += ' <ul>';
                        Action += '<li><a href="javascript:;" onclick="openModal(\'' + row.acctID + '\',\'' + false + '\',\'' + row.groupName + '\')">Edit Account</a></li>';
                        Action += ' </ul>';
                        Action += '<ul>';
                        Action += '<li><a href="javascript:;" onclick="openAccountLedger(\'' + row.acctID + '\',\'' + row.accountName + '\')">Account Ledger</a></li>';
                        Action += '</ul>';
                        Action += '</div>';
                        Action += '</div >';

                    }
                    else {
                        //action = '<a class="btn table-btns table-update-button" onclick="openModal(\'' + row.acctID + '\',\'' + false + '\',\'' + row.subGroupName + '\')"></a> <a class="btn table-btns table-delete-button" id="itemObject_' + full.row + '" data-itemObject=' + JSON.stringify(row) + ' onclick="DeleteAccount( event  ,\'' + row.companyID + '\',\'' + row.acctID + '\',\'' + row.accountName + '\',\'' + row.updateLog + '\',\'' + full.row + '\')"></a> ';
                        Action += '<div class="dropdown dropleft show">';
                        Action += '<a class="btn action-dropdown-btn p-0" href = "#" role = "button" id = "dropdownMenuLink" data-toggle="dropdown" aria-haspopup="true" aria - expanded="false">';
                        Action += '<img src="../../media/local-images/icons/option-menu-icon.svg" />';
                        Action += '</a>';
                        Action += ' <div class="dropdown-menu action-dropdown dropdown-actionMenu" aria-labelledby="dropdownMenuLink" >';
                        Action += ' <ul>';
                        Action += '<li><a href="javascript:;" onclick="openModal(\'' + row.acctID + '\',\'' + false + '\',\'' + row.groupName + '\')">Edit Account</a></li>';
                        Action += '<li><a  href="javascript:;" id="itemObject_' + full.row + '" data-itemObject=' + JSON.stringify(row) + ' onclick="DeleteAccount( event  ,\'' + row.companyID + '\',\'' + row.acctID + '\',\'' + row.accountName + '\',\'' + row.updateLog + '\',\'' + full.row + '\')">Delete Account</a></li>';
                        Action += ' </ul>';
                        Action += '<ul>';
                        Action += '<li><a href="javascript:;" onclick="openAccountLedger(\'' + row.acctID + '\',\'' + row.accountName + '\')">Account Ledger</a></li>';
                        Action += '</ul>';
                        Action += '</div>';
                        Action += '</div >';

                    }


                    return Action;
                }
            },
        ],
        order: [[2, 'asc'], [1, 'asc']],
        rowGroup: {
            dataSrc: ['groupName', 'subGroupName']
        }

    });

    $("#accounttable tr");
    $("#accounttable tr").removeClass("even");
}

function closeModal() {
    $('#myModal').html('');
    $("#myModal").modal('hide');
}

function closeAccountLedgerModal() {
    $('#dateSelectionModal').html('');
    $("#dateSelectionModal").modal('hide');
}

function submitAccount(isSaveNew) {
    $("#frmAccount").valid();
    if ($("#frmAccount").valid()) {
        var form = $("#frmAccount")[0];
        var newjsonobj = [].reduce.call(document.forms['frmAccount'].elements, (a, b) => (a[b.name] = b.value, a), {});
        delete newjsonobj.jsonOldData;
        var json = JSON.stringify(newjsonobj, 0, 4);
        var input = new FormData(form);
        let acctId = $("#account_AcctID").val();

        if (acctId == null || acctId == '') {
            // showLoader();
            BindSkeleton('line', $("#accounttable").parent());
            $.ajax({
                type: "POST",
                url: `${baseURL}/Account/InsertAccount`,
                //dataType: 'json',
                contentType: 'application/x-www-form-urlencoded; charset=UTF-8',
                processData: false,
                contentType: false,
                cache: false,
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
                            AssociationType_Term: 'AccountTax',
                            OperationType_Term: 'INSERT',
                            EntityName: 'acc_accounttax',
                            APIName: `${baseURL}/account/InsertAccountTax`,
                            MethodName: 'acc_accounttax_Insert',
                            NewJSON: json,
                            Narration: 'Account ' + $("#account_AccountName").val() + ' is Inserted'
                        }
                        actionLog(actionData);
                        if (isSaveNew) {
                            $('#myModal form')[0].reset();
                        }
                        else {
                            closeModal();
                            window.location.reload();
                        }
                        notify("success", "Success", data.message);
                        RemoveSkeleton($("#accounttable").parent());
                        $('#accounttable').DataTable().clear().destroy();
                        FloorList();
                    }
                    else {
                        hideSpinner("#btn_save");
                        RemoveSkeleton($("#accounttable").parent());
                        notify("error", "Error", data.message);
                    }
                },
                error: function (err) {
                    hideSpinner("#btn_save");
                    RemoveSkeleton($("#accounttable").parent());
                    notify("error", "Error", err.message);

                }
            });

        }
        else {
            BindSkeleton('line', $("#accounttable").parent());
            $.ajax({
                type: "POST",
                url: `${baseURL}/Account/UpdateAccount`,
                //dataType: 'json',
                //contentType: 'application/x-www-form-urlencoded; charset=UTF-8',
                processData: false,
                contentType: false,
                cache: false,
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
                            AssociationID: $("#account_AcctID").val(),
                            UserID: getUserID(),
                            PageURL: window.location.href,
                            AssociationType_Term: 'account',
                            OperationType_Term: 'UPDATE',
                            EntityName: 'acc_account',
                            APIName: `${baseURL}/Account/UpdateAccount`,
                            MethodName: 'pro_wing_Update',
                            NewJSON: json,
                            OldJSON: $("#jsonOldData").val(),
                            Narration: 'account ' + $("#account_AccountName").val() + ' is Updated'
                        }
                        actionLog(actionData);
                        $('#btn_save').prop('disabled', false);
                        if (isSaveNew) {
                            $('#myModal form')[0].reset();
                        }
                        else {
                            closeModal();
                            window.location.reload();
                        }
                        notify("success", "Success", data.message);
                    }
                    else {
                        
                        if (data.statusValueCode != 1) {
                            errorMeassgaeAlert(acctId, data.message);
                        }
                        else {
                            hideSpinner("#btn_save");
                            RemoveSkeleton($("#accounttable").parent());
                            notify("error", "Error", data.message);
                        }
                    }
                },
                error: function (err) {
                    hideSpinner("#btn_save");
                    RemoveSkeleton($("#accounttable").parent());
                    notify("error", "Error", err.message);

                }
            });

        }
    }

}

function DeleteAccount(e, companyID, acctID, acctName, updateLog, rowID) {
    let item = $("#itemObject_" + rowID).data("itemobject");
    e.preventDefault();
    Swal.fire({
        title: "<strong> Confirm ?  </strong>",
        icon: "question",
        html:
            "Are you sure want to delete  <b>" + acctName + "</b> ?",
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
            if (acctID != null && acctID != undefined && acctID != "") {
                $.ajax({
                    type: "GET",
                    url: `${baseURL}/Account/DeleteAccount?${$.param({ "AccountId": acctID, "updateLog": updateLog })}`,
                    contentType: "application/json;charset=utf-8",
                    dataType: "json",
                    cache: false,
                    beforeSend: function () {
                        showLoader();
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
                                    AssociationID: acctID,
                                    UserID: getUserID(),
                                    PageURL: window.location.href,
                                    AssociationType_Term: 'Account',
                                    OperationType_Term: 'DELETE',
                                    EntityName: 'acc_account',
                                    APIName: `${baseURL}/Account/DeleteAccount`,
                                    MethodName: 'Account/DeleteAccount',
                                    OldJSON: JSON.stringify(item),
                                    Narration: 'accountname ' + acctName + ' is Deleted'
                                }
                                actionLog(actionLogData);
                                window.location.reload();
                            }

                            else {
                                hideLoader();
                                notify("error", "Error", res.message);
                            }
                        }

                    },
                    error: function (err) {
                        hideLoader();
                        notify("error", "Error", err.responseText);
                    }
                });
            }
        }
    });
}
function getsubaccount(obj) {
    var selAcocuntID = $("#account_ParentAcctGroupID :selected").val();
    var selAcocuntText = $("#account_ParentAcctGroupID :selected").text();
    let data = {
        'companyId': getEncryptedCompanyID(),
        'propertyid': gePropertyID(),
        'ParentAcctGroupID': selAcocuntID

    };
    showLoader();
    if (selAcocuntText.toUpperCase() == "LIABILITY" || selAcocuntText.toUpperCase() == "ASSET") {
        $("#Taxdiv").css("display", "none")
    }
    else {
        $("#Taxdiv").css("display", "")

    }
    $.ajax({
        type: "POST",
        url: '/BackOffice/Account/GetSubAccountData',
        //contentType: "application/json;charset=utf-8",
        data: data,
        //datatype: "json",
        success: function (data) {

            $("#account_AcctGroupID").empty();
            $("#account_AcctGroupID").append($("<option></option>").val(0).html("-- Select Account Group --"));

            $.each(data.subaccountGroupList, function (subaccountGroupList, value) {
                $("#account_AcctGroupID").append($("<option></option>").val(value.value).html(value.text));
            })

            hideLoader();
        },
        error: function () {
            notify("error", "Error", "Content Load Fail");
            hideLoader();
        }
    });
}
function checkData(obj, tdid) {
    $("#" + tdid).hide();
    //$(obj).closest("tr").find('td:eq(1) input').css("display", "none");
    if ($("#" + obj.id).prop('checked')) {
        //$(obj).closest("tr").find('td:eq(1) input').removeAttr("display", "none");
        $("#" + tdid).show();
    } else {
        $(obj).closest("tr").find('td:eq(1) input').css("display", "none");
        $("#" + tdid).hide();
        //totalDueAmount = parseFloat(totalDueAmount) - parseFloat(dueAmount);
    }

};
function checkData1(obj) {

    $("#chk2").hide();
    if ($("#IsCheckedTaxes1").prop('checked')) {
        $("#chk2").show();
    } else {
        $(obj).closest("tr").find('td:eq(1) input').css("display", "none");
        //totalDueAmount = parseFloat(totalDueAmount) - parseFloat(dueAmount);
    }

};
function errorMeassgaeAlert(acctId, message) {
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
            openModal(acctId, false)
        }
        else {
            $('#myModal').html('');
            $("#myModal").modal('hide');
            RemoveSkeleton($("#accounttable").parent());
            $('#accounttable').DataTable().clear().destroy();
            getAccountList();
        }
    });
}
function GenerateAccountLedger() {
    
    let data = {
        'companyId': getEncryptedCompanyID(),
        'propertyid': gePropertyID(),
        'acctID': $('#accId').val(),
        'startDate': new Date(firstDate).toISOString(),
        'endDate': new Date(lastDate).toISOString()
    };
    showLoader();

    var base_url = window.location.origin;
    var url = base_url + `/backoffice/Account/AccountLedgerReport?${$.param({ "companyId": data.companyId, "acctID": data.acctID, "startDate": data.startDate, "enddate": data.endDate })}`;
    showLoader();
    window.location.href = url;

}
function hideshowMOPTerm() {
    if ($('#account_AccountPurpose_Term').val() == 'MOP') {
        $('#account_MOP_Term').val('');
        $('#mopterm').removeClass('hide');
    }
    else {
        $('#account_MOP_Term').val('');
        $('#mopterm').addClass('hide');
    }
}