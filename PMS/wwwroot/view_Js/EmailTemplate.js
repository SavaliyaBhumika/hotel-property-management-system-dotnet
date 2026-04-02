let baseURL = getBaseURL();
let tokenvalue = getToken();
$(window).on('load', function () {
    EmailTemplateList();
});

function EmailTemplateList() {
    BindSkeleton('line', $("#EmailTemplateDatatable").parent());
    let data = {
        CompanyID: getEncryptedCompanyID(),
        PageNum: 1,
        PageSize: 10
    }
    $.ajax({
        type: "POST",
        data: JSON.stringify(data),
        url: `${baseURL}/EmailTemplate/GetEmailTemplateList`,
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
                RemoveSkeleton($("#EmailTemplateDatatable").parent());
                if (data != null && data.data.length > 0) {
                    var dataArray = [];
                    for (key in data.data) {

                        var ActionToAppend = "";

                        ActionToAppend += '<a class="btn table-btns table-update-button" onclick="openModal(\'' + data.data[key].eMailTemplateID + '\',\'' + false + '\')"></a> <a class="btn table-btns table-delete-button" id="itemObject_' + key + '" data-itemObject=' + JSON.stringify(data.data[key]).replace(/<(?:.|\n)*?>/gm, '') + '  onclick="DeleteEmailTemplate( event  ,\'' + data.data[key].eMailTemplateID + '\',\'' + data.data[key].eMailTitle + '\',\'' + data.data[key].updateLog + '\',\'' + key + '\')"></a >'; /*<a class="btn table-btns table-view-button"></a > ';*/
                        dataArray.push({ "operationType_Term": data.data[key].operationType_Term, "eMailTitle": data.data[key].eMailTitle, "Action": ActionToAppend });

                    }

                    $('#EmailTemplateDatatable').DataTable({
                        data: dataArray,
                        columns: [
                            { "data": "operationType_Term" },
                            { "data": "eMailTitle" },
                            {
                                "data": "Action",
                                className: "text-align-right",
                                //defaultContent: '<a class="btn btn-primary pull-right" onclick = openModal("' + data.companyID + '","' + data.eMailTemplateID +'")>Update</a> <a class="btn btn-danger pull-right">Delete</a> ',
                                orderable: false
                            }
                        ],
                    });
                }
                else {
                    $('#EmailTemplateDatatable').hide();

                    $('#norecoadpage').removeClass('hide');
                }
                let actionLogData = {
                    CompanyID: getEncryptedCompanyID(),
                    PropertyID: gePropertyID(),
                    UserID: getUserID(),
                    PageURL: window.location.href,
                    AssociationType_Term: 'EmailTemplate',
                    OperationType_Term: 'SELECT',
                    EntityName: 'con_emailtemplate',
                    APIName: `${baseURL}/EmailTemplate/GetEmailTemplateList`,
                    MethodName: 'con_EmailTemplate_GetList',
                    Narration: 'Get List of EmailTemplate'
                }
                actionLog(actionLogData);
            }

        },
        error: function (response) {
            //toastr.error('Error', response);
            notify("error", "Error", response.message);
            RemoveSkeleton($("#EmailTemplateDatatable").parent());
        }
    });
}

function DeleteEmailTemplate(e, eMailTemplateID, eMailTitle, updateLog, rowID) {

    let item = $("#itemObject_" + rowID).data("itemobject");
    e.preventDefault();
    Swal.fire({
        title: "<strong> Confirm ?  </strong>",
        icon: "question",
        html:
            "Are you sure want to delete  <b>" + eMailTitle + "</b> ?",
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
            if (eMailTemplateID != null && eMailTemplateID != undefined && eMailTemplateID != "") {
                $.ajax({
                    type: "GET",
                    url: `${baseURL}/EmailTemplate/DeleteEmailTemplate?${$.param({ "templateId": eMailTemplateID, "updateLog": updateLog })}`,
                    contentType: "application/json;charset=utf-8",
                    dataType: "json",
                    cache: false,
                    beforeSend: function () {
                        //showLoader();
                        BindSkeleton('line', $("#EmailTemplateDatatable").parent());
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
                                    AssociationID: EmailTemplateID,
                                    UserID: getUserID(),
                                    PageURL: window.location.href,
                                    AssociationType_Term: 'EmailTemplate',
                                    OperationType_Term: 'DELETE',
                                    EntityName: 'con_emailtemplate',
                                    APIName: `${baseURL}/EmailTemplate/DeleteEmailTemplate`,
                                    MethodName: 'con_EmailTemplate_Delete',
                                    OldJSON: JSON.stringify(item),
                                    Narration: 'eMailTitle ' + eMailTitle + ' is Deleted'
                                }
                                actionLog(actionLogData);
                                //window.location.reload();
                                RemoveSkeleton($("#EmailTemplateDatatable").parent());
                                $('#EmailTemplateDatatable').DataTable().clear().destroy();
                                EmailTemplateList();
                            }
                            else {
                                //hideLoader();
                                RemoveSkeleton($("#EmailTemplateDatatable").parent());
                                notify("error", "Error", res.message);
                            }
                        }

                    },
                    error: function (err) {
                        //hideLoader();
                        RemoveSkeleton($("#EmailTemplateDatatable").parent());
                        notify("error", "Error", err.responseText);
                    }
                });
            }

        }
    });
}


function openModal(eMailTemplateID, isNew) {
    let data = {
        'companyId': getEncryptedCompanyID(),
        'emailTemplateId': eMailTemplateID,
        'isNew': isNew
    };
    //showLoader();
    BindSkeleton('line', $("#EmailTemplateDatatable").parent());
    $.ajax({
        type: "POST",
        url: '/EmailTemplate/EmailTemplateCreate',
        //contentType: "application/json;charset=utf-8",
        data: data,
        //datatype: "json",
        headers: {
            'Authorization': 'Bearer ' + tokenvalue
        },
        success: function (data) {
            $('#myModal').html(data);
            $("#myModal").modal('show');
            $("#frmEmail").removeData('validator');
            $("#frmEmail").removeData('unobtrusiveValidation');
            $.validator.unobtrusive.parse("#frmEmail");
            if (isNew == true) {
                $("#Edit").addClass('hide');
                $("#Add").removeClass('hide');
            }
            else {
                $("#Add").addClass('hide');
                $("#Edit").removeClass('hide');
            }
            //hideLoader();
            RemoveSkeleton($("#EmailTemplateDatatable").parent());
        },
        error: function () {
            notify("error", "Error", "Contail Load Fail");
            RemoveSkeleton($("#EmailTemplateDatatable").parent());
            //hideLoader();
        }
    });
}
function closeModal() {
    $('#myModal').html('');
    $("#myModal").modal('hide');
}

function submitEmailTemplate(isSaveNew) {

    var ckValue = CKEDITOR.instances.FullDescription.getData();
    $("#EMailBody").val(ckValue);
    let data = $("#frmEmail").serialize();

    var newjsonobj = [].reduce.call(document.forms['frmEmail'].elements, (a, b) => (a[b.name] = b.value, a), {});
    delete newjsonobj.jsonOldData;
    var json = JSON.stringify(newjsonobj, 0, 4);
    let emailtemplateiD = $("#EMailTemplateID").val();

    if ($("#frmEmail").valid()) {
        if (isSaveNew == true) {
            showSpinner("#btn_new_save");
            $('#btn_save').prop('disabled', true);
        }
        else {
            showSpinner("#btn_save");
            $('#btn_new_save').prop('disabled', true);
        }
        if (emailtemplateiD == null || emailtemplateiD == '') {
            BindSkeleton('line', $("#EmailTemplateDatatable").parent());
            $.ajax({
                type: "POST",
                url: `${baseURL}/EmailTemplate/InsertEmailTemplate`,
                dataType: 'json',
                contentType: 'application/x-www-form-urlencoded; charset=UTF-8',
                data: data,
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
                            AssociationType_Term: 'EmailTemplate',
                            OperationType_Term: 'INSERT',
                            EntityName: 'con_emailtemplate',
                            APIName: `${baseURL}/EmailTemplate/InsertEmailTemplate`,
                            MethodName: 'con_EMailTemplate_Insert',
                            NewJSON: json,
                            Narration: 'EMailTemplate ' + $("#EMailTemplateID").val() + ' is Inserted'
                        }
                        actionLog(actionData);
                        if (isSaveNew) {
                            $('#myModal form')[0].reset();
                            hideSpinner("#btn_new_save");
                            $('#btn_save').prop('disabled', false);
                        }
                        else {
                            closeModal();
                            //window.location.reload();
                        }
                        //hideLoader();
                        notify("success", "Success", res.message);
                        RemoveSkeleton($("#EmailTemplateDatatable").parent());
                        $('#EmailTemplateDatatable').DataTable().clear().destroy();
                        EmailTemplateList();
                    }
                    else {
                        //hideLoader();
                        RemoveSkeleton($("#EmailTemplateDatatable").parent());
                        notify("error", "Error", res.message);
                        if (isSaveNew == false) {
                            hideSpinner("#btn_save");
                            $('#btn_new_save').prop('disabled', false);
                        }
                        else {
                            hideSpinner("#btn_new_save");
                            $('#btn_save').prop('disabled', false);
                        }
                    }
                    //closeModal();
                    //window.location.reload();
                },
                error: function (response) {
                    notify("error", "Error", response.message);
                    RemoveSkeleton($("#EmailTemplateDatatable").parent());
                    if (isSaveNew == false) {
                        hideSpinner("#btn_save");
                        $('#btn_new_save').prop('disabled', false);
                    }
                    else {
                        hideSpinner("#btn_new_save");
                        $('#btn_save').prop('disabled', false);
                    }
                    //hideLoader();
                }
            });
        }
        else {
            BindSkeleton('line', $("#EmailTemplateDatatable").parent());
            $.ajax({
                type: "PUT",
                url: `${baseURL}/EmailTemplate/UpdateEmailTemplate`,
                dataType: 'json',
                contentType: 'application/x-www-form-urlencoded; charset=UTF-8',
                data: data,
                headers: {
                    'Authorization': 'Bearer ' + tokenvalue,
                },
                success: function (res) {
                    if (res.statusCode == 401) {
                        UnAuthorized();
                    }
                    else if (res.success) {
                        let actionData = {
                            CompanyID: getEncryptedCompanyID(),
                            PropertyID: gePropertyID(),
                            AssociationID: $("#EMailTemplateID").val(),
                            UserID: getUserID(),
                            PageURL: window.location.href,
                            AssociationType_Term: 'EmailTemplate',
                            OperationType_Term: 'UPDATE',
                            EntityName: 'con_emailtemplate',
                            APIName: `${baseURL}/EmailTemplate/UpdateEmailTemplate`,
                            MethodName: 'con_EmailTemplate_Update',
                            NewJSON: json,
                            OldJSON: $("#jsonOldData").val(),
                            Narration: 'EMailTemplate ' + $("#EMailTemplateID").val() + ' is Updated'
                        }
                        actionLog(actionData);
                        if (isSaveNew) {
                            hideSpinner("#btn_new_save");
                            $('#btn_save').prop('disabled', false);
                            $('#myModal form')[0].reset();
                        }
                        else {
                            closeModal();
                            //window.location.reload();
                        }
                        //hideLoader();
                        notify("success", "Success", res.message);
                        RemoveSkeleton($("#EmailTemplateDatatable").parent());
                        $('#EmailTemplateDatatable').DataTable().clear().destroy();
                        EmailTemplateList();
                    }
                    else {
                        //hideLoader();
                        if (res.statusValueCode != 1) {
                            errorMeassgaeAlert(emailtemplateiD, res.message);
                        }
                        else {
                            RemoveSkeleton($("#EmailTemplateDatatable").parent());
                            notify("error", "Error", res.message);
                            if (isSaveNew == false) {
                                hideSpinner("#btn_save");
                                $('#btn_new_save').prop('disabled', false);
                            }
                            else {
                                hideSpinner("#btn_new_save");
                                $('#btn_save').prop('disabled', false);
                            }
                        }
                        //RemoveSkeleton($("#EmailTemplateDatatable").parent());
                        //notify("error", "Error", res.message);
                    }
                    //closeModal();
                    //window.location.reload();
                },
                error: function (response) {
                    notify("error", "Error", response.message);
                    RemoveSkeleton($("#EmailTemplateDatatable").parent());
                    if (isSaveNew == false) {
                        hideSpinner("#btn_save");
                        $('#btn_new_save').prop('disabled', false);
                    }
                    else {
                        hideSpinner("#btn_new_save");
                        $('#btn_save').prop('disabled', false);
                    }
                    //hideLoader();
                }
            });
        }
    }

}

function errorMeassgaeAlert(emailtemplateiD, message) {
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
            openModal(emailtemplateiD, false)
        }
        else {
            $('#myModal').html('');
            $("#myModal").modal('hide');
            RemoveSkeleton($("#EmailTemplateDatatable").parent());
            $('#EmailTemplateDatatable').DataTable().clear().destroy();
            EmailTemplateList();
        }
    });
}