function fnClearSearch() {
    $("#txtCompanyName").val("");
    $("#ddlBusinessDomain").val("");
    $("#ddlVendorStatus").val("");
    VendorList();
}

function VendorList() {
    let data = {
        CompanyName : $("#txtCompanyName").val(),
        BusinessDomain_Term: $("#ddlBusinessDomain").val(),
        Status_Term: $("#ddlVendorStatus").val(),
    };

    $("#VendorListTable").DataTable({
        "processing": false,
        "serverSide": true,
        "orderMulti": false,
        "destroy": true,
        "bAutoWidth": true,
        "responsive": true,
        "dom": "rtip",
        "order": [[0, "desc"]],
        "ajax": {
            "url": `${getBaseURL()}/Vendor/GetVendorsList`,
            "type": "POST",
            'data': data,
            "datatype": "json",
            "headers": {
                'Authorization': 'Bearer ' + getToken()
            },
            "beforeSend": function () {
                BindSkeleton('line', $("#VendorListTable").parent());
                $("#VendorListTable").parent().addClass("min-height-for-table-with-actionmenu");
            },
            "error": function () {
                $("#VendorListTable").parent().removeClass("min-height-for-table-with-actionmenu");
                RemoveSkeleton($("#VendorListTable").parent());
            },
            "dataFilter": function (data) {
                $("#VendorListTable").parent().removeClass("min-height-for-table-with-actionmenu");
                RemoveSkeleton($("#VendorListTable").parent());
                data = jQuery.parseJSON(data);
                if (data.statusCode === 401) {
                    UnAuthorized();
                }
                var TotalRecords = 0;
                if (data.data.length > 0) {
                    TotalRecords = data.data[0].TotalRecords;
                }
                var json = {
                    recordsTotal: TotalRecords,
                    recordsFiltered: TotalRecords,
                    data: data.data
                };
                return JSON.stringify(json);
            }
        },
        "columns": [
            {"data": "CompanyName", "name": "CompanyName"},
            { "data": "ContactName", "name": "ContactName"},
            { "data": "MobileNo", "name": "MobileNo" },
            { "data": "VendorType_Term", "name": "VendorType_Term" },
            { "data": "BusinessDomain_Term", "name": "BusinessDomain_Term" },
            { "data": "Status_Term", "name": "Status_Term" },
            { "data": "AccountName", "name": "AccountName" },
            {
                "data": "VendorID", "name": "VendorID",
                "render": function (data, type, row, full, meta) {
                    var Action = '<div class="dropdown dropleft show">';
                    Action += '<a class="btn action-dropdown-btn p-0" href="javascript:;" role="button" id="dropdownMenuLink" data-toggle="dropdown" aria-haspopup="true" aria-expanded="false">';
                    Action += '<img src="../../media/local-images/icons/option-menu-icon.svg" />';
                    Action += '</a>';
                    Action += '<div class="dropdown-menu action-dropdown" aria-labelledby="dropdownMenuLink">';
                    Action += '<ul>';
                    Action += '<li><a href="javascript:;" onclick="openVendorModal(\'' + data + '\',\'' + false + '\')">Edit</a></li>';
                    Action += '</ul>';
                    Action += '<ul>';
                    Action += '<li><a href="javascript:;"  id="itemObject_' + full.row + '" data-itemObject=' + JSON.stringify(row) + ' onclick="DeleteVendor( event  ,\'' + data + '\',\'' + row.ContactName + '\',\'' + full.row + '\')">Delete</a></li>';
                    Action += '</ul>';
                    Action += '</div>';
                    Action += '</div>';
                    return Action;
                }
            }
        ],
        'columnDefs': [
            {
                'targets': [7],
                'orderable': false,
                "className": "text-align-right",
            }

        ]

    });
}

VendorList();


function openVendorModal(VendorId, isNew) {
    BindSkeleton('line', $("#VendorListTable").parent());
    let data = {
        'CompanyId': getEncryptedCompanyID(),
        'VendorId': VendorId,
        'isNew': isNew
    };
    $.ajax({
        type: "POST",
        url: '/housekeeping/VendorManagement/VendorDetails',
        data: data,
        success: function (data) {
            $('#VendorAddUpdateModal').html(data);
            $("#VendorAddUpdateModal").modal('show');
            $("#frmVendor").removeData('validator');
            $("#frmVendor").removeData('unobtrusiveValidation');
            $.validator.unobtrusive.parse("#frmVendor");
            if (isNew == true) {
                $("#Edit").addClass('hide');
                $("#Add").removeClass('hide');
            }
            else {
                $("#Add").addClass('hide');
                $("#Edit").removeClass('hide');

            }

            RemoveSkeleton($("#VendorListTable").parent());
        },
        error: function () {
            RemoveSkeleton($("#VendorListTable").parent());
            notify("error", "Error", "Content Load Fail");
        }
    });
}

function closeVendorModal() {
    $('#VendorAddUpdateModal').html('');
    $("#VendorAddUpdateModal").modal('hide');
}

function saveVendorModal(){
    let input = $("#frmVendor").serialize();
    var newjsonobj = [].reduce.call(document.forms['frmVendor'].elements, (a, b) => (a[b.name] = b.value, a), {});
    delete newjsonobj.jsonOldData;
    var json = JSON.stringify(newjsonobj, 0, 4);
    let vendorID = $("#Vendor_VendorID").val();
    if ($("#frmVendor").valid()) {
        if (vendorID == null || vendorID == '') {
            BindSkeleton('line', $("#VendorListTable").parent());
            $.ajax({
                type: "POST",
                url: `${getBaseURL()}/Vendor/InsertVendor`,
                dataType: 'json',
                contentType: 'application/x-www-form-urlencoded; charset=UTF-8',
                data: input,
                headers: {
                    'Authorization': 'Bearer ' + getToken()
                },
                beforeSend: function () {
                    showSwitchDashboardSpinner("#btn_vendor_save");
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
                            AssociationType_Term: 'VENDOR',
                            OperationType_Term: 'INSERT',
                            EntityName: 'acc_Vendors',
                            APIName: `${getBaseURL()}/Vendor/InsertVendor`,
                            MethodName: 'acc_Vendors_Insert',
                            NewJSON: json,//JSON.stringify(input),
                            Narration: 'Vendor ' + data.data + ' is Inserted'
                        }
                        actionLog(actionData);
                        closeVendorModal();

                        notify("success", "Success", data.message);
                        RemoveSkeleton($("#VendorListTable").parent());
                        $('#VendorListTable').DataTable().clear().destroy();
                        VendorList();
                    }
                    else {
                        hideSpinner("#btn_vendor_save");
                        RemoveSkeleton($("#VendorListTable").parent());
                        notify("error", "Error", data.message);
                    }


                },
                error: function (err) {
                    hideSpinner("#btn_vendor_save");
                    RemoveSkeleton($("#VendorListTable").parent());
                    notify("error", "Error", err.message);

                }
            });

        }
        else {
            BindSkeleton('line', $("#VendorListTable").parent());
            $.ajax({
                type: "POST",
                url: `${getBaseURL()}/Vendor/UpdateVendor`,
                dataType: 'json',
                contentType: 'application/x-www-form-urlencoded; charset=UTF-8',
                data: input,
                headers: {
                    'Authorization': 'Bearer ' + getToken()
                },
                beforeSend: function () {
                    showSwitchDashboardSpinner("#btn_vendor_save");
                },
                success: function (data) {
                    if (data.statusCode == 401) {
                        UnAuthorized();
                    }
                    else if (data.success) {
                        let actionData = {
                            CompanyID: getEncryptedCompanyID(),
                            PropertyID: gePropertyID(),
                            AssociationID: $("#Vendor_VendorID").val(),
                            UserID: getUserID(),
                            PageURL: window.location.href,
                            AssociationType_Term: 'VENDOR',
                            OperationType_Term: 'UPDATE',
                            EntityName: 'acc_Vendors',
                            APIName: `${getBaseURL()}/Vendor/UpdateVendor`,
                            MethodName: 'acc_Vendors_Update',
                            NewJSON: json,//JSON.stringify(input),
                            OldJSON: $("#jsonOldData").val(),
                            Narration: 'Vendor ' + $("#Vendor_VendorID").val() + ' is Updated'
                        }
                        actionLog(actionData);
                        closeVendorModal();
                        notify("success", "Success", data.message);
                        RemoveSkeleton($("#VendorListTable").parent());
                        $('#VendorListTable').DataTable().clear().destroy();
                        VendorList();
                    }
                    else {
                        hideSpinner("#btn_vendor_save");
                        RemoveSkeleton($("#VendorListTable").parent());
                        notify("error", "Error", data.message);
                    }

                },
                error: function (err) {
                    hideSpinner("#btn_vendor_save");
                    RemoveSkeleton($("#VendorListTable").parent());
                    notify("error", "Error", err.message);

                }
            });

        }

    }
}

function DeleteVendor(e, VendorID, ContactName, rowID) {
    let item = $("#itemObject_" + rowID).data("itemobject");
    e.preventDefault();
    Swal.fire({
        title: "<strong> Confirm ?  </strong>",
        icon: "question",
        html:
            "Are you sure want to delete <b>" + ContactName + "</b> Vendor ?",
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
            if (VendorID != null && VendorID != undefined && VendorID != "") {
                $.ajax({
                    type: "GET",
                    url: `${getBaseURL()}/Vendor/DeleteVendor?${$.param({ "VendorID": VendorID })}`,
                    contentType: "application/json;charset=utf-8",
                    dataType: "json",
                    cache: false,
                    beforeSend: function () {
                        BindSkeleton('line', $("#VendorListTable").parent());
                    },
                    headers: {
                        'Authorization': 'Bearer ' + getToken()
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
                                    AssociationID: VendorID,
                                    UserID: getUserID(),
                                    PageURL: window.location.href,
                                    AssociationType_Term: 'VENDOR',
                                    OperationType_Term: 'DELETE',
                                    EntityName: 'acc_Vendors',
                                    APIName: `${getBaseURL()}/Vendor/DeleteVendor`,
                                    MethodName: 'acc_Vendors_Delete',
                                    OldJSON: JSON.stringify(item),
                                    Narration: 'Vendor ' + ContactName + ' is Deleted'
                                }
                                actionLog(actionLogData);
                                RemoveSkeleton($("#VendorListTable").parent());
                                $('#VendorListTable').DataTable().clear().destroy();
                                VendorList();
                            }
                            else {
                                RemoveSkeleton($("#VendorListTable").parent());
                                notify("error", "Error", res.message);
                            }
                        }

                    },
                    error: function (err) {
                        RemoveSkeleton($("#VendorListTable").parent());
                        notify("error", "Error", err.responseText);
                    }
                });
            }
        }
    });
}

