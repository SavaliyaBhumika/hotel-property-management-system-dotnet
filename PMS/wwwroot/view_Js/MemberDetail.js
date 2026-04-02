$(document).ready(function () {
    $("#memberProfileFileBrowser").change(function (event) {
        const file = event.target.files[0];
        const fileType = file['type'];
        const validImageTypes = ['image/gif', 'image/jpeg', 'image/png', 'image / jpg','image/jfif'];
        if (validImageTypes.includes(fileType)) {
            // invalid file type code goes here.
            var reader = new FileReader();
            reader.onload = function () {
                $("#memberProfile").attr("src", reader.result);
            };
            reader.readAsDataURL(event.target.files[0]);
        }
        else {
            $("#member_OldFileName").val("");
            $("#memberProfileFileBrowser").val("");
            $("#memberProfile").removeAttr("src");
            $("#memberProfile").attr("src", "/media/svg/avatars/user.svg");
        }
    });
});

function openAddress() {
    $("#addressPopupModal").modal('show');
}

function closeAddressModal() {
    $("#addressPopupModal").modal('hide');
}

function closeModal() {
    $('#memberModal').html('');
    $("#memberModal").modal('hide');
}

function loadFileImage(event) {
    const file = event.target.files[0];
    const fileType = file['type'];
    const validImageTypes = ['image/gif', 'image/jpeg', 'image/png', 'image / jpg', 'image/jfif'];
    if (validImageTypes.includes(fileType)) {
        // invalid file type code goes here.
        if (event.target.files.length > 0) {
            var image = document.getElementById('memberProfile');
            image.src = URL.createObjectURL(event.target.files[0]);
        }
        else {
            $("#memberProfile").attr("src", defaultPropertyImageURL);
        }
    }
    else {
        notify("error", "Error", "File Not Supported");
    }

   
};

function clearProfile() {
    $("#member_OldFileName").val("");
    $("#memberProfileFileBrowser").val("");
    $("#memberProfile").removeAttr("src");
    $("#memberProfile").attr("src", "/media/svg/avatars/user.svg");
}

function submitModal() {
    if ($("#frmMember").valid()) {
        var form1 = $("#frmMember")[0];
        let data = new FormData(form1);
        data.append("ProfileImageFile", $('#memberProfileFileBrowser')[0].files[0])

        var newjsonobj = [].reduce.call(document.forms['frmMember'].elements, (a, b) => (a[b.name] = b.value, a), {});
        delete newjsonobj.jsonOldData;
        var json = $("#frmMember").serialize(); //JSON.stringify(newjsonobj, 0, 4);
        var jsObject = JSON.stringify(json);
        //BindSkeleton('line', $("#skel").parent());
        $.ajax({
            type: "POST",
            url: `${getBaseURL()}/Member/MemberAddEdit`,
            enctype: 'multipart/form-data',
            processData: false,
            contentType: false,
            cache: false,
            data: data,
            headers: {
                'Authorization': 'Bearer ' + getToken()
            },
            beforeSend: function () {
                showSwitchDashboardSpinner("#btn_member_save");
            },
            success: function (res) {
                //RemoveSkeleton($("#memberListTable").parent());
                if (res.statusCode === 401) {
                    UnAuthorized();
                }
                else if (res.success) {
                    var OperationType_Term = "";
                    if ($("#member_MemberID").val() != "") {
                        OperationType_Term = 'UPDATE';
                    }
                    else {
                        OperationType_Term = 'INSERT';
                    }
                    let actionData = {
                        CompanyID: getEncryptedCompanyID(),
                        PropertyID: gePropertyID(),
                        AssociationID: res.data,
                        UserID: getUserID(),
                        PageURL: window.location.href,
                        AssociationType_Term: 'MEMBER',
                        OperationType_Term: OperationType_Term,
                        EntityName: 'res_member',
                        APIName: `${getBaseURL()}/Member/MemberAddEdit`,
                        MethodName: 'res_Reservation_Insert_Update',
                        NewJSON: jsObject,
                        Narration: 'Member is ' + OperationType_Term
                    }
                    actionLog(actionData);

                    if (res.data.length !== 0) {
                        hideSpinner("#btn_member_save");
                        if (window.location.pathname.toUpperCase() === "/FRONTDESK/RESERVATION/DETAILS") {
                            var DefaultSearchValues = $("#tblSearchMember_filter input[aria-controls='tblSearchMember']").val();

                            BindMemberList(DefaultSearchValues, {
                                MemberID: "",
                                MemberType_Term: "",
                                Nationality_Term: "",
                                Gender_Term: "",
                                Status_Term: "",
                                MobileNo: "",
                                MobileNo2: "",
                                EMail: ""
                            });
                            $('#memberModal').html('');
                                $("#memberModal").modal('hide');
                                window.location.reload();
                        }
                        else if (window.location.pathname.toUpperCase() === "/FRONTDESK/MEMBER/LIST") {
                            Swal.fire({
                                icon: 'success',
                                title: "Member saved successfully",
                                html: '<button class="btn cstm-primary" onclick=fnMemberAction("' + res.data + '","New")>New</button><button class="btn cstm-primary" onclick=fnMemberAction("' + res.data + '","Edit")>Edit</button><button class="btn cstm-primary" onclick=fnMemberAction("' + res.data + '","Close")>Close</button>',
                                type: "warning",
                                showConfirmButton: false,
                                showCancelButton: false,
                                allowOutsideClick: true,
                                allowEscapeKey: false
                            });
                        }
                        else if (window.location.pathname.toUpperCase() === "/FRONTDESK/FOLIO/VIEWFOLIO") {
                            notify("success", "Success", res.message);
                            var DisplayName = $('#member_Title').val() + ' ' + $('#member_FirstName').val() + ' ' + $('#member_LastName').val()
                            $("#folioName").text(DisplayName);
                            $('#memberModal').html('');
                            $("#memberModal").modal('hide');
                            GetFolioDetail();
                        }
                        else if (window.location.pathname.toUpperCase() === "/FRONTDESK/CHECKIN/GRCFORM") {
                            notify("success", "Success", res.message);
                            $('#memberModal').html('');
                            $("#memberModal").modal('hide');
                            $('#grcFormListTable').DataTable().clear().destroy();
                            checkInGuestList();
                        }
                    }
                }
                else {
                    if (res.statusValueCode != 1) {
                        errorMeassgaeAlert($("#member_MemberID").val(), res.message);
                    } else {
                        notify("error", "Error", res.message);
                        hideSpinner("#btn_member_save");
                        //RemoveSkeleton($("#memberListTable").parent());
                    }
                }

            },
            error: function (err) {
                //RemoveSkeleton($("#memberListTable").parent());
                notify("error", "Error", err.message);
                hideSpinner("#btn_member_save");
            }
        });
    }
}

function errorMeassgaeAlert(memberId, message) {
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
            if (memberId == "") {
                openEditModal(memberId, true)
            }
            else {
                openEditModal(memberId, false)
            }
        }
        else {
            $('#memberModal').html('');
            $("#memberModal").modal('hide');
            RemoveSkeleton($("#memberListTable").parent());
            $('#memberListTable').DataTable().clear().destroy();
            fnMemberSearch();
        }
    });
}

function fnMemberAction(id, action) {
    if (action.toUpperCase() === "NEW") {
        openEditModal(id, true);
        swal.close()
    }
    else if (action.toUpperCase() === "EDIT") {
        openEditModal(id, false);
        swal.close()
    }
    else if (action.toUpperCase() === "CLOSE") {
        closeModal();
        swal.close()
        $('#memberListTable').DataTable().clear().destroy();
        fnMemberSearch();
    }
}

function openEditModal(id, isNew) {
    //BindSkeleton('line', $("#memberListTable").parent());
    let data = {
        'CompanyId': getEncryptedCompanyID(),
        'MemberId': id,
        'isNew': isNew
    };
    $.ajax({
        type: "POST",
        url: '/frontdesk/member/MemberAddUpdate',
        data: data,
        success: function (data) {
            $('#memberModal').html(data);
            $("#memberModal").modal('show');
            $("#frmMember").removeData('validator');
            $("#frmMember").removeData('unobtrusiveValidation');
            $.validator.unobtrusive.parse("#frmMember");
            if (isNew == true) {
                $("#Edit").addClass('hide');
                $("#Add").removeClass('hide');
                $("#ShowMenu").addClass('hide');
            }
            else {
                $("#Add").addClass('hide');
                $("#Edit").removeClass('hide');
                $("#ShowMenu").removeClass('hide');

            }
            //RemoveSkeleton($("#skel").parent());
        },
        error: function () {
            //RemoveSkeleton($("#skel").parent());
            notify("error", "Error", "Content Load Fail");
        }
    });
}


//Like Dislike Model
function openLikeDislikeModal(MemberId) {
    let data = {
        'CompanyID': getEncryptedCompanyID(),
        'PropertyID': gePropertyID(),
        'MemberId': MemberId,
    };
    $.ajax({
        type: "POST",
        url: '/frontdesk/member/LikeDisLike',
        data: data,
        success: function (data) {
            $('#likeDislikeModal').html(data);
            $("#likeDislikeModal").modal('show');
            LikeDislikeList(MemberId);
        },
        error: function () {
            notify("error", "Error", "Content Load Fail");
        }
    });
}

function closeLikeDislikeModal() {
    $("#likeDislikeModal").modal('hide');
}

function saveLikeDislikeModal() {
    var selectOption = $("#LikeDislikeOption").val();
    if (selectOption == "Likes") {
        $("#IsLikes").val(true);
        $("#IsDisLikes").val(false);
    }
    else if (selectOption == "DisLikes") {
        $("#IsLikes").val(false);
        $("#IsDisLikes").val(true);
    }
    let data = $("#frmlikeDislike").serialize();
    let likeDislikeID = $("#LikeDislikeID").val();
    if ($("#LikeDislikeOption").val() && $("#Comment").val()) {
        if (likeDislikeID == null || likeDislikeID == '') {
            $.ajax({
                type: "POST",
                url: `${getBaseURL()}/Member/InsertLikeDislike`,
                contentType: 'application/x-www-form-urlencoded; charset=UTF-8',
                data: data,
                headers: {
                    'Authorization': 'Bearer ' + getToken()
                },
                beforeSend: function () {
                    showSwitchDashboardSpinner("#btn_member_likedislike_save");
                },
                success: function (res) {
                    if (res.statusCode === 401) {
                        UnAuthorized();
                    }
                    else if (res.success) {
                        if (res.data != null) {
                            let actionData = {
                                CompanyID: getEncryptedCompanyID(),
                                PropertyID: gePropertyID(),
                                AssociationID: res.data,
                                UserID: getUserID(),
                                PageURL: window.location.href,
                                AssociationType_Term: 'MEMBER',
                                OperationType_Term: 'INSERT',
                                EntityName: 'res_resmemberlikesanddislikes',
                                APIName: `${getBaseURL()}/Member/InsertLikeDislike`,
                                MethodName: 'res_resmemberlikesanddislikes_Insert',
                                NewJSON: JSON.stringify(data),
                                Narration: $('#displayName').text() + ' ' + selectOption + ' is Inserted'
                            }
                            actionLog(actionData);

                            hideSpinner("#btn_member_likedislike_save");
                            $("#LikeDislikeOption").val("");
                            $("#Comment").val("");
                            notify("success", "Success", res.message);
                            $('#likeDislikeListTable').DataTable().clear().destroy();
                            LikeDislikeList($("#MemberID").val());
                        }
                    }
                    else {
                        notify("error", "Error", res.message);
                        hideSpinner("#btn_member_likedislike_save");
                    }
                },
                error: function (err) {
                    notify("error", "Error", err.message);
                    hideSpinner("#btn_member_likedislike_save");
                }
            });
        }
    }
    else {
        notify("error", "Error", 'Please select option and enter comment');
    }
}

function LikeDislikeList(MemberId) {
    BindSkeleton('line', $("#likeDislikeListTable").parent());
    let data = {
        CompanyID: getEncryptedCompanyID(),
        PropertyID: gePropertyID(),
        MemberID: MemberId,
        PageNum: 1,
        PageSize: 1000
    }
    $.ajax({
        type: "POST",
        data: JSON.stringify(data),
        url: `${getBaseURL()}/Member/LikeDislikeList`,
        contentType: "application/json;charset=utf-8",
        dataType: "json",
        headers: {
            'Authorization': 'Bearer ' + getToken()
        },
        success: function (data) {
            if (data.statusCode == 401) {
                UnAuthorized();
            }
            else if (data.success) {
                RemoveSkeleton($("#likeDislikeListTable").parent());
                if (data != null && data.data.length > 0) {

                    $('#likeDislikeListTable').show();
                    $('#frmlikeDislike #norecoadpage').addClass('hide');

                    var dataArray = [];
                    for (key in data.data) {
                        var ActionToAppend = "";
                        var ActionToAppend1 = "";
                        ActionToAppend += '<a class="btn table-btns table-delete-button" id="itemObject_' + key + '" data-itemObject=' + JSON.stringify(data.data[key]) + ' onclick="DeleteLikeDisLike(event,\'' + data.data[key].LikeDislikeID + '\',\'' + data.data[key].UpdateLog + '\',\'' + data.data[key].Comment + '\',\'' + key + '\')"></a> ';
                        ActionToAppend1 += '<a class="btn table-btns table-delete-button" id="itemObject_' + key + '" data-itemObject=' + JSON.stringify(data.data[key]) + ' onclick="DeleteLikeDisLike(event,\'' + data.data[key].LikeDislikeID1 + '\',\'' + data.data[key].UpdateLog1 + '\',\'' + data.data[key].Comment1 + '\',\'' + key + '\')"></a> ';
                        dataArray.push({ "Likes": data.data[key].IsLikes == 1 ? data.data[key].Comment : "", "Action": data.data[key].IsLikes == 1 ? ActionToAppend : "", "DisLikes": data.data[key].IsDisLikes1 == 1 ? data.data[key].Comment1 : "", "Action1": data.data[key].IsDisLikes1 == 1 ? ActionToAppend1 : "" });

                    }
                    $('#likeDislikeListTable').DataTable({
                        data: dataArray,
                        paging: false,
                        searching: false,
                        ordering: false,
                        sortable: false,
                        info: false,
                        columns: [
                            {
                                "data": "Likes"
                            },
                            {
                                "data": "Action",
                                className: "text-align-center",
                                orderable: false
                            },
                            { "data": "DisLikes" },
                            {
                                "data": "Action1",
                                className: "text-align-center",
                                orderable: false
                            }
                        ],
                        retrieve: true,
                    });
                }
                else {
                    $('#likeDislikeListTable').hide();
                    $('#frmlikeDislike #norecoadpage').removeClass('hide');
                }

            }
            else {
                $('#likeDislikeListTable').hide();
                $('#frmlikeDislike #norecoadpage').removeClass('hide');
            }
        },
        error: function (response) {
            notify("error", "Error", response.message);
            RemoveSkeleton($("#likeDislikeListTable").parent());
        }
    });
}

function DeleteLikeDisLike(e, likeDislikeId, updateLog, comment, rowID) {
    let item = $("#itemObject_" + rowID).data("itemobject");
    e.preventDefault();
    Swal.fire({
        title: "<strong> Confirm ?  </strong>",
        icon: "question",
        html:
            "Are you sure want to delete  <b>" + comment + "</b> ?",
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
            if (likeDislikeId != null && likeDislikeId != undefined && likeDislikeId != "") {
                $.ajax({
                    type: "GET",
                    url: `${getBaseURL()}/Member/LikeDislikeDelete?${$.param({ "likeDislikeId": likeDislikeId, "updateLog": updateLog })}`,
                    contentType: "application/json;charset=utf-8",
                    dataType: "json",
                    cache: false,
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
                                    AssociationID: likeDislikeId,
                                    UserID: getUserID(),
                                    PageURL: window.location.href,
                                    AssociationType_Term: 'LIKEDISLIKE',
                                    OperationType_Term: 'DELETE',
                                    EntityName: 'res_resmemberlikesanddislikes',
                                    APIName: `${getBaseURL()}/Member/LikeDislikeDelete`,
                                    MethodName: 'res_resmemberlikesanddislikes_Delete',
                                    OldJSON: JSON.stringify(item),
                                    Narration: 'Like-Dislikes ' + comment + 'is Deleted'
                                }
                                actionLog(actionLogData);

                                $('#likeDislikeListTable').DataTable().clear().destroy();
                                LikeDislikeList($("#MemberID").val());
                            }
                            else {
                                //hideLoader();
                                RemoveSkeleton($("#likeDislikeListTable").parent());
                                notify("error", "Error", res.message);
                            }
                        }

                    },
                    error: function (err) {
                        RemoveSkeleton($("#likeDislikeListTable").parent());
                        notify("error", "Error", err.responseText);
                    }
                });
            }
        }
    });
}

// Bank Detail
function openBankDetailModal(MemberId) {
    let data = {
        'CompanyID': getEncryptedCompanyID(),
        'MemberId': MemberId,
    };
    $.ajax({
        type: "POST",
        url: '/frontdesk/member/MemberBankDetail',
        data: data,
        success: function (data) {
            $('#modalMemberBankDetails').html(data);
            $("#modalMemberBankDetails").modal('show');
        },
        error: function () {
            notify("error", "Error", "Content Load Fail");
        }
    });
}

function closeBankDetailModal() {
    $("#modalMemberBankDetails").modal('hide');
}

function fnCallSaveMemberBankDetails() {
    if ($("#MemberID").val() !== "") {
        var data = {
            MemBankDetailID: $("#MemBankDetailID").val(),
            MemberID: $("#MemberID").val(),
            ACHolderName: $("#ACHolderName").val(),
            ACBankName: $("#ACBankName").val(),
            ACBranchName: $("#ACBranchName").val(),
            ACNo: $("#ACNo").val(),
            ACIFSCCode: $("#ACIFSCCode").val(),
            IsActive: true,
            UpdateLog: $("#UpdateLog").val(),
        }
        fnSaveMemberBankDetails(data);
    }
}

function fnSaveMemberBankDetails(data) {
    if (data.MemberID !== "") {
        if (data.ACBankName !== "" && data.ACBranchName !== "" && data.ACHolderName !== "" && data.ACIFSCCode !== "" && data.ACNo !== "") {
            $.ajax({
                type: "POST",
                url: `${getBaseURL()}/MemBankDetail/AddEdit`,
                dataType: 'json',
                contentType: 'application/x-www-form-urlencoded; charset=UTF-8',
                data: data,
                headers: {
                    'Authorization': 'Bearer ' + getToken()
                },
                beforeSend: function () {
                    showSwitchDashboardSpinner("#btn_member_bank_save");
                },
                success: function (res) {
                    if (data.statusCode === 401) {
                        UnAuthorized();
                    }
                    else if (res.success) {
                        if (res.data != null) {
                            if ($("#MemBankDetailID").val() != "") {
                                let actionData = {
                                    CompanyID: getEncryptedCompanyID(),
                                    PropertyID: gePropertyID(),
                                    AssociationID: $("#MemBankDetailID").val(),
                                    UserID: getUserID(),
                                    PageURL: window.location.href,
                                    AssociationType_Term: 'BANK DETAIL',
                                    OperationType_Term: 'UPDATE',
                                    EntityName: 'res_memberbankdetails',
                                    APIName: `${getBaseURL()}/MemBankDetail/AddEdit`,
                                    MethodName: 'res_memberbankdetails_Update',
                                    NewJSON: JSON.stringify(data),
                                    Narration: $('#displayName').text() + ' Bank Detail is Inserted'
                                }
                                actionLog(actionData);
                            }
                            else {
                                let actionData = {
                                    CompanyID: getEncryptedCompanyID(),
                                    PropertyID: gePropertyID(),
                                    AssociationID: res.data.memBankDetailID,
                                    UserID: getUserID(),
                                    PageURL: window.location.href,
                                    AssociationType_Term: 'BANK DETAIL',
                                    OperationType_Term: 'UPDATE',
                                    EntityName: 'res_memberbankdetails',
                                    APIName: `${getBaseURL()}/MemBankDetail/AddEdit`,
                                    MethodName: 'res_memberbankdetails_Insert',
                                    NewJSON: JSON.stringify(data),
                                    Narration: $('#displayName').text() + ' Bank Detail is Updated'
                                }
                                actionLog(actionData);
                            }

                            hideSpinner("#btn_member_bank_save");
                            notify("success", "Success", res.message);
                            closeBankDetailModal();
                            $("#MemBankDetailID").val(res.data.memBankDetailID);
                            $("#MemberID").val(res.data.memberID);
                        }
                    }
                    else {
                        notify("error", "Error", res.message);
                        hideSpinner("#btn_member_bank_save");
                    }
                },
                error: function (err) {
                    notify("error", "Error", err.message);
                    hideSpinner("#btn_member_bank_save");
                }
            });
        }
        else {
            notify("error", "Error", "Please enter bank detail");
        }
    }
}

// Document Model
function openDocumentModal(MemberId) {
    let data = {
        'CompanyID': getEncryptedCompanyID(),
        'MemberId': MemberId,
    };
    $.ajax({
        type: "POST",
        url: '/frontdesk/member/MemberDocumentUpload',
        data: data,
        success: function (data) {
            $('#memberDocumentModal').html(data);
            $("#memberDocumentModal").modal('show');
        },
        error: function () {
            notify("error", "Error", "Content Load Fail");
        }
    });
}

function closeDocumentModal() {
    $("#memberDocumentModal").modal('hide');
}

function saveDocumentModal() {
    var form2 = $("#frmDocumentModel")[0];
    let data = new FormData(form2);

    var newjsonobj = [].reduce.call(document.forms['frmDocumentModel'].elements, (a, b) => (a[b.name] = b.value, a), {});
    delete newjsonobj.jsonOldData;
    var json = $("#frmDocumentModel").serializeArray(); //JSON.stringify(newjsonobj, 0, 4);
    var jsObject = JSON.stringify(objectifyForm(json));
    if (($('#DocumentNo_0').val() != '' && $("#hideadhar_0").attr("src") != '') || ($('#DocumentNo_1').val() != '' && $("#hideadhar_1").attr("src") != '') || ($('#DocumentNo_2').val() != '' && $("#hideadhar_2").attr("src") != '')) {
        $.ajax({
            type: "POST",
            url: `${getBaseURL()}/Member/MemberUpsertDocument`,
            enctype: 'multipart/form-data',
            processData: false,
            contentType: false,
            cache: false,
            data: data,
            headers: {
                'Authorization': 'Bearer ' + getToken()
            },
            beforeSend: function () {
                showSwitchDashboardSpinner("#btn_member_doc_save");
            },
            success: function (res) {
                if (res.statusCode === 401) {
                    UnAuthorized();
                }
                else if (res.success) {
                    if (res.data != null) {
                        hideSpinner("#btn_member_doc_save");
                        notify("success", "Success", res.message);

                        if ($("#z0__DocumentID").val() == "" && $("#z1__DocumentID").val() == "" && $("#z2__DocumentID").val() == "") {
                            let actionData = {
                                CompanyID: getEncryptedCompanyID(),
                                PropertyID: gePropertyID(),
                                AssociationID: res.data,
                                UserID: getUserID(),
                                PageURL: window.location.href,
                                AssociationType_Term: 'MEMBER DOCUMENT',
                                OperationType_Term: "INSERT",
                                EntityName: 'mst_documents',
                                APIName: `${getBaseURL()}/Member/MemberUpsertDocument`,
                                MethodName: 'mst_Documents_Insert',
                                NewJSON: jsObject,
                                Narration: 'Docuemnt is Inserted'
                            }
                            actionLog(actionData);
                        }
                        else {
                            let actionData = {
                                CompanyID: getEncryptedCompanyID(),
                                PropertyID: gePropertyID(),
                                AssociationID: res.data,
                                UserID: getUserID(),
                                PageURL: window.location.href,
                                AssociationType_Term: 'MEMBER DOCUMENT',
                                OperationType_Term: "UPDATE",
                                EntityName: 'mst_documents',
                                APIName: `${getBaseURL()}/Member/MemberUpsertDocument`,
                                MethodName: 'mst_Documents_Update',
                                NewJSON: jsObject,
                                Narration: 'Docuemnt is Updated'
                            }
                            actionLog(actionData);
                        }


                        closeDocumentModal();
                    }
                }
                else {
                    if (res.data == null) {
                        notify("error", "Error", "Please Enter No and Upload Document");
                    }
                    else {
                        notify("error", "Error", res.message);
                        hideSpinner("#btn_member_doc_save");
                    }
                }
            },
            error: function (err) {
                notify("error", "Error", err.message);
                hideSpinner("#btn_member_doc_save");
            }
        });
    }
    else {
        notify("error", "Error", "Please Enter No and Upload Document");
    }

}

function uploadDocument(iterationNo) {
    $("#FileName_" + iterationNo).click();
}

function documentUpload(iterationNo,event) {
    const file = event.target.files[0];
    const fileType = file['type'];
    const validImageTypes = ['image/jpeg', 'image/png', 'image / jpg'];
    if (validImageTypes.includes(fileType)) {
        // invalid file type code goes here.
        if (iterationNo == 0) {
            $("#hideadhar_" + iterationNo).attr("src", "/media/local-images/adhar-card-sample-img.png");
            $("#hideadhar_" + iterationNo).addClass("adhar-card-img");
        }
        else if (iterationNo == 1) {
            $("#hideadhar_" + iterationNo).attr("src", "/media/local-images/driving-license.png");
            $("#hideadhar_" + iterationNo).addClass("adhar-card-img");
        }
        else if (iterationNo == 2) {
            $("#hideadhar_" + iterationNo).attr("src", "/media/local-images/employment-card.png");
            $("#hideadhar_" + iterationNo).addClass("adhar-card-img");
        }
    }
    else {
        notify("error", "Error", "File Not Supported");
        if (iterationNo == 0) {
            $("#FileName_0").val("");
            $("#DocumentNo_0").val("");
            $("#hideadhar_0").attr("src", "/media/local-images/icons/plus-grey-icon.svg");
            $("#hideadhar_0").removeClass("adhar-card-img");
            $("#action-menu0").addClass("hide");
            $("#isDelete0").val(true);
        }
        else if (iterationNo == 1) {
            $("#FileName_1").val("");
            $("#DocumentNo_1").val("");
            $("#hideadhar_1").attr("src", "/media/local-images/icons/plus-grey-icon.svg");
            $("#hideadhar_1").removeClass("adhar-card-img");
            $("#action-menu1").addClass("hide");
            $("#isDelete1").val(true);
        }
        else if (iterationNo == 2) {
            $("#FileName_2").val("");
            $("#DocumentNo_2").val("");
            $("#hideadhar_2").attr("src", "/media/local-images/icons/plus-grey-icon.svg");
            $("#hideadhar_2").removeClass("adhar-card-img");
            $("#action-menu2").addClass("hide");
            $("#isDelete2").val(true);
        }
    }

}

function deleteMemberDocument(documentId, fileName, associattionId, documentTitle) {
    if (documentTitle == "Aadhar Card") {
        $("#DocumentNo_0").val("");
        $("#hideadhar_0").attr("src", "/media/local-images/icons/plus-grey-icon.svg");
        $("#hideadhar_0").removeClass("adhar-card-img");
        $("#action-menu0").addClass("hide");
        $("#isDelete0").val(true);
    }
    else if (documentTitle == "Driving License") {
        $("#DocumentNo_1").val("");
        $("#hideadhar_1").attr("src", "/media/local-images/icons/plus-grey-icon.svg");
        $("#hideadhar_1").removeClass("adhar-card-img");
        $("#action-menu1").addClass("hide");
        $("#isDelete1").val(true);
    }
    else if (documentTitle == "Employment Card") {
        $("#DocumentNo_2").val("");
        $("#hideadhar_2").attr("src", "/media/local-images/icons/plus-grey-icon.svg");
        $("#hideadhar_2").removeClass("adhar-card-img");
        $("#action-menu2").addClass("hide");
        $("#isDelete2").val(true);
    }
}

// Complain Model
function openComplainModal(MemberId) {

    let data = {
        'CompanyID': getEncryptedCompanyID(),
        'MemberId': MemberId,
    };
    $.ajax({
        type: "POST",
        url: '/frontdesk/member/MemberComplain',
        data: data,
        success: function (data) {
            $('#memberComplainModal').html(data);
            $("#memberComplainModal").modal('show');

            $('.datepicker').datepicker({
                format: `${getDateFormat()}`,
                todayHighlight: true,
                weekStart: 0,
                autoclose: true,
                multidate: false,
            });

            var AssignOn = new Date();
            AssignOn = new Date(AssignOn.getFullYear(), AssignOn.getMonth(), AssignOn.getDate());
            $("#AssignOn").datepicker("update", AssignOn)

            ComplainList(MemberId);
        },
        error: function () {
            notify("error", "Error", "Content Load Fail");
        }
    });
}

function closeComplainModal() {
    $("#memberComplainModal").modal('hide');
}

function saveComplainModal() {
    let data = $("#frmMemberComplain").serialize();
    let complainID = $("#ComplainID").val();
    if ($("#ServiceType_Term").val() && $("#Title").val() && $("#AssignOn").val()) {
        if (complainID == null || complainID == '') {
            $.ajax({
                type: "POST",
                url: `${getBaseURL()}/Member/InsertComplain`,
                contentType: 'application/x-www-form-urlencoded; charset=UTF-8',
                data: data,
                headers: {
                    'Authorization': 'Bearer ' + getToken()
                },
                beforeSend: function () {
                    showSwitchDashboardSpinner("#btn_member_complain_save");
                },
                success: function (res) {
                    if (res.statusCode === 401) {
                        UnAuthorized();
                    }
                    else if (res.success) {
                        if (res.data != null) {
                            let actionData = {
                                CompanyID: getEncryptedCompanyID(),
                                PropertyID: gePropertyID(),
                                AssociationID: res.data,
                                UserID: getUserID(),
                                PageURL: window.location.href,
                                AssociationType_Term: 'MEMBER COMPLAIN',
                                OperationType_Term: 'INSERT',
                                EntityName: 'res_resmemberlikesanddislikes',
                                APIName: `${getBaseURL()}/Member/InsertComplain`,
                                MethodName: 'res_resmemberlikesanddislikes_Insert',
                                NewJSON: JSON.stringify(data),
                                Narration: $('#displayName').text() + ' complain is Inserted'
                            }
                            actionLog(actionData);

                            hideSpinner("#btn_member_complain_save");

                            $("#ServiceType_Term").val("");
                            $("#Title").val("");
                            $("#Complain").val("");
                            $("#AssignOn").val("");
                            notify("success", "Success", res.message);
                            $('#complainTable').DataTable().clear().destroy();
                            ComplainList($("#MemberID").val());


                        }
                    }
                    else {
                        notify("error", "Error", res.message);
                        hideSpinner("#btn_member_complain_save");
                    }
                },
                error: function (err) {
                    notify("error", "Error", err.message);
                    hideSpinner("#btn_member_complain_save");
                }
            });
        }
    }
    else {
        notify("error", "Error", 'Please enter value');
    }
}

function ComplainList(MemberId) {
    BindSkeleton('line', $("#complainTable").parent());
    let data = {
        CompanyID: getEncryptedCompanyID(),
        PropertyID: gePropertyID(),
        MemberID: MemberId,
        PageNum: 1,
        PageSize: 1000
    }
    $.ajax({
        type: "POST",
        data: JSON.stringify(data),
        url: `${getBaseURL()}/Member/ComplainList`,
        contentType: "application/json;charset=utf-8",
        dataType: "json",
        headers: {
            'Authorization': 'Bearer ' + getToken()
        },
        success: function (data) {

            if (data.statusCode == 401) {
                UnAuthorized();
            }
            else if (data.success) {
                RemoveSkeleton($("#complainTable").parent());
                if (data != null && data.data.length > 0) {

                    $('#complainTable').show();
                    $('#frmMemberComplain #norecoadpage').addClass('hide');

                    var dataArray = [];
                    for (key in data.data) {
                        var ActionToAppend = "";
                        var date = "";

                        if (data.data[key].AssignOn != null) {
                            date = $.fn.datepicker.DPGlobal.formatDate(new Date(data.data[key].AssignOn.split("T")[0]), getDateFormat(), "en");
                        }

                        ActionToAppend += '<a class="btn table-btns table-delete-button" id="itemObject_' + key + '" data-itemObject=' + JSON.stringify(data.data[key]) + ' onclick="DeleteComplain(event,\'' + data.data[key].ComplainID + '\',\'' + data.data[key].UpdateLog + '\',\'' + data.data[key].ServiceType_Term + '\',\'' + key + '\')"></a> ';
                        dataArray.push({
                            "ServiceType_Term": data.data[key].ServiceType_Term,
                            "Title": data.data[key].Title,
                            "AssignOn": date,
                            "Action": ActionToAppend
                        });

                    }
                    $('#complainTable').DataTable({
                        data: dataArray,
                        paging: false,
                        searching: false,
                        ordering: false,
                        sortable: false,
                        info: false,
                        columns: [
                            {
                                "data": "ServiceType_Term"
                            },
                            {
                                "data": "Title"
                            },
                            {
                                "data": "AssignOn",
                            },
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
                    $('#complainTable').hide();
                    $('#frmMemberComplain #norecoadpage').removeClass('hide');
                }

            }
            else {
                $('#complainTable').hide();
                $('#frmMemberComplain #norecoadpage').removeClass('hide');
            }
        },
        error: function (response) {
            notify("error", "Error", response.message);
            RemoveSkeleton($("#complainTable").parent());
        }
    });
}

function DeleteComplain(e, complainId, updateLog, serviceType_Term, rowID) {
    let item = $("#itemObject_" + rowID).data("itemobject");
    e.preventDefault();
    Swal.fire({
        title: "<strong> Confirm ?  </strong>",
        icon: "question",
        html:
            "Are you sure want to delete  <b>" + serviceType_Term + "</b> ?",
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
            if (complainId != null && complainId != undefined && complainId != "") {
                $.ajax({
                    type: "GET",
                    url: `${getBaseURL()}/Member/ComplainDelete?${$.param({ "complainId": complainId, "updateLog": updateLog })}`,
                    contentType: "application/json;charset=utf-8",
                    dataType: "json",
                    cache: false,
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
                                    AssociationID: complainId,
                                    UserID: getUserID(),
                                    PageURL: window.location.href,
                                    AssociationType_Term: 'MEMBER COMPLAIN',
                                    OperationType_Term: 'DELETE',
                                    EntityName: 'res_resmembercomplain',
                                    APIName: `${getBaseURL()}/Member/ComplainDelete`,
                                    MethodName: 'res_resmembercomplain_Delete',
                                    OldJSON: JSON.stringify(item),
                                    Narration: $('#displayName').text() + serviceType_Term + 'Complain is Deleted'
                                }
                                actionLog(actionLogData);

                                $('#complainTable').DataTable().clear().destroy();
                                ComplainList($("#MemberID").val());
                            }
                            else {
                                RemoveSkeleton($("#complainTable").parent());
                                notify("error", "Error", res.message);
                            }
                        }

                    },
                    error: function (err) {
                        RemoveSkeleton($("#complainTable").parent());
                        notify("error", "Error", err.responseText);
                    }
                });
            }
        }
    });
}

// Comment Model
function openCommentModal(MemberId) {
    let data = {
        'CompanyID': getEncryptedCompanyID(),
        'MemberId': MemberId
    };
    $.ajax({
        type: "POST",
        url: '/frontdesk/member/MemberComment',
        data: data,
        success: function (data) {
            $('#memberCommentModal').html(data);
            $("#memberCommentModal").modal('show');
        },
        error: function () {
            notify("error", "Error", "Content Load Fail");
        }
    });
}

function closeCommentModal() {
    $("#memberCommentModal").modal('hide');
}

function saveCommentModal() {
    let data = $("#frmMemberComments").serialize();
    if ($("#ReservationID").val() !== "") {
        $.ajax({
            type: "POST",
            url: `${getBaseURL()}/Member/UpsertComment`,
            contentType: 'application/x-www-form-urlencoded; charset=UTF-8',
            data: data,
            headers: {
                'Authorization': 'Bearer ' + getToken()
            },
            beforeSend: function () {
                showSwitchDashboardSpinner("#btn_member_comment_save");
            },
            success: function (res) {
                if (res.statusCode === 401) {
                    UnAuthorized();
                }
                else if (res.success) {
                    if (res.data != null) {
                        let actionData = {
                            CompanyID: getEncryptedCompanyID(),
                            PropertyID: gePropertyID(),
                            AssociationID: res.data,
                            UserID: getUserID(),
                            PageURL: window.location.href,
                            AssociationType_Term: 'MEMBER COMMENT',
                            OperationType_Term: 'INSERT',
                            EntityName: 'res_reservationmembercomments',
                            APIName: `${getBaseURL()}/Member/UpsertComment`,
                            MethodName: 'res_reservationmembercomments_Insert',
                            NewJSON: JSON.stringify(data),
                            Narration: $('#displayName').text() + ' comment is Inserted'
                        }
                        actionLog(actionData);
                        hideSpinner("#btn_member_comment_save");

                        notify("success", "Success", res.message);
                        closeCommentModal();


                    }
                }
                else {
                    notify("error", "Error", res.message);
                    hideSpinner("#btn_member_comment_save");

                }
            },
            error: function (err) {
                notify("error", "Error", err.message);
                hideSpinner("#btn_member_comment_save");

            }
        });
    }
    else {
        notify("error", "Error", 'Please select option.');
    }
}


// Preferences Model
function openPreferencesModal(MemberId) {
    let data = {
        'CompanyID': getEncryptedCompanyID(),
        'PropertyID': gePropertyID(),
        'MemberId': MemberId,
    };
    $.ajax({
        type: "POST",
        url: '/frontdesk/member/MemberPreferences',
        data: data,
        success: function (data) {
            $('#memberPreferencesModal').html(data);
            $("#memberPreferencesModal").modal('show');
            PreferencesList(MemberId);
        },
        error: function () {
            notify("error", "Error", "Content Load Fail");
        }
    });
}

function closePreferencesModal() {
    $("#memberPreferencesModal").modal('hide');
}

function savePreferencesModal() {
    let data = $("#frmMemberPreferences").serialize();
    let preferenceID = $("#PreferenceID").val();
    if ($("#PreferenceDetail").val() && $("#Preference_Term").val()) {
        if (preferenceID == null || preferenceID == '') {
            $.ajax({
                type: "POST",
                url: `${getBaseURL()}/Member/InsertPreference`,
                contentType: 'application/x-www-form-urlencoded; charset=UTF-8',
                data: data,
                headers: {
                    'Authorization': 'Bearer ' + getToken()
                },
                beforeSend: function () {
                    showSwitchDashboardSpinner("#btn_member_preferences_save");
                },
                success: function (res) {
                    if (res.statusCode === 401) {
                        UnAuthorized();
                    }
                    else if (res.success) {
                        if (res.data != null) {
                            let actionData = {
                                CompanyID: getEncryptedCompanyID(),
                                PropertyID: gePropertyID(),
                                AssociationID: res.data,
                                UserID: getUserID(),
                                PageURL: window.location.href,
                                AssociationType_Term: 'MEMBER PREFERENCES',
                                OperationType_Term: 'INSERT',
                                EntityName: 'res_resmemberpreferences',
                                APIName: `${getBaseURL()}/Member/InsertPreference`,
                                MethodName: 'res_resmemberpreferences_Insert',
                                NewJSON: JSON.stringify(data),
                                Narration: $('#displayName').text() + ' ' + ' Preference is Inserted'
                            }
                            actionLog(actionData);
                            hideSpinner("#btn_member_preferences_save");

                            $("#Preference_Term").val("");
                            $("#PreferenceDetail").val("");
                            notify("success", "Success", res.message);
                            $('#preferencesTable').DataTable().clear().destroy();
                            PreferencesList($("#MemberID").val());
                        }
                    }
                    else {
                        notify("error", "Error", res.message);
                        hideSpinner("#btn_member_preferences_save");
                    }
                },
                error: function (err) {
                    notify("error", "Error", err.message);
                    hideSpinner("#btn_member_preferences_save");
                }
            });
        }
    }
    else {
        notify("error", "Error", 'Please select option and enter Detail');
    }
}

function PreferencesList(MemberId) {
    BindSkeleton('line', $("#preferencesTable").parent());
    let data = {
        CompanyID: getEncryptedCompanyID(),
        PropertyID: gePropertyID(),
        MemberID: MemberId,
        PageNum: 1,
        PageSize: 1000
    }
    $.ajax({
        type: "POST",
        data: JSON.stringify(data),
        url: `${getBaseURL()}/Member/PreferencesList`,
        contentType: "application/json;charset=utf-8",
        dataType: "json",
        headers: {
            'Authorization': 'Bearer ' + getToken()
        },
        success: function (data) {

            if (data.statusCode == 401) {
                UnAuthorized();
            }
            else if (data.success) {
                RemoveSkeleton($("#preferencesTable").parent());
                if (data != null && data.data.length > 0) {

                    $('#preferencesTable').show();
                    $('#frmMemberPreferences #norecoadpage').addClass('hide');

                    var dataArray = [];
                    for (key in data.data) {
                        var ActionToAppend = "";
                        ActionToAppend += '<a class="btn table-btns table-delete-button" id="itemObject_' + key + '" data-itemObject=' + JSON.stringify(data.data[key]) + ' onclick="DeletePreferences(event,\'' + data.data[key].PreferenceID + '\',\'' + data.data[key].UpdateLog + '\',\'' + data.data[key].Preference_Term + '\',\'' + key + '\')"></a> ';
                        dataArray.push({ "Preferences": data.data[key].Preference_Term, "Detail": data.data[key].PreferenceDetail, "Action": ActionToAppend });

                    }
                    $('#preferencesTable').DataTable({
                        data: dataArray,
                        paging: false,
                        searching: false,
                        ordering: false,
                        sortable: false,
                        info: false,
                        columns: [
                            {
                                "data": "Preferences"
                            },
                            {
                                "data": "Detail"
                            },
                            {
                                "data": "Action",
                                className: "text-align-right",
                                orderable: false
                            },
                        ],
                        retrieve: true,
                    });
                }
                else {
                    $('#preferencesTable').hide();
                    $('#frmMemberPreferences #norecoadpage').removeClass('hide');
                }

            }
            else {
                $('#preferencesTable').hide();
                $('#frmMemberPreferences #norecoadpage').removeClass('hide');
            }
        },
        error: function (response) {
            notify("error", "Error", response.message);
            RemoveSkeleton($("#preferencesTable").parent());
        }
    });
}

function DeletePreferences(e, preferenceID, updateLog, Preference_Term, rowID) {
    let item = $("#itemObject_" + rowID).data("itemobject");
    e.preventDefault();
    Swal.fire({
        title: "<strong> Confirm ?  </strong>",
        icon: "question",
        html:
            "Are you sure want to delete  <b>" + Preference_Term + "</b> Preferences ?",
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
            if (preferenceID != null && preferenceID != undefined && preferenceID != "") {
                $.ajax({
                    type: "GET",
                    url: `${getBaseURL()}/Member/PreferenceDelete?${$.param({ "preferenceID": preferenceID, "updateLog": updateLog })}`,
                    contentType: "application/json;charset=utf-8",
                    dataType: "json",
                    cache: false,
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
                                    AssociationID: preferenceID,
                                    UserID: getUserID(),
                                    PageURL: window.location.href,
                                    AssociationType_Term: 'MEMBER PREFERENCE',
                                    OperationType_Term: 'DELETE',
                                    EntityName: 'res_resmemberpreferences',
                                    APIName: `${getBaseURL()}/Member/PreferenceDelete`,
                                    MethodName: 'res_resmemberpreferences_Delete',
                                    OldJSON: JSON.stringify(item),
                                    Narration: 'Preference ' + Preference_Term + 'is Deleted'
                                }
                                actionLog(actionLogData);
                                $('#preferencesTable').DataTable().clear().destroy();
                                PreferencesList($("#MemberID").val());
                            }
                            else {
                                RemoveSkeleton($("#preferencesTable").parent());
                                notify("error", "Error", res.message);
                            }
                        }

                    },
                    error: function (err) {
                        RemoveSkeleton($("#preferencesTable").parent());
                        notify("error", "Error", err.responseText);
                    }
                });
            }
        }
    });
}

$("#member_MobileNo").keypress(function (e) {
    var a = [];
    var k = e.which;

    for (i = 48; i < 58; i++)
        a.push(i);

    if (!(a.indexOf(k) >= 0))
        e.preventDefault();
});