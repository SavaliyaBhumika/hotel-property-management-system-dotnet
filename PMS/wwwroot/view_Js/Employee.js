const baseURL = getBaseURL();
const tokenvalue = getToken();
var generalForm;
var employeementForm;
var frmOtherForm;


$(document).ready(function () {

    $("#employeeProfileBrowser").change(function (event) {
        var reader = new FileReader();
        reader.onload = function () {
            $("#employeeProfileLogoImage").attr("src", reader.result);
        };
        reader.readAsDataURL(event.target.files[0]);
    });
      
    $('.datepicker').datepicker({
        format: getDateFormat(),
        todayHighlight: true,
        pickTime: false,
        weekStart: 0,
        startDate: '1d',
        multidate: false,
        autoclose: true,
        minDate: new Date()
    });


    $("#DateOfJoining").datepicker("update", new Date($("#DateOfJoining").val())).on('changeDate', dateChanged);
    $("#DateOfLeaving").datepicker("update", new Date($("#DateOfLeaving").val()));

});


function dateChanged(ev) {
    let leftDate = moment($('#DateOfLeaving').val()).toDate();
    if (moment(leftDate).isBefore(ev.date)) {
        $('#DateOfLeaving').datepicker('setDate', '');
    }
    $('#DateOfLeaving').datepicker('setStartDate', new Date(ev.date));

}


//server side pagination dont delete
/* ********************************************* /

/**
 *  
 * SearchEmployeeVM employeeViewModel = new SearchEmployeeVM();
 * int recordsTotal = 0;
 * SearchEmployeeVM model = new SearchEmployeeVM();
 * model.CompanyID = _httpContextAccessor.HttpContext.Session.GetString("companyid");
 * 
 * model.PageSize = int.Parse(Request.Form["length"].FirstOrDefault());
 * model.SortColumn = Request.Form["columns[" + Request.Form["order[0][column]"].FirstOrDefault() + "][name]"].FirstOrDefault();
 * model.SortDirection = Request.Form["order[0][dir]"].FirstOrDefault();
 * 
 * var start = Request.Form["start"].FirstOrDefault();
 * var draw = Request.Form["draw"].FirstOrDefault();
 * var searchValue = Request.Form["search[value]"].FirstOrDefault();
 * int skip = start != null ? Convert.ToInt32(start) : 0;
 * model.PageNum = ((int.Parse(start) / model.PageSize) + 1);
 * 
 * model.SearchData = string.IsNullOrEmpty(searchValue) ? null : searchValue;

 * function getEmployeeList() {
 * 
 *     $("#employeetable").after("<div class='skeleton-post'><div class='skeleton-line'></div ><div class='skeleton-line'></div ><div class='skeleton-line'></div ><div class='skeleton-line'></div ></div >");
 * 
 *     $("#employeetable").DataTable({
 *         "language":
 *         {
 *             "searchPlaceholder": "Search Display Name",
 *             "processing": "<div class='overlay custom-loader-background'><i class='fa fa-cog fa-spin custom-loader-color'></i></div>"
 *         },
 *         "processing": true,
 *         "serverSide": true,
 *         "filter": true,
 *         "orderMulti": false,
 *         "destroy": true,
 *         "bAutoWidth": true,
 *         "responsive": true,
 *         "aLengthMenu": [50, 100, 200, 250],
 *         dom: "Blfrtip",
 *         buttons: [
 *             {
 *                 extend: 'copy',
 *                 className: 'copyButton',
 *             },
 *             {
 *                 extend: 'csv',
 *                 className: 'csvButton',
 *                 exportOptions: {
 *                     columns: [1, 2, 3, 4, 5]
 *                 }
 *             },
 *             {
 *                 extend: 'excel',
 *                 className: 'excelButton',
 *             },
 *             {
 *                 extend: 'pdf',
 *                 className: 'pdfButton',
 *                 footer: true,
 *             },
 *             {
 *                 extend: 'print',
 *                 className: 'printButton',
 *             },
 *         ],
 *         "ajax": {
 *             "url": `/employee/GetEmaployeeList`,
 *             "type": "POST",
 *             "datatype": "json",
 *             "complete": function () {
 *                 $('.skeleton-post').remove();
 *             },
 *         },
 *         "columns": [
 *             { "data": "displayName", "name": "DisplayName" },
 *             { "data": "departmentName", "name": "Department Name" },
 *             { "data": "designation_Term", "name": "Designation Type" },
 *             { "data": "mobileNo", "name": "Mobile No." },
 *             { "data": "isSystemUser", "name": "System User" },
 *             { "data": "status_Term", "name": "Status" },
 *             {
 *                 "data": "employeeID", "name": "Action", className: "text-align-right",
 *                 "render": function (data, type, row, full, meta) {
 *                     let action = "<a class='btn table-btns table-update-button' onclick=EditEmployeeByID('" + row.companyID + "','" + row.employeeID + "','" + row.updateLog + "')></a>   <a class='btn table-btns table-delete-button' onclick=DeleteEmployeeByID('" + row.companyID + "','" + row.employeeID + "','" + row.updateLog + "')></a>";
 * 
 *                     return action;
 *                 }
 *             },
 *         ],
 * 
 *     });
 *     $("#employeetable tr");
 *     $("#employeetable tr").removeClass("even");
 * }
*/

function getEmployeeList(isSuccess, undefined) {
    let input = new Object();
    input.companyID = getCompanyID();
    input.token = tokenvalue;
    let url = `../employee/EmaployeeList`;
    addSkeltonGrid();
    $.post(url, input, function (res) {
        if (res.statusCode == 401) {
            UnAuthorized();
        }
        else {
            removeSkeltonGrid();
            $("#employeeListMain").html(res);
            bindEmployeeDataTable();
            let actionLogData = {
                CompanyID: getEncryptedCompanyID(),
                PropertyID: gePropertyID(),
                UserID: getUserID(),
                PageURL: window.location.href,
                AssociationType_Term: 'Employee',
                OperationType_Term: 'SELECT',
                EntityName: 'mst_employee',
                APIName: `${baseURL}/employee/EmaployeeList`,
                MethodName: 'mst_employee_GetList',
                Narration: 'Get List of Employee'
            }
            actionLog(actionLogData);
            if (isSuccess != undefined) {
                if (isSuccess) {
                    notify("success", "Success", message);
                }
                else if (isSuccess == false) {
                    notify("error", "Error", message);
                }
            }
        }

    });
}


function goBackForm(tabName, formID) {
    $("#" + tabName).val("general");
    $("#" + formID).click();
}

function gotoPreviousTab(id, activeTabName) {
    //$("#activeTabName").val(activeTabName);
    //$("#" + id).click();
    if (id == "nav_general") {
        $("#nav_general").addClass("show active");
        $("#general").addClass("show active");
        $("#employement").removeClass("show active");
        $("#nav_employement").removeClass("show active");
    }
    else if (id == "nav_employement") {
        $("#nav_employement").addClass("show active");
        $("#employement").addClass("show active");
        $("#others").removeClass("show active");
        $("#nav_others").removeClass("show active");
    }
    

}


function EditEmployeeByID(companyID, employeeID, updateLog) {
    let url = `/employee/EditEmployee?${$.param({ "companyID": companyID, "employeeID": employeeID })}`;
    window.location.href = url;

}

function submitEmployeeForm(input, json) {
    $.ajax({
        url: `${baseURL}/Employee/InsertEmployeeDetail`,
        type: "POST",
        data: input,
        enctype: 'multipart/form-data',
        processData: false,
        contentType: false,
        cache: false,
        headers: {
            'Authorization': 'Bearer ' + tokenvalue
        },
        beforeSend: function () {
            showLoader();
            showSpinner("#btn_save");
        },
        complete: function () {
            hideLoader();
        },
        success: function (res) {
            if (res.statusCode == 401) {
                UnAuthorized();
            }
            else {
                if (res.success) {
                    let actionData = {
                        CompanyID: getEncryptedCompanyID(),
                        PropertyID: gePropertyID(),
                        AssociationID: res.data,
                        UserID: getUserID(),
                        PageURL: window.location.href,
                        AssociationType_Term: 'Employee',
                        OperationType_Term: 'INSERT',
                        EntityName: 'mst_Employee',
                        APIName: `${baseURL}/Employee/InsertEmployeeDetail`,
                        MethodName: 'mst_Employee_Insert',
                        NewJSON: json,
                        Narration: 'Employee ' + $("#employee_EmployeeID").val() + ' is Inserted'
                    }
                    actionLog(actionData);
                    notify("success", "Success", res.message);

                    hideSpinner("#btn_save");

                    redirectToEmployeeList();
                }
                else {
                    notify("error", "Error", res.message);
                    hideSpinner("#btn_save");
                }
            }

        },
        error: function (err) {
            hideSpinner("#btn_save");
        }
    });
}


function gotoTab(tabNumber) {
    if (tabNumber == 0) {
        $("#general").addClass("show active");
        $("#others").removeClass("show active");
        $("#employement").removeClass("show active");
    }
    if (tabNumber == 1) {
        if (!$("#frm_general").valid()) {
            notify("error", "Error", "Please Fillup General Form");
            $("#activeTabName").val("general");
            window.event.cancelBubble = true;
        }
        else {
            $("#general").removeClass("show active");
            $("#others").removeClass("show active");
            $("#employement").addClass("show active");
            $("#nav_employement").addClass("show active");
            $("#nav_general").removeClass("show active");
            $("#activeTabName").val("employement");
        }
    }
    if (tabNumber == 2) {
        if (!$("#frm_general").valid() || !$("#frm_employement").valid()) {
            if (!$("#frm_general").valid()) {
                notify("error", "Error", "Please Fillup General Form");
            }
            if (!$("#frm_employement").valid()) {
                notify("error", "Error", "Please Fillup Employee Form");
            }
            window.event.cancelBubble = true;
        }
        else {
            $("#employement").removeClass("show active");
            $("#general").removeClass("show active");
            $("#others").addClass("show active");
            $("#activeTabName").val("others");

            $("#nav_others").addClass("show active");
            $("#nav_employement").removeClass("show active");
            $("#nav_general").removeClass("show active");

        }
    }
}

function getDisplayName() {
    let fname = $("#FName").val();
    let mname = $("#MName").val();
    let lname = $("#LName").val();
    let displayName = "";
    if (fname != null && fname != undefined && fname.trim() != "") {
        displayName = fname;
    }

    if (mname != null && mname != undefined && mname.trim() != "") {
        displayName = `${displayName}  ${mname}`;
    }

    if (lname != null && lname != undefined && lname.trim() != "") {
        displayName = `${displayName}  ${lname}`;
    }
    $("#DisplayName").val(displayName);
}

function redirectToEmployeeList() {
    window.location.href = "../Employee/Index";
}

function isSystemUserChanged(event) {
    if (event.checked) {
        $("#systemUserInfo").removeClass('hide');
        $("#systemUserInfo").addClass('show');
        $("#userEmail").rules("add", { required: true, messages: { required: "Email is Required." } });
        $("#Password").rules("add", { required: true, messages: { required: "Password is Required." } });
        $("#ConfirmPassword").rules("add", {
            required: true,
            messages: { required: "Confirm Password is Required." }
        },
            {
                equalTo: "#Password",
                messages: { required: "Password and Confirm Password must match" }
            });
        $("#UserType_Term").rules("add", { required: true, messages: { required: "User Type is Required." } });

    }
    else {
        $("#systemUserInfo").removeClass('show');
        $("#systemUserInfo").addClass('hide');
        delete $("#userEmail").rules.required;
        delete $("#Password").rules.required;
        delete $("#ConfirmPassword").rules.required;
        delete $("#UserType_Term").rules.required;
        //$("#userEmail").rules("add", {  required: false });
        //$("#Password").rules("add", { required: false }); 
        //$("#ConfirmPassword").rules("add", {  required: false   });
        //$("#UserType_Term").rules("add", { required: false });

        $("#userEmail").rules("remove", "required");
        $("#Password").rules("remove", "required");
        $("#ConfirmPassword").rules("remove", "required");
        $("#ConfirmPassword").rules("remove", "equalTo");
        $("#UserType_Term").rules("remove", "required");

        $("#userEmail").val("");
        $("#Password").val("");
        $("#ConfirmPassword").val("");
        $("#UserType_Term").val("");
    }
}

function submitGeneralForm() {
    $("#employeeUserName").val($("#userEmail").val());
    if ($("#frm_general").valid()) {
        generalForm = $("#frm_general")[0];
        $("#activeTabName").val("employement");
        //$("#nav_employement").click();
        gotoTab(1);
    }

}

function submitEmployeMentForm() {
    if ($("#frm_employement").valid()) {
        employeementForm = $("#frm_employement")[0];
        $("#activeTabName").val("others");
        //$("#nav_others").click();
        gotoTab(2);
    }
}

function submitOthersForm(isNewEmployee) {
    if ($("#frm_others").valid()) {

        frmOtherForm = $("#frm_others")[0];
        finalSubmitForm(isNewEmployee);
    }
}

function finalSubmitForm(isNewEmployee) {
    let isSystemUser = $("#IsSystemUser").prop("checked");
    if (!isSystemUser) {
        $("#Password").val("");
        $("#ConfirmPassword").val("");
        $("#userEmail").val("");
    }

    var mainForm = [generalForm, employeementForm, frmOtherForm]
    var formDataObject = new FormData(); // using additional FormData object 

    var newjsonobj = [].reduce.call(document.forms['frm_general'].elements, (a, b) => (a[b.name] = b.value, a), {});
    var newjsonobj1 = [].reduce.call(document.forms['frm_employement'].elements, (a, b) => (a[b.name] = b.value, a), {});
    var newjsonobj2 = [].reduce.call(document.forms['frm_others'].elements, (a, b) => (a[b.name] = b.value, a), {});
    delete newjsonobj.jsonOldData;
    // var json = JSON.stringify(newjsonobj, 0, 4);

    var jsonarre = [];
    jsonarre.push(newjsonobj);
    jsonarre.push(newjsonobj1);
    jsonarre.push(newjsonobj2);
    var json = JSON.stringify(jsonarre);

    for (var i = 0; i < 3; i++) {
        var form = mainForm[i];
        var data = new FormData(form);
        var formValues = data.entries()
        while (!(ent = formValues.next()).done) {

            // Note the change here
            formDataObject.append(`${ent.value[0]}`, ent.value[1])
        }
    }


    if (isNewEmployee) {
        submitEmployeeForm(formDataObject, json);
    }
    else {
        updateEmployeeDetail(formDataObject, json);
    }
}

function updateEmployeeDetail(input, json) {
    $.ajax({
        url: `${baseURL}/Employee/UpdateEmployeeDetail`,
        type: "POST",
        data: input,
        enctype: 'multipart/form-data',
        processData: false,
        contentType: false,
        cache: false,
        headers: {
            'Authorization': 'Bearer ' + tokenvalue
        },
        beforeSend: function () {
            showLoader();
            showSpinner("#btn_save");
        },
        complete: function () {
            hideLoader();
        },
        success: function (res) {
            if (res.statusCode == 401) {
                UnAuthorized();
            }
            else {
                if (res.success) {
                    notify("success", "Success", res.message);
                    let actionData = {
                        CompanyID: getEncryptedCompanyID(),
                        PropertyID: gePropertyID(),
                        AssociationID: $("#employee_EmployeeID").val(),
                        UserID: getUserID(),
                        PageURL: window.location.href,
                        AssociationType_Term: 'Employee',
                        OperationType_Term: 'UPDATE',
                        EntityName: 'mst_Employee',
                        APIName: `${baseURL}/Employee/UpdateEmployeeDetail`,
                        MethodName: 'mst_Employee_Update',
                        NewJSON: json,
                        OldJSON: $("#employee_jsonOldData").val(),
                        Narration: 'Employee ' + $("#DisplayName").val() + ' is Updated'
                    }
                    actionLog(actionData);
                    hideSpinner("#btn_save");
                    redirectToEmployeeList();
                }
                else {
                    if (res.statusValueCode != 1) {
                        hideLoader();
                        errorMeassgaeAlert(res.message);
                    }
                    else {
                        hideLoader();
                        notify("error", "Error", res.message);
                        hideSpinner("#btn_save");
                    }
                }
            }

        },
        error: function (err) {
            notify("error", "Error", err.responseText);
            hideSpinner("#btn_save");
        }
    });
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
            redirectToEmployeeList();
        }
    });
}

function addSkeltonGrid() {
    $("#skelton_table").removeClass('hide');
    BindSkeleton('line', $("#skelton_table").parent());
    $("#employeeListMain").empty();
}

function removeSkeltonGrid() {
    $("#skelton_table").addClass('hide');
    $('.skeleton-post').remove();
}


function swtAlertDeleteEmployee(e, employeeID, displayName, updateLog, rowID) {
    let item = $("#itemObject_" + rowID).data("itemobject");
    e.preventDefault();
    Swal.fire({
        title: "<strong> Confirm ?  </strong>",
        icon: "question",
        html:
            "Are you sure want to delete  <b>" + displayName + "</b> ?",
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
            if (employeeID != null && employeeID != undefined && employeeID != "") {

                let url = `${baseURL}/employee/DeleteEmployee?${$.param({ "employeeID": employeeID, "updateLog": updateLog })}`;
                $.ajax({
                    url: url,
                    type: "GET",
                    dataType: 'json',
                    cache: false,
                    headers: {
                        'Authorization': 'Bearer ' + tokenvalue
                    },
                    beforeSend: function () {
                        //showLoader();
                        addSkeltonGrid();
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
                                    AssociationID: employeeID,
                                    UserID: getUserID(),
                                    PageURL: window.location.href,
                                    AssociationType_Term: 'Employee',
                                    OperationType_Term: 'DELETE',
                                    EntityName: 'mst_Employee',
                                    APIName: `${baseURL}/employee/DeleteEmployee`,
                                    MethodName: 'mst_Employee_Delete',
                                    OldJSON: JSON.stringify(item),
                                    Narration: 'Employee ' + displayName + ' is Deleted'
                                }
                                actionLog(actionLogData);
                                removeSkeltonGrid();
                                $('#skelton_table').DataTable().clear().destroy();
                                getEmployeeList(true, res.message);

                            }
                            else {
                                removeSkeltonGrid();
                                notify("error", "Error", res.message);
                            }
                        }

                    },
                    complete: function () {
                        //hideLoader();
                        removeSkeltonGrid();
                    },
                    error: function (error) {
                        //hideLoader();
                        removeSkeltonGrid();
                    }
                });
            }
        }
    });
}

function redirectToEmployeeList() {
    window.location.href = "../Employee/Index";
}



function bindEmployeeDataTable() {
    $("#employeetable").DataTable({
        "destroy": true,
        "bAutoWidth": true,
        "responsive": true,
        //"dom": "Blfrtip",
        "lengthMenu": [[10, 25, 100, -1], [10, 25, 100, "All"]],
        "pageLength": 10,
        "filter": true,
        "orderMulti": false,
        "columnDefs": [
            { orderable: false, targets: -1 }
        ]
    });
}

function editEmployee(companyID, employeeID) {
    let url = `/Employee/EditEmployee?${$.param({ "companyID": companyID, "employeeID": employeeID, "data": tokenvalue })}`;
    window.location.href = url;
    showLoader();
}