let baseURL = getBaseURL();
let tokenvalue = getToken();

$(document).ready(function () {
    $("#itemThumbnailImageBrowser").change(function (event) { 
        var reader = new FileReader();
        reader.onload = function () {
            $("#itemThumbnailImage").attr("src", reader.result);
        };
        reader.readAsDataURL(event.target.files[0]);
    });
});

function loadFile(event) { 
    if (event.target.files.length > 0) {
        var image = document.getElementById('itemThumbnailImage');
        image.src = URL.createObjectURL(event.target.files[0]);
    }
    else {
        $("#itemThumbnailImage").attr("src", defaultPropertyImageURL);
    }
};

function EditItem(companyID, propertyID, itemID) {
    let url = `/Item/EditItem?${$.param({ "companyID": companyID, "propertyID": propertyID, "itemID": itemID, "data": tokenvalue })}`;
    window.location.href = url;
    showLoader();
}
function chnageCategory(selectedCategoryID) {
    if (selectedCategoryID.value != "") {
        let categoryID = selectedCategoryID.value;
        $("#CategoryName").val($("#CategoryID option:selected").text());
        getCategoryLocation(categoryID);
    }
    else {
        $("#CategoryID").val("");
        $("#TransactionPointID").val("");
        $("#Location_Term").val("");
    }
}



function chnageLocationType(selectedLocationObject) {
    if (selectedLocationObject.value != "") {
        let selectedCategoryLocation = JSON.parse(selectedLocationObject.value);

        $("#Category_CompanyID").val(selectedCategoryLocation.companyID);
        $("#Category_PropertyID").val(selectedCategoryLocation.propertyID);
        $("#CategoryID").val(selectedCategoryLocation.categoryID);
        $("#Location_Term").val(selectedCategoryLocation.location_Term);
        $("#TransactionPointID").val(selectedCategoryLocation.transactionPointID);


    }
    else {
    }
}

function getCategoryLocation(selectedCategoryID) {
    let companyID = getEncryptedCompanyID();
    let propertyID = gePropertyID();
    let categoryID = selectedCategoryID;
    showLoader();
    $.get(`/Item/GetCategoryLocation?companyID=${companyID}&propertyID=${propertyID}&categoryID=${categoryID}`, function (res) {
        if (res.success) {
            let defaultOption = "<option value=''>Select Category Location</option>";
            let locationDDL = $('#Category_Location_Term');
            locationDDL.empty();
            if (res.data != null && res.data.length > 0) {
                res.data.forEach(function (ele, ind) {
                    defaultOption = defaultOption + "<option value='" + JSON.stringify(ele) + "'>" + ele.location_Term + "</option>"
                });
            }
            locationDDL.append(defaultOption);

        }
        else {
            notify("error", "Error", res.message);
        }
        hideLoader();
    });
}


function addItemCategory() {
    let input = new Object();
    if ($("#frm_CategoryForm").valid()) {

        input.itemCategory = new Object();
        input.itemCategory.categoryID = $("#CategoryID").val();
        input.itemCategory.propertyID = $("#Category_PropertyID").val();
        input.itemCategory.companyID = getEncryptedCompanyID();
        input.itemCategory.categoryName = $("#CategoryID option:selected").text();
        $("#CategoryName").val(input.itemCategory.categoryName);

        input.itemCategory.Category_Location_Term = $("#Location_Term").val();

        input.itemCategory.location_Term = $("#Location_Term").val();
        input.itemCategory.transactionPointID = $("#TransactionPointID").val();
        let inputdata = $("#frm_CategoryForm").serializeArray();

        console.log(input.itemCategory);

        $("#itemcategoryList").empty();
        $.post(`/Item/AddCategoryItems`, inputdata, function (res) {


            $("#itemcategoryList").html(res);
            $("#CategoryID").val("");
            $("#CategoryNameID").val("");
            $("#CategoryName").val("");
            $("#Location_Term").val("");
            $("#TransactionPointID").val("");
            $("#Category_Location_Term").val("");
            $("#Item_Category_Location_Term").val("");
        });
    }

}

function DeleteItemCategory(iterationID) {
    $("#IterationIdForDelete").val(iterationID);
    let inputdata = $("#frm_CategoryForm").serializeArray();
    $.post(`/Item/AddCategoryItems`, inputdata, function (res) {
        if (res.statusCode == 401) {
            UnAuthorized();
        }
        else {
            $("#itemcategoryList").html(res);
            resetControl();
        }

    })
}



function DeleteItemByID(e, itemId, ItemName, updateLog, rowID) {
    let item = $("#itemObject_" + rowID).data("itemobject");
    e.preventDefault();
    let url = `${baseURL}/item/DeleteItem?${$.param({ "ItemId": itemId, "updateLog": updateLog })}`;
    Swal.fire({
        title: "<strong> Confirm ?  </strong>",
        icon: "question",
        html:
            "Are you sure want to delete  <b>" + ItemName + "</b> ?",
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
            if (itemId != null && itemId != undefined && itemId != "") {
                $.ajax({
                    //type: "GET",
                    url: url,
                    //contentType: "application/json;charset=utf-8",
                    type: "GET",
                    dataType: 'json',
                    cache: false,
                    beforeSend: function () {
                        showLoader();
                    },
                    headers: {
                        'Authorization': 'Bearer ' + tokenvalue
                    },
                    success: function (res) {
                        if (res.success) {
                            notify("success", "Success", res.message);
                            let actionLogData = {
                                CompanyID: getEncryptedCompanyID(),
                                PropertyID: gePropertyID(),
                                AssociationID: itemId,
                                UserID: getUserID(),
                                PageURL: window.location.href,
                                AssociationType_Term: 'item',
                                OperationType_Term: 'DELETE',
                                EntityName: 'mst_item',
                                APIName: `${baseURL}/item/DeleteItem`,
                                MethodName: 'mst_item_Delete',
                                OldJSON: JSON.stringify(item),
                                Narration: 'item ' + ItemName + ' is Deleted'
                            }
                            actionLog(actionLogData);
                            window.location.reload();
                        }
                        else {
                            hideLoader();
                            notify("error", "Error", res.message);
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


function SaveItem(isSaveWithNew, defaultImagePath) {


    if ($("#frm_item").valid()) {
        if (isSaveWithNew) {
            showSpinner("#saveNewItem");
            $('#saveItem').prop('disabled', true);
        }
        else {
            showSpinner("#saveItem");
            $('#saveNewItem').prop('disabled', true);
        }
        let itemForm = $("#frm_item")[0];
        let itemcategoryForm = $("#frm_CategoryForm")[0];
        var newjsonobj = [].reduce.call(document.forms['frm_item'].elements, (a, b) => (a[b.name] = b.value, a), {});
        delete newjsonobj.jsonOldData;
        var json = JSON.stringify(newjsonobj, 0, 4);
        var mainForm = [itemForm, itemcategoryForm]
        var formDataObject = new FormData(); // using additional FormData object 
        for (var i = 0; i < 3; i++) {
            var form = mainForm[i];
            var data = new FormData(form);
            var formValues = data.entries()
            while (!(ent = formValues.next()).done) {

                // Note the change here
                formDataObject.append(`${ent.value[0]}`, ent.value[1])
            }
        }
        
        $.ajax({
            url: `${baseURL}/Item/InsertItemDetail`,
            type: "POST",
            data: formDataObject,
            cache: false,
            enctype: 'multipart/form-data',
            processData: false,
            contentType: false,
            headers: {
                'Authorization': 'Bearer ' + tokenvalue
            },
            success: function (res) {
                if (res.statusCode == 401) {
                    UnAuthorized();
                }
                else if (res.success) {
                    hideLoader();
                    notify("success", "Success", res.message);
                    let actionData = {
                        CompanyID: getEncryptedCompanyID(),
                        PropertyID: gePropertyID(),
                        AssociationID: res.data,
                        UserID: getUserID(),
                        PageURL: window.location.href,
                        AssociationType_Term: 'Item',
                        OperationType_Term: 'INSERT',
                        EntityName: 'mst_item',
                        APIName: `${baseURL}/Item/InsertItemDetail`,
                        MethodName: 'mst_item_Insert',
                        NewJSON: json,//JSON.stringify(input),
                        Narration: 'ItemName ' + $("#itemModel_ItemName").val() + ' is Inserted'
                    }
                    actionLog(actionData);

                    if (isSaveWithNew) {
                        resetFormTag(defaultImagePath);
                        hideSpinner("#saveNewItem");
                        $('#saveItem').prop('disabled', false);
                        //var $form = resetForm($('#frm_item'));
                        //return $form;
                    } else {
                        redirectToItemList();
                    }
                }
                else {
                    if (isSaveWithNew) {
                        hideSpinner("#saveNewItem");
                        $('#saveItem').prop('disabled', false);
                    }
                    else {
                        hideSpinner("#saveItem");
                        $('#saveNewItem').prop('disabled', false);
                    }
                    notify("error", "Error", res.message);
                }
            },
            error: function (err) {
                if (isSaveWithNew) {
                    hideSpinner("#saveNewItem");
                    $('#saveItem').prop('disabled', false);
                }
                else {
                    hideSpinner("#saveItem");
                    $('#saveNewItem').prop('disabled', false);
                }
                notify("error", "Error", err.message);
            }
        });
    }
}

function redirectToItemList() {
    window.location.href = "../Item/Index";
}


function UpdateItem() {
    if ($("#frm_item").valid()) {
        showSpinner("#saveItem");
        let itemForm = $("#frm_item")[0];
        let itemcategoryForm = $("#frm_CategoryForm")[0];
        var newjsonobj = [].reduce.call(document.forms['frm_item'].elements, (a, b) => (a[b.name] = b.value, a), {});
        delete newjsonobj.jsonOldData;
        var json = JSON.stringify(newjsonobj, 0, 4);
        var mainForm = [itemForm, itemcategoryForm]
        var formDataObject = new FormData(); // using additional FormData object 
        for (var i = 0; i < 3; i++) {
            var form = mainForm[i];
            var data = new FormData(form);
            var formValues = data.entries()
            while (!(ent = formValues.next()).done) {
                formDataObject.append(`${ent.value[0]}`, ent.value[1])
            }
        }
        $.ajax({
            url: `${baseURL}/Item/UpdateItemDetail`,
            type: "POST",
            data: formDataObject,
            cache: false,
            enctype: 'multipart/form-data',
            processData: false,
            contentType: false,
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
                        AssociationID: $("#ItemID").val(),
                        UserID: getUserID(),
                        PageURL: window.location.href,
                        AssociationType_Term: 'Item',
                        OperationType_Term: 'UPDATE',
                        EntityName: 'mst_item',
                        APIName: `${baseURL}/Item/UpdateItemDetail`,
                        MethodName: 'mst_item_Update',
                        NewJSON: json,//JSON.stringify(input),
                        OldJSON: $("#itemModel_jsonOldData").val(),
                        Narration: 'Item ' + $("#itemModel_ItemName").val() + ' is Updated'
                    }
                    actionLog(actionData);
                    redirectToItemList();
                    hideSpinner("#saveItem");
                    notify("success", "Success", res.message);
                }
                else {
                    if (res.statusValueCode != 1) {
                        hideSpinner("#saveItem");
                        var itemID = $("#ItemID").val();
                        errorMeassgaeAlert(itemID, res.message);
                    }
                    else {
                        hideSpinner("#saveItem");
                        notify("error", "Error", res.message);
                    }

                    //notify("error", "Error", res.message);
                }
            },
            error: function (err) {
                hideSpinner("#saveItem");
                notify("error", "Error", err.message);
            }
        });
    }
}

function errorMeassgaeAlert(itemID, message) {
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
            //window.location.href = `/Item/EditItem?${$.param({ "companyID": companyID, "propertyID": propertyID, "itemID": itemID, "data": tokenvalue })}`;
        }
        else {
            redirectToItemList();
        }
    });
}

function resetControl() {
    $("#CategoryID").val("");
    $("#CategoryNameID").val("");
    $("#CategoryName").val("");
    $("#Location_Term").val("");
    $("#TransactionPointID").val("");
    $("#Category_Location_Term").val("");
    $("#IterationIdForDelete").val("");
}


function resetFormTag(defaultImagePath) {
    var form = $("#frm_item")[0];
    $("#itemcategoryList").empty();
    $(':input', form).each(function () {
        var type = this.type;
        var tag = this.tagName.toLowerCase(); // normalize case
        // to reset the value attr of text inputs,
        // password inputs, fileUpload and textareas
        if (type == 'text' || type == 'password' || tag == 'textarea' || type == 'file')
            this.value = "";
        // checkboxes and radios need to have their checked state cleared
        else if (type == 'checkbox' || type == 'radio')
            this.checked = false;
        // select elements need to have their 'selectedIndex' property set to -1
        // (this works for both single and multiple select elements)
        else if (tag == 'select')
            this.selectedIndex = "";
    });

    $("#itemThumbnailImage").prop('src', defaultImagePath);

}




function getItemList(isSuccess, message) {
    let input = new Object();
    input.companyID = getCompanyID();
    input.propertyID = gePropertyID();
    input.token = getToken();
    addItemSkeltonGrid();
    $.get(`../Item/GetPropertyList`, input, function (res) {
        removeItemSkeltonGrid();
        if (res.includes("401.svg")) {
            $("#unAuthorizeSection").html(res);
            $("#main_section").addClass("hide");
            $("#unAuthorizeSection").removeClass("hide");
        }
        else {
            $("#itemListMain").html(res);
            $("#main_section").removeClass("hide");
            $("#unAuthorizeSection").addClass("hide");

            if (isSuccess != undefined) {
                if (isSuccess) {
                    notify("success", "Success", message);
                }
                else {
                    notify("error", "Error", message);
                }
            }
            let actionLogData = {
                CompanyID: getEncryptedCompanyID(),
                PropertyID: gePropertyID(),
                UserID: getUserID(),
                PageURL: window.location.href,
                AssociationType_Term: 'Item',
                OperationType_Term: 'SELECT',
                EntityName: 'mst_item',
                APIName: `${baseURL}/Item/GetPropertyList`,
                MethodName: 'mst_item_GetList',
                Narration: 'Get List of Item'
            }
            actionLog(actionLogData);
        }
    });

}


function addItemSkeltonGrid() {
    $("#skelton_table").removeClass('hide');
    BindSkeleton('line', $("#skelton_table").parent());
    $("#itemListMain").empty();
}

function removeItemSkeltonGrid() {
    $("#skelton_table").addClass('hide');
    $('.skeleton-post').remove();
}

function addNewItem() {
    let defaultInput = new Object();
    defaultInput.companyID = getCompanyID();
    defaultInput.propertyID = gePropertyID();
    defaultInput.token = tokenvalue;
    defaultInput.userID = getUserID();

    $.ajax({
        url: `../Item/AddNewItem`,
        type: "POST",
        dataType: 'html',
        data: { defaultInput },
        cache: false,
        beforeSend: function () {
            showLoader();
        },
        headers: {
            'Authorization': 'Bearer ' + tokenvalue
        },
        complete: function () {
            hideLoader();
        },
        success: function (res) {
            $("#mainItemView").html(res);
            $("#frm_item").removeData('validator');
            $("#frm_item").removeData('unobtrusiveValidation');
            $.validator.unobtrusive.parse("#frm_item");
            // item category
            $("#frm_CategoryForm").removeData('validator');
            $("#frm_CategoryForm").removeData('unobtrusiveValidation');
            $.validator.unobtrusive.parse("#frm_CategoryForm");


        },
        error: function (err) {
        }
    })
}

