let baseURL = getBaseURL();
let tokenvalue = getToken();

$(window).on('load', function () {
    AttributeList();
    featuresList();
    //let input1 = {
    //    CompanyID: getEncryptedCompanyID(),
    //    PageNum: 1,
    //    PageSize: 100
    //}
});

function AttributeList() {
    BindSkeleton('line', $("#Attributetable").parent());
    let input = {
        CompanyID: getEncryptedCompanyID(),
        PropertyID: gePropertyID(),
        PageNum: 1,
        PageSize: 100
    }

    $.ajax({
        type: "POST",
        data: JSON.stringify(input),
        url: `${baseURL}/Attribute/GetAttributeList`,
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
                RemoveSkeleton($("#Attributetable").parent());
                if (data != null && data.data.length > 0) {
                    var dataArray = [];
                    for (key in data.data) {
                        var ActionToAppend = "";

                        ActionToAppend += '<a class="btn table-btns table-update-button" onclick="openModal(\'' + data.data[key].attributeID + '\',\'' + false + '\')"></a> <a class="btn table-btns table-delete-button" id="itemObject_' + key + '" data-itemObject=' + JSON.stringify(data.data[key]) + ' onclick="DeleteAttribute( event  ,\'' + data.data[key].attributeID + '\',\'' + data.data[key].attributeName + '\',\'' + data.data[key].updateLog + '\',\'' + key + '\')"></a> ';


                        dataArray.push({ "attributeName": data.data[key].attributeName, "Action": ActionToAppend });

                    }

                    $('#Attributetable').DataTable({
                        data: dataArray,
                        columns: [

                            { "data": "attributeName" },
                            //{ "data": "termName" },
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
                    $('#Attributetable').hide();

                    $('#norecoadpage').removeClass('hide');
                }
                let actionLogData = {
                    CompanyID: getEncryptedCompanyID(),
                    PropertyID: gePropertyID(),
                    UserID: getUserID(),
                    PageURL: window.location.href,
                    AssociationType_Term: 'attributeName',
                    OperationType_Term: 'SELECT',
                    EntityName: 'pro_attributes',
                    APIName: `${baseURL}/Attribute/GetAttributeList`,
                    MethodName: 'pro_attributes_GetList',
                    Narration: 'GetAttributeList'
                }
                actionLog(actionLogData);
            }


        },
        error: function (response) {
            notify("error", "Error", response.message);
        }
    });
}

function featuresList() {
    BindSkeleton('line', $("#featurestable").parent());
    let input = {
        CompanyID: getEncryptedCompanyID(),
        PropertyID: gePropertyID(),
        PageNum: 1,
        PageSize: 100
    }

    $.ajax({
        type: "POST",
        data: JSON.stringify(input),
        url: `${baseURL}/Feature/GetFeatureList`,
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
                RemoveSkeleton($("#featurestable").parent());
                if (data != null && data.data.length > 0) {
                    var dataArray = [];
                    for (key in data.data) {
                        var ActionToAppend = "";

                        ActionToAppend += '<a class="btn table-btns table-update-button" onclick="openModal1(\'' + data.data[key].featureID + '\',\'' + false + '\')"></a>' +
                            '<a class="btn table-btns table-delete-button" id="itemObject_' + key + '" data-itemObject=' + JSON.stringify(data.data[key]) + ' onclick="DeleteFeature(event  ,\'' + data.data[key].featureID + '\',\'' + data.data[key].featureName + '\',\'' + data.data[key].updateLog + '\',\'' + key + '\')"></a>';

                        dataArray.push({ "featureName": data.data[key].featureName, "Action": ActionToAppend });

                    }

                    $('#featurestable').DataTable({
                        data: dataArray,
                        columns: [

                            { "data": "featureName" },
                            //{ "data": "termName" },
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
                    $('#featurestable').hide();

                    $('#norecoadpage1').removeClass('hide');
                }
                let actionLogData = {
                    CompanyID: getEncryptedCompanyID(),
                    PropertyID: gePropertyID(),
                    UserID: getUserID(),
                    PageURL: window.location.href,
                    AssociationType_Term: 'featureName',
                    OperationType_Term: 'SELECT',
                    EntityName: 'pro_features',
                    APIName: `${baseURL}/Feature/GetFeatureList`,
                    MethodName: 'pro_feature_GetList',
                    Narration: 'GetFeatureList'
                }
                actionLog(actionLogData);
            }

        },
        error: function (response) {
            notify("error", "Error", response.message);
            RemoveSkeleton($("#Attributetable").parent());
        }
    });
}

function openModal(Attributeid, isNew) {
    if (isNew) {
        $("#Add").addClass("display");
        $("#Edit").removeClass("display");
    }
    let data = {
        'companyId': getEncryptedCompanyID(),
        'propertyid': gePropertyID(),
        'Attributeid': Attributeid,
        'isNew': isNew
    };
    //showLoader();
    BindSkeleton('line', $("#Attributetable").parent());
    $.ajax({
        type: "POST",
        url: '/Amenities/AttributeCreate',
        data: data,
        headers: {
            'Authorization': 'Bearer ' + tokenvalue
        },
        success: function (data) {
            $('#myModal').html(data);
            $("#myModal").modal('show');
            $("#frmAttribute").removeData('validator');
            $("#frmAttribute").removeData('unobtrusiveValidation');
            $.validator.unobtrusive.parse("#frmAttribute");
            if (isNew == true) {
                $("#Edit").addClass('hide');
                $("#Add").removeClass('hide');
            }
            else {
                $("#Add").addClass('hide');
                $("#Edit").removeClass('hide');
            }
            //hideLoader();
            RemoveSkeleton($("#Attributetable").parent());
        },
        error: function () {
            notify("error", "Error", "Content Load Fail");
            //hideLoader();
            RemoveSkeleton($("#Attributetable").parent());
        }
    });
}
function closeModal() {
    $('#myModal').html('');
    $("#myModal").modal('hide');
}

function submitAttribut(isSaveNew) {
    
    let data = $("#frmAttribute").serialize();
    var newjsonobj = [].reduce.call(document.forms['frmAttribute'].elements, (a, b) => (a[b.name] = b.value, a), {});
    delete newjsonobj.jsonOldData;
    var json = JSON.stringify(newjsonobj, 0, 4);
    let Attributeid = $("#AttributeID").val();
    if ($("#frmAttribute").valid()) {
        if (isSaveNew) {
            showSpinner("#saveNewAttribut");
            $('#saveAttribut').prop('disabled', true);
        }
        else {
            showSpinner("#saveAttribut");
            $('#saveNewAttribut').prop('disabled', true);
        }
        if (Attributeid == null || Attributeid == '') {
            //showLoader();
            BindSkeleton('line', $("#Attributetable").parent());
            $.ajax({
                type: "POST",
                url: `${baseURL}/Attribute/InsertAttribute`,
                dataType: 'json',
                contentType: 'application/x-www-form-urlencoded; charset=UTF-8',
                data: data,
                headers: {
                    'Authorization': 'Bearer ' + tokenvalue
                },
                success: function (res) {
                    if (data.statusCode == 401) {
                        UnAuthorized();
                    }
                    else if (res.success) {
                        let actionData = {
                            CompanyID: getEncryptedCompanyID(),
                            PropertyID: gePropertyID(),
                            AssociationID: res.data,
                            UserID: getUserID(),
                            PageURL: window.location.href,
                            AssociationType_Term: 'attributeName',
                            OperationType_Term: 'INSERT',
                            EntityName: 'pro_features',
                            APIName: `${baseURL}/Attribute/InsertAttribute`,
                            MethodName: 'pro_attributes_Insert',
                            NewJSON: json,
                            Narration: 'Attribute ' + $("#AttributeName").val() + ' is Inserted'
                        }
                        actionLog(actionData);
                        if (isSaveNew) {
                            $('#myModal form')[0].reset();
                            hideSpinner("#saveNewAttribut");
                            $('#saveAttribut').prop('disabled', false);
                        }
                        else {
                            closeModal();
                            hideSpinner("#saveAttribut");
                            $('#saveNewAttribut').prop('disabled', false);
                            //window.location.reload();
                        }
                        //hideLoader();
                        notify("success", "Success", res.message);
                        RemoveSkeleton($("#Attributetable").parent());
                        $('#Attributetable').DataTable().clear().destroy();
                        AttributeList();
                    }
                    else {
                        if (isSaveNew) {
                            hideSpinner("#saveNewAttribut");
                            $('#saveAttribut').prop('disabled', false);
                        }
                        else {
                            hideSpinner("#saveAttribut");
                            $('#saveNewAttribut').prop('disabled', false);
                        }
                        //hideLoader();
                        RemoveSkeleton($("#Attributetable").parent());
                        notify("error", "Error", res.message);
                    }
                    //window.location.reload();
                },
                error: function (err) {
                    //hideLoader();
                    if (isSaveNew) {
                        hideSpinner("#saveNewAttribut");
                        $('#saveAttribut').prop('disabled', false);
                    }
                    else {
                        hideSpinner("#saveAttribut");
                        $('#saveNewAttribut').prop('disabled', false);
                    }
                    RemoveSkeleton($("#Attributetable").parent());
                    notify("error", "Error", err.message);

                }
            });

        }
        else {
            //showLoader();
            BindSkeleton('line', $("#Attributetable").parent());
            $.ajax({
                type: "POST",
                url: `${baseURL}/Attribute/UpdateAttribute`,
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
                            //AssociationID: res.data,
                            AssociationID: $("#AttributeID").val(),
                            UserID: getUserID(),
                            PageURL: window.location.href,
                            AssociationType_Term: 'attributeName',
                            OperationType_Term: 'UPDATE',
                            EntityName: 'pro_attributes',
                            APIName: `${baseURL}/Attribute/UpdateAttribute`,
                            MethodName: 'pro_attributes_Update',
                            NewJSON: json,
                            OldJSON: $("#jsonOldData").val(),
                            Narration: 'AttributeName ' + $("#AttributeName").val() + ' is Updated'
                        }
                        actionLog(actionData);
                        if (isSaveNew) {
                            //$('#myModal form')[0].reset();
                            $("#AttributeName").val("");
                            $("#TermName").val("");
                            $("#AttributeDetail").val("");
                            hideSpinner("#saveNewAttribut");
                            $('#saveAttribut').prop('disabled', false);
                        }
                        else {
                            closeModal();
                            //window.location.reload();
                        }
                        //hideLoader();
                        notify("success", "Success", res.message);
                        RemoveSkeleton($("#Attributetable").parent());
                        $('#Attributetable').DataTable().clear().destroy();
                        AttributeList();
                    }
                    else {
                        if (res.statusValueCode != 1) {
                            errorMeassgaeAttributAlert(Attributeid, res.message);
                        }
                        else {
                            RemoveSkeleton($("#Attributetable").parent());
                            notify("error", "Error", res.message);
                        }
                        if (isSaveNew) {
                            hideSpinner("#saveNewAttribut");
                            $('#saveAttribut').prop('disabled', false);
                        }
                        else {
                            hideSpinner("#saveAttribut");
                            $('#saveNewAttribut').prop('disabled', false);
                        }
                        //hideLoader();
                    }
                    //alert('Record Updated Successfully');
                    //window.location.reload();
                },
                error: function (err) {
                    //hideLoader();
                    if (isSaveNew) {
                        hideSpinner("#saveNewAttribut");
                        $('#saveAttribut').prop('disabled', false);
                    }
                    else {
                        hideSpinner("#saveAttribut");
                        $('#saveNewAttribut').prop('disabled', false);
                    }
                    RemoveSkeleton($("#Attributetable").parent());
                    notify("error", "Error", err.message);

                }
            });

        }
    }

}

function errorMeassgaeAttributAlert(Attributeid, message) {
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
            openModal(Attributeid, false)
        }
        else {
            $('#myModal').html('');
            $("#myModal").modal('hide');
            RemoveSkeleton($("#Attributetable").parent());
            $('#Attributetable').DataTable().clear().destroy();
            AttributeList();
        }
    });
}

function DeleteAttribute(e, attributeID, attributeName, updateLog, rowID) {
    let item = $("#itemObject_" + rowID).data("itemobject");
    e.preventDefault();
    Swal.fire({
        title: "<strong> Confirm ?  </strong>",
        icon: "question",
        html:
            "Are you sure want to delete  <b>" + attributeName + "</b> ?",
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
            if (attributeID != null && attributeID != undefined && attributeID != "") {
                $.ajax({
                    type: "GET",
                    url: `${baseURL}/Attribute/DeleteAttribute?${$.param({ "attributeID": attributeID, "updateLog": updateLog })}`,
                    contentType: "application/json;charset=utf-8",
                    dataType: "json",
                    cache: false,
                    beforeSend: function () {
                        //showLoader();
                        BindSkeleton('line', $("#Attributetable").parent());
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
                                    AssociationID: attributeID,
                                    UserID: getUserID(),
                                    PageURL: window.location.href,
                                    AssociationType_Term: 'Attribute',
                                    OperationType_Term: 'DELETE',
                                    EntityName: 'pro_attributes',
                                    APIName: `${baseURL}/Attribute/DeleteAttribute`,
                                    MethodName: 'pro_attributes_Delete',
                                    OldJSON: JSON.stringify(item),
                                    Narration: 'attributeName ' + attributeName + ' is Deleted'
                                }
                                actionLog(actionLogData);
                                RemoveSkeleton($("#Attributetable").parent());
                                $('#Attributetable').DataTable().clear().destroy();
                                AttributeList();
                                //window.location.reload();
                            }
                            else {
                                //hideLoader();
                                RemoveSkeleton($("#Attributetable").parent());
                                notify("error", "Error", res.message);
                            }
                        }

                    },
                    error: function (err) {
                        //hideLoader();
                        RemoveSkeleton($("#Attributetable").parent());
                        notify("error", "Error", err.responseText);
                    }
                });
            }
        }
    });
}

function openModal1(featureID, isNew) {
    if (isNew) {
        $("#Add").addClass("display");
        $("#Edit").removeClass("display");
    }
    let data = {
        'companyId': getEncryptedCompanyID(),
        'propertyid': gePropertyID(),
        'Featureid': featureID,
        'isNew': isNew
    };
    //showLoader();
    BindSkeleton('line', $("#featurestable").parent());
    $.ajax({
        type: "POST",
        url: '/Amenities/FeaturesCreate',
        data: data,
        headers: {
            'Authorization': 'Bearer ' + tokenvalue
        },
        success: function (data) {
            $('#myModalFeature').html(data);
            $("#myModalFeature").modal('show');
            $("#frmFeature").removeData('validator');
            $("#frmFeature").removeData('unobtrusiveValidation');
            $.validator.unobtrusive.parse("#frmFeature");
            if (isNew == true) {
                $("#Edit").addClass('hide');
                $("#Add").removeClass('hide');
            }
            else {
                $("#Add").addClass('hide');
                $("#Edit").removeClass('hide');
            }
            //hideLoader();
            RemoveSkeleton($("#featurestable").parent());
        },
        error: function () {
            notify("error", "Error", "Contail Load Fail");
            //hideLoader();
            RemoveSkeleton($("#featurestable").parent());
        }
    });
}
function closeModal1() {
    $('#myModalFeature').html('');
    $("#myModalFeature").modal('hide');
}

function submitFeature(isSaveNew) {
    
    let data = $("#frmFeature").serialize();
    var newjsonobj = [].reduce.call(document.forms['frmFeature'].elements, (a, b) => (a[b.name] = b.value, a), {});
    delete newjsonobj.jsonOldData;
    var json = JSON.stringify(newjsonobj, 0, 4);
    let Featureid = $("#FeatureID").val();
    if ($("#frmFeature").valid()) {
        if (isSaveNew) {
            showSpinner("#saveNewFeature");
            $('#saveFeature').prop('disabled', true);
        }
        else {
            showSpinner("#saveFeature");
            $('#saveNewFeature').prop('disabled', true);
        }
        if (Featureid == null || Featureid == '') {
            //showLoader();
            BindSkeleton('line', $("#featurestable").parent());
            $.ajax({
                type: "POST",
                url: `${baseURL}/Feature/InsertFeature`,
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
                            AssociationType_Term: 'featureName',
                            OperationType_Term: 'INSERT',
                            EntityName: 'pro_features',
                            APIName: `${baseURL}/Feature/InsertFeature`,
                            MethodName: 'pro_features_Insert',
                            NewJSON: json,
                            Narration: 'Feature ' + $("#FeatureName").val() + ' is Inserted'
                        }
                        actionLog(actionData);
                        if (isSaveNew) {
                            $('#myModalFeature form')[0].reset();
                            hideSpinner("#saveNewFeature");
                            $('#saveFeature').prop('disabled', false);
                        }
                        else {
                            closeModal1();
                            //window.location.reload();
                        }
                        //hideLoader();
                        notify("success", "Success", res.message);
                        RemoveSkeleton($("#featurestable").parent());
                        $('#featurestable').DataTable().clear().destroy();
                        featuresList();
                    }
                    else {
                        if (isSaveNew) {
                            hideSpinner("#saveNewFeature");
                            $('#saveFeature').prop('disabled', true);
                        }
                        else {
                            hideSpinner("#saveFeature");
                            $('#saveNewFeature').prop('disabled', true);
                        }
                        //hideLoader();
                        RemoveSkeleton($("#featurestable").parent());
                        notify("error", "Error", res.message);
                    }

                    //alert('Record Inserted Successfully');
                    //window.location.reload();
                },
                error: function (err) {
                    //hideLoader();
                    if (isSaveNew) {
                        hideSpinner("#saveNewFeature");
                        $('#saveFeature').prop('disabled', true);
                    }
                    else {
                        hideSpinner("#saveFeature");
                        $('#saveNewFeature').prop('disabled', true);
                    }
                    RemoveSkeleton($("#featurestable").parent());
                    notify("error", "Error", err.message);

                }
            });

        }
        else {
            //showLoader();
            BindSkeleton('line', $("#featurestable").parent());
            $.ajax({
                type: "POST",
                url: `${baseURL}/Feature/UpdateFeature`,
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
                            AssociationID: $("#FeatureID").val(),
                            UserID: getUserID(),
                            PageURL: window.location.href,
                            AssociationType_Term: 'featureName',
                            OperationType_Term: 'UPDATE',
                            EntityName: 'pro_features',
                            APIName: `${baseURL}/Feature/UpdateFeature`,
                            MethodName: 'pro_features_Update',
                            NewJSON: json,
                            OldJSON: $("#jsonOldData").val(),
                            Narration: 'Feature ' + $("#FeatureName").val() + ' is Updated'
                        }
                        actionLog(actionData);
                        if (isSaveNew) {
                            //$('#myModalFeature form')[0].reset();
                            $("#FeatureName").val("");
                            $("#TermName").val("");
                            $("#FeatureDetail").val("");
                            hideSpinner("#saveNewFeature");
                            $('#saveFeature').prop('disabled', false);
                        }
                        else {
                            closeModal1();
                            //window.location.reload();
                        }
                        //hideLoader();
                        notify("success", "Success", res.message);
                        RemoveSkeleton($("#featurestable").parent());
                        $('#featurestable').DataTable().clear().destroy();
                        featuresList();
                    }
                    else {
                        if (res.statusValueCode != 1) {
                            errorMeassgaeFeatureAlert(Featureid, res.message);
                        }
                        else {
                            RemoveSkeleton($("#featurestable").parent());
                            notify("error", "Error", res.message);
                        }
                        if (isSaveNew) {
                            hideSpinner("#saveNewFeature");
                            $('#saveFeature').prop('disabled', true);
                        }
                        else {
                            hideSpinner("#saveFeature");
                            $('#saveNewFeature').prop('disabled', true);
                        }
                        //hideLoader();
                    }
                    // window.location.reload();
                },
                error: function (err) {
                    //hideLoader();
                    if (isSaveNew) {
                        hideSpinner("#saveNewFeature");
                        $('#saveFeature').prop('disabled', true);
                    }
                    else {
                        hideSpinner("#saveFeature");
                        $('#saveNewFeature').prop('disabled', true);
                    }
                    RemoveSkeleton($("#featurestable").parent());
                    notify("error", "Error", err.message);

                }
            });

        }
    }

}

function errorMeassgaeFeatureAlert(Featureid, message) {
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
            openModal1(Featureid, false)
        }
        else {
            $('#myModalFeature').html('');
            $("#myModalFeature").modal('hide');
            RemoveSkeleton($("#featurestable").parent());
            $('#featurestable').DataTable().clear().destroy();
            featuresList();
        }
    });
}

function DeleteFeature(e, featureID, featureName, updateLog, rowID) {
    let item = $("#itemObject_" + rowID).data("itemobject");
    e.preventDefault();
    Swal.fire({
        title: "<strong> Confirm ?  </strong>",
        icon: "question",
        html:
            "Are you sure want to delete  <b>" + featureName + "</b> ?",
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
            if (featureID != null && featureID != undefined && featureID != "") {
                $.ajax({
                    type: "GET",
                    url: `${baseURL}/Feature/DeleteFeature?${$.param({ "featureID": featureID, "updateLog": updateLog })}`,
                    contentType: "application/json;charset=utf-8",
                    dataType: "json",
                    cache: false,
                    beforeSend: function () {
                        //showLoader();
                        BindSkeleton('line', $("#featurestable").parent());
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
                                    AssociationID: featureID,
                                    UserID: getUserID(),
                                    PageURL: window.location.href,
                                    AssociationType_Term: 'featureName',
                                    OperationType_Term: 'DELETE',
                                    EntityName: 'pro_features',
                                    APIName: '`${baseURL}/Feature/DeleteFeature',
                                    MethodName: 'features',
                                    OldJSON: JSON.stringify(item),
                                    Narration: 'featureName ' + featureName + ' is Deleted'
                                }
                                actionLog(actionLogData);
                                RemoveSkeleton($("#featurestable").parent());
                                $('#featurestable').DataTable().clear().destroy();
                                featuresList();
                                //window.location.reload();
                            }
                            else {
                                //hideLoader();
                                RemoveSkeleton($("#featurestable").parent());
                                notify("error", "Error", res.message);
                            }
                        }

                    },
                    error: function (err) {
                        //hideLoader();
                        RemoveSkeleton($("#featurestable").parent());
                        notify("error", "Error", err.responseText);
                    }
                });
            }
        }
    });
}
