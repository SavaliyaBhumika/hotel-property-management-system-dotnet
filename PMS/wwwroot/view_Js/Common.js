const APIURL = getBaseURL();

var fileExtension = [".pdf", ".png", ".jpg", ".tiff", ".jpeg", ".svg", ".ppt", ".gif"];

//implement common toaster message
function notify(type, title, message) {
    //CREATE TOAST CONTAINER IF IT DOESN'T EXIST
    if ($('.toast-container').length == 0) {
        $('<div>', {
            'class': 'toast-container',
            'aria-live': 'polite',
            'aria-atomic': 'true',
        })
            .appendTo(document.body);
    }

    //VARIABLES
    var toast_container = $('.toast-container'),
        toast_type = type,
        toast_icon = null,
        toast_title = title,
        toast_message = message,
        toast_btn_close_svg = "<img src='../../media/local-images/icons/cancel_black.png'>" //'<svg class="svg-inline--fa fa-times fa-w-11 fa-fw fa-xs" aria-hidden="true" focusable="false" data-prefix="fas" data-icon="times" role="img" xmlns="http://www.w3.org/2000/svg" viewBox="0 0 352 512" data-fa-i2svg=""><path fill="currentColor" d="M242.72 256l100.07-100.07c12.28-12.28 12.28-32.19 0-44.48l-22.24-22.24c-12.28-12.28-32.19-12.28-44.48 0L176 189.28 75.93 89.21c-12.28-12.28-32.19-12.28-44.48 0L9.21 111.45c-12.28 12.28-12.28 32.19 0 44.48L109.28 256 9.21 356.07c-12.28 12.28-12.28 32.19 0 44.48l22.24 22.24c12.28 12.28 32.2 12.28 44.48 0L176 322.72l100.07 100.07c12.28 12.28 32.2 12.28 44.48 0l22.24-22.24c12.28-12.28 12.28-32.19 0-44.48L242.72 256z"></path></svg>';

    //VARIABLE - ICON
    //GENERAL:
    switch (toast_type) {
        case 'info': toast_icon = '<svg viewBox="0 0 448 512"><path fill="#f8f9fa" d="M400 32H48C21.49 32 0 53.49 0 80v352c0 26.51 21.49 48 48 48h352c26.51 0 48-21.49 48-48V80c0-26.51-21.49-48-48-48zm-176 86c23.196 0 42 18.804 42 42s-18.804 42-42 42-42-18.804-42-42 18.804-42 42-42zm56 254c0 6.627-5.373 12-12 12h-88c-6.627 0-12-5.373-12-12v-24c0-6.627 5.373-12 12-12h12v-64h-12c-6.627 0-12-5.373-12-12v-24c0-6.627 5.373-12 12-12h64c6.627 0 12 5.373 12 12v100h12c6.627 0 12 5.373 12 12v24z" /></svg>'; break;
        case 'warning': toast_icon = '<svg viewBox="0 0 576 512"><path fill="#343a40" d="M569.517 440.013C587.975 472.007 564.806 512 527.94 512H48.054c-36.937 0-59.999-40.055-41.577-71.987L246.423 23.985c18.467-32.009 64.72-31.951 83.154 0l239.94 416.028zM288 354c-25.405 0-46 20.595-46 46s20.595 46 46 46 46-20.595 46-46-20.595-46-46-46zm-43.673-165.346l7.418 136c.347 6.364 5.609 11.346 11.982 11.346h48.546c6.373 0 11.635-4.982 11.982-11.346l7.418-136c.375-6.874-5.098-12.654-11.982-12.654h-63.383c-6.884 0-12.356 5.78-11.981 12.654z" /></svg>'; break;
        case 'success': toast_icon = '<svg viewBox="0 0 512 512"><path fill="#f8f9fa" d="M504 256c0 136.967-111.033 248-248 248S8 392.967 8 256 119.033 8 256 8s248 111.033 248 248zM227.314 387.314l184-184c6.248-6.248 6.248-16.379 0-22.627l-22.627-22.627c-6.248-6.249-16.379-6.249-22.628 0L216 308.118l-70.059-70.059c-6.248-6.248-16.379-6.248-22.628 0l-22.627 22.627c-6.248 6.248-6.248 16.379 0 22.627l104 104c6.249 6.249 16.379 6.249 22.628.001z" /></svg>'; break;
        case 'error': toast_icon = '<svg viewBox="0 0 512 512"><path fill="#f8f9fa" d="M497.9 150.5c9 9 14.1 21.2 14.1 33.9v143.1c0 12.7-5.1 24.9-14.1 33.9L361.5 497.9c-9 9-21.2 14.1-33.9 14.1H184.5c-12.7 0-24.9-5.1-33.9-14.1L14.1 361.5c-9-9-14.1-21.2-14.1-33.9V184.5c0-12.7 5.1-24.9 14.1-33.9L150.5 14.1c9-9 21.2-14.1 33.9-14.1h143.1c12.7 0 24.9 5.1 33.9 14.1l136.5 136.4zM377.6 338c4.7-4.7 4.7-12.3 0-17l-65-65 65.1-65.1c4.7-4.7 4.7-12.3 0-17L338 134.4c-4.7-4.7-12.3-4.7-17 0l-65 65-65.1-65.1c-4.7-4.7-12.3-4.7-17 0L134.4 174c-4.7 4.7-4.7 12.3 0 17l65.1 65.1-65.1 65.1c-4.7 4.7-4.7 12.3 0 17l39.6 39.6c4.7 4.7 12.3 4.7 17 0l65.1-65.1 65.1 65.1c4.7 4.7 12.3 4.7 17 0l39.4-39.8z" /></svg>'; break;
        case 'other': toast_icon = '<svg class="fa-spin" viewBox="0 0 512 512"><path fill="#f8f9fa" d="M304 48c0 26.51-21.49 48-48 48s-48-21.49-48-48 21.49-48 48-48 48 21.49 48 48zm-48 368c-26.51 0-48 21.49-48 48s21.49 48 48 48 48-21.49 48-48-21.49-48-48-48zm208-208c-26.51 0-48 21.49-48 48s21.49 48 48 48 48-21.49 48-48-21.49-48-48-48zM96 256c0-26.51-21.49-48-48-48S0 229.49 0 256s21.49 48 48 48 48-21.49 48-48zm12.922 99.078c-26.51 0-48 21.49-48 48s21.49 48 48 48 48-21.49 48-48c0-26.509-21.491-48-48-48zm294.156 0c-26.51 0-48 21.49-48 48s21.49 48 48 48 48-21.49 48-48c0-26.509-21.49-48-48-48zM108.922 60.922c-26.51 0-48 21.49-48 48s21.49 48 48 48 48-21.49 48-48-21.491-48-48-48z" /></svg>'; break;

        //DEFAULT
        default: toast_icon = '<i style="width:35px;height:35px" class="fas fa-' + toast_type + '"></i>';
    }


    //CREATE NOTIFICATION
    $('<div>', {
        'class': 'toast',
        'data-autohide': 'true',
        'data-delay': '5000',
        'data-type': toast_type,
        'role': 'alert',
        'aria-live': 'assertive',
        'aria-atomic': 'true',
    })
        .html('<div class="toast-content"><div class="toast-icon">' + toast_icon + '</div><div class="toast-body"><strong>' + toast_title + '</strong><div>' + toast_message + '</div></div></div><button class="close" type="button" data-dismiss="toast" aria-label="Close"><span aria-hidden="true">' + toast_btn_close_svg + '</span></button>')
        .appendTo(toast_container)
        .toast('show');

    //REMOVE HIDDEN TOAST
    $('.toast').on('hidden.bs.toast', function () {
        $(this).toast('dispose').remove();
    });
}


// implement sweet alert 2
function swtAlertShow(title, message, icon, showConfirmButton, showCancelButton) {
    Swal.fire({
        title: "<strong>" + title + "</strong>",
        icon: icon, //"error",
        html:
            "You can use <b>bold text</b>, " +
            '<a href="//sweetalert2.github.io">links</a> ' +
            "and other HTML tags", ///message
        showCloseButton: true,
        showCancelButton: showCancelButton, //true,
        focusConfirm: false,
        confirmButtonText: "Ok Great!",
        confirmButtonAriaLabel: "Thumbs up, great!",
        cancelButtonText: "Cancel",
        cancelButtonAriaLabel: "Thumbs down",
    });
}


function showLoader() {
    $("#main_loader").removeClass("hide");
    $("#blockloader").addClass("show");
}

function hideLoader() {
    $("#main_loader").removeClass("show");
    $("#main_loader").addClass("hide");
}


function BindSkeleton(Skeletontype, obj) {
    if (Skeletontype == "line") {
        $(obj).append("<div class='skeleton-post'><div class='skeleton-line'></div ><div class='skeleton-line'></div ><div class='skeleton-line'></div ><div class='skeleton-line'></div ></div >");
    }
}

function RemoveSkeleton(obj) {

    $(obj).find(".skeleton-post").remove();

}

function objectToFormData(obj) {
    let formData = new FormData();
    appendFormData(formData, obj);
    return formData;
}

function appendFormData(formData, data, root = null) {
    root = root || '';
    if (data instanceof File) {
        formData.append(root, data);
    } else if (Array.isArray(data)) {
        for (var i = 0; i < data.length; i++) {
            if (data[i] instanceof File) {
                this.appendFormData(formData, data[i], root);
            } else {
                this.appendFormData(formData, data[i], root + '[' + i + ']');
            }
        }
    } else if (typeof data === 'object' && data) {
        for (var key in data) {
            if (data.hasOwnProperty(key)) {

                let value = data[key];

                if (root === '') {
                    this.appendFormData(formData, value, key);
                } else {
                    this.appendFormData(formData, value, root + '.' + key);
                }
            }
        }
    } else {
        if (data !== null && typeof data !== 'undefined') {
            formData.append(root, data);
        }
    }
}

//function swtAlertSuccess(title, message) {
//    Swal.fire({
//        title: "<strong>" + title + "</strong>",
//        icon: "success",
//        html:
//            "You can use <b>bold text</b>, " +
//            '<a href="//sweetalert2.github.io">links</a> ' +
//            "and other HTML tags",
//        showCloseButton: true,
//        showCancelButton: true,
//        focusConfirm: false,
//        confirmButtonText: "Ok Great!",
//        confirmButtonAriaLabel: "Thumbs up, great!",
//        cancelButtonText: "Cancle",
//        cancelButtonAriaLabel: "Thumbs down",
//    });
//}
//function swtAlertWarning(title, message) {
//    Swal.fire({
//        title: "<strong>" + title + "</strong>",
//        icon: "warning",
//        html:
//            "You can use <b>bold text</b>, " +
//            '<a href="//sweetalert2.github.io">links</a> ' +
//            "and other HTML tags",
//        showCloseButton: true,
//        showCancelButton: true,
//        focusConfirm: false,
//        confirmButtonText: "Ok Great!",
//        confirmButtonAriaLabel: "Thumbs up, great!",
//        cancelButtonText: "Cancle",
//        cancelButtonAriaLabel: "Thumbs down",
//    });
//}
//function swtAlertInfo(title, message) {
//    Swal.fire({
//        title: "<strong>" + title + "</strong>",
//        icon: "info",
//        html:
//            "You can use <b>bold text</b>, " +
//            '<a href="//sweetalert2.github.io">links</a> ' +
//            "and other HTML tags",
//        showCloseButton: true,
//        showCancelButton: true,
//        focusConfirm: false,
//        confirmButtonText: "Ok Great!",
//        confirmButtonAriaLabel: "Thumbs up, great!",
//        cancelButtonText: "Cancle",
//        cancelButtonAriaLabel: "Thumbs down",
//    });
//}


function resetForm(form) {
    var $form = form; ///$('#frm_item');

    //reset jQuery Validate's internals
    $form.validate().resetForm();

    //reset unobtrusive validation summary, if it exists
    $form.find("[data-valmsg-summary=true]")
        .removeClass("validation-summary-errors")
        .addClass("validation-summary-valid")
        .find("ul").empty();

    //reset unobtrusive field level, if it exists
    $form.find("[data-valmsg-replace]")
        .removeClass("field-validation-error")
        .addClass("field-validation-valid")
        .empty();

    return $form;
};

//reset a form given a jQuery selected form or a child by default validation is also reset
//$.fn.formReset = function (resetValidation) {
//    var $form = this.closest('form');

//    $form[0].reset();

//    if (resetValidation == undefined || resetValidation) {
//        $form.resetValidation();
//    }

//    return $form;
//} 

function SWitchDashbord() {
    let companyID = getEncryptedCompanyID();
    let propertyID = gePropertyID();
    let url = `../Home/SwitchboardLayout?companyID=${companyID}&propertyID=${propertyID}`;
    window.location.href = url;
}

function documentViewer(fileURL, documentTitle, fileName, documentNo, extension) {
    let documentModel = new Object();
    documentModel.OriginalDocumentPath = fileURL;
    documentModel.DocumentTitle = documentTitle;
    documentModel.FileName = fileName;
    documentModel.DocumentType_Term = extension;
    documentModel.DocumentNo = documentNo;

    if (fileExtension.includes(extension.toLowerCase())) {
        $.ajax({
            type: "Post",
            url: '../Base/DocumentViewer',
            data: documentModel,
            dataType: 'html',
            contentType: 'application/x-www-form-urlencoded; charset=UTF-8',
            success: function (data) {
                $('#documentViewerModalPopup').html(data);
                $("#documentViewerModalPopup").modal('show');
            },
            error: function (err) {
                alert("Content load failed.");
            }
        });
    }
    else {
        const tempLink = document.createElement('a');
        tempLink.style.display = 'none';
        tempLink.href = fileURL || '';
        let fileName = new Date().getTime().toString();
        fileExtension = fileExtension == null ? '' : fileExtension;
        fileName = `${fileName}.${fileExtension}`;
        tempLink.setAttribute('download', fileName);
        tempLink.click();
    }

}

function closeDocumentViewerModal() {
    $('#documentViewerModalPopup').html('');
    $("#documentViewerModalPopup").modal('hide');
}


function actionLog(input) {
    $.ajax({
        type: "POST",
        data: JSON.stringify(input),
        url: `${APIURL}/ActionLog/InsertActionLog`,
        contentType: "application/json;charset=utf-8",
        dataType: "json",
        async: true,
        headers: {
            'Authorization': 'Bearer ' + getToken()
        },
    });

}
function downloadDoc(fileURL, fileExtension) {

    const tempLink = document.createElement('a');
    tempLink.style.display = 'none';
    tempLink.href = fileURL || '';
    let fileName = new Date().getTime().toString();
    fileExtension = fileExtension == null ? '' : fileExtension;
    fileName = `${fileName}${fileExtension}`;
    tempLink.target = "_blank";
    tempLink.setAttribute('download', fileName);
    tempLink.click();
}

function getCurrentDateTime() {

    var today = new Date();
    setInterval(function () {
        let currentDateTime = new Date(today.setSeconds(today.getSeconds() + 1));

        let getCurrentDay = moment(currentDateTime).format("DD");
        $("#currentDate_Day").html(getCurrentDay);

        let getCurrentMonth = moment(currentDateTime).format("MMM");
        $("#currentDate_Month").html(getCurrentMonth);

        //let currentTimeFormat = moment(currentDateTime).format("hh:mm:ss A");
        //$("#currentDate_Time").html(currentTimeFormat);
        $("#currentDate_Time").html(moment().format('LTS'));
    }, 1000);



}

$(document).ajaxSuccess(function (data, data1) {
    if (data1.responseText != "") {
        if (data1.responseText.indexOf("\"statusCode\":401") >= 0) {
            UnAuthorized()
        }
    }
});

function UnAuthorized() {
    let url = window.location.href;    if (url.includes("housekeeping")) {        window.location.href = '/frontdesk/Dashboard/UnAuthorized';    }    else if (url.includes("frontdesk")) {        window.location.href = '/frontdesk/Dashboard/UnAuthorized';
    }    else if (url.includes("backoffice")) {        window.location.href = '/frontdesk/Dashboard/UnAuthorized';    }    else {        window.location.href = '/Home/UnAuthorized';    }

    //window.location.href = '/Home/UnAuthorized';
    //$("body").find(".container-fluid:first").html('<div class="img-401"> <img src="/media/Error-images/401.svg" /></div>');
}

function ErrorPage404() {
    window.location.href = '/Home/ErrorPage404';
}

//$(document).ready(function () {
//    $('.datepicker').datepicker({
//        format: getDateFormat(),
//        todayHighlight: true,
//        pickTime: false,
//        weekStart: 0,
//        startDate: '1d',
//        multidate: false,
//        autoclose: true,
//        minDate: new Date()
//    });
//});


function objectifyForm(formArray) {
    //serialize data function
    var returnArray = {};
    for (var i = 0; i < formArray.length; i++) {
        returnArray[formArray[i]['name']] = formArray[i]['value'];
    }
    return returnArray;
}

function showSwitchDashboardSpinner(id) {
    $(id).prop('disabled', true);
    $(id).attr("data-text", $(id).text().trim())
    $(id).html('Saving...<span><img class="white-loader " src="../../../media/local-images/loader/loader-white.svg" /></span>')
}

function showSpinner(id) {
    $(id).prop('disabled', true);
    $(id).attr("data-text", $(id).text().trim())
    $(id).html('Saving...<span><img class="white-loader " src="../media/local-images/loader/loader-white.svg" /></span>')
}

function hideSpinner(id) {
    $(id).prop('disabled', false);
    $(id).text($(id).attr("data-text"));
}
function clearPropertyCookie() {
    setCookie('PropertyName', '');
    setCookie('PropertyID', '');
    window.location.href = `/Property/SelectProperty`;
}