//<script src="https://cdnjs.cloudflare.com/ajax/libs/crypto-js/3.1.2/rollups/aes.js">
//var script = document.createElement('script');
//script.src = 'https://cdnjs.cloudflare.com/ajax/libs/crypto-js/3.1.2/rollups/aes.js';
//script.type = 'text/javascript';
//document.getElementsByTagName('head')[0].appendChild(script); 

var defaultUserImageURL = "/media/svg/avatars/user.svg";
var defaultCompanyImageURL = "/media/local-images/dashboard/default_company.png";
var defaultPropertyImageURL = "/media/local-images/dashboard/default_property.jpg";
var defaultItemImageURL = "/media/svg/avatars/user.svg";

var EncryptKey = "Locl@UserPassword";

var sessionModel = {
    access_Token: "token",
    companyID: "companyid",
    defaultPropertyID: "propertyid",
    eMail: "emailid",
    userID: "userid",
    displayUserName: "userdisplayname",
    expiresIn: null,
    roles: "roles",
    rolesName: "rolesName",
    counterID: "counterid",
    isCompanyAdmin: true,
    companyconfig: {
        companyID: "companyid",
        currency_Term: "currency_Term",
        dateFormat_Tern: "dateFormat_Tern",
        timeFormat_Term: "timeFormat_Term"
    }
}


function getBaseURL() {
    //$.getJSON(`${window.location.origin}"/appsettings.json`, function (data) {
    //    var items = [];
    //    $.each(data, function (key, val) {
    //        items.push("<li id='" + key + "'>" + val + "</li>");
    //    });
    //});
    return "http://loclpms-api.ap-south-1.elasticbeanstalk.com/api/v1";
}

/******************* encrypt decript function  *******************/


function encryptScript(plainText) {
    try {
        if (typeof plainText === "string")
            return CryptoJS.AES.encrypt(plainText.trim(), EncryptKey).toString();
        else if (typeof plainText === "boolean" || typeof plainText === "number") {
            return CryptoJS.AES.encrypt(plainText.toString(), EncryptKey).toString();
        } else {
            return CryptoJS.AES.encrypt(plainText, EncryptKey).toString();
        }
    } catch (Error) {
        console.log("plainText : " + plainText);
        console.log("encrypt() Error Message : " + Error.message);
    }
}

function decryptScript(cipherText) {
    try {
        return CryptoJS.AES.decrypt(cipherText.trim(), EncryptKey).toString(CryptoJS.enc.Utf8);

    } catch (Error) {
        console.log("cipherText : " + cipherText);
        console.log("decrypt() Error Message : " + Error.message);
    }
}

function encryptData(plainText) {
    if (plainText != null && plainText != undefined && plainText != "null") {
        return encryptScript(plainText);
    }
    return null;
}

function decryptData(cipherText) {
    if (cipherText != null && cipherText != undefined && cipherText != "null") {
        return decryptScript(cipherText);
    }
    return null;
}

/************* Implement  Get and Set Session ***************/
function setSession(sessionModel) {
    setToken(sessionModel.access_Token);
    setUserID(sessionModel.userID);        // set userid
    setCompanyID(sessionModel.companyID);     // set companyid
    setPropertyID(sessionModel.defaultPropertyID);    // set propertyid
    setUserEmail(sessionModel.eMail);     // set companyid
    setUserDisplayName(sessionModel.displayUserName);    // set propertyid
    setDateFormat(sessionModel.companyconfig.dateFormat_Tern); // set DateFormat
    setTimeFormat(sessionModel.companyconfig.timeFormat_Term); // set TimeFormat
    setCurrency(sessionModel.companyconfig.currency_Term); // set Currency 
    setRoles(sessionModel.roles);        // set roleids
    setCounterID(sessionModel.counterID);        // set counterID
    setUserTypeTerm(sessionModel.userType_Term);        // set userType_Term
    setUserCompanyAdmin(sessionModel.isCompanyAdmin);        // set User Company Admin
}


function getSession() {
    sessionModel.access_Token = getToken();
    sessionModel.companyID = getCompanyID();
    sessionModel.defaultPropertyID = getToken();
    sessionModel.eMail = getUserEmail();
    sessionModel.userID = getUserID();
    sessionModel.displayUserName = getUserDisplayName();
    sessionModel.displayUserName = getUserDisplayName();
    sessionModel.roles = getRoles();
    sessionModel.counterID = getCounterID();
    sessionModel.propertyName = getPropertyName();
    sessionModel.userType_Term = getUserTypeTerm();
    sessionModel.isCompanyAdmin = getUserCompanyAdmin();
    return sessionModel;
}

/*****************************************/
function setToken(token) {
    localStorage.setItem("token", token);
}

function getToken() {
    return localStorage.getItem("token");
}

function setPropertyName(displayName) {
    localStorage.setItem("propertyName", encryptData(displayName));
}

function getPropertyName() {
    return decryptData(localStorage.getItem("propertyName"));
}

function clearPropertyName() {
    localStorage.removeItem("propertyName");
}


/*****************************************/
function setRoles(roleids) {
    localStorage.setItem("roles", encryptData(roleids));
}

function getRoles() {
    return decryptData(localStorage.getItem("roles"));
}


/*****************************************/


/*****************************************/
function setUserTypeTerm(roleids) {
    localStorage.setItem("userTypeTerm", encryptData(roleids));
}

function setUserCompanyAdmin(isCompanyAdmin) {
    localStorage.setItem("isCompanyAdmin", encryptData(isCompanyAdmin));
}

function getUserCompanyAdmin() {
    return decryptData(localStorage.getItem("isCompanyAdmin"));
}

function getUserTypeTerm() {
    return decryptData(localStorage.getItem("userTypeTerm"));
}


/*****************************************/

function setUserID(userid) {
    localStorage.setItem("userid", encryptData(userid));
}

function getUserID() {
    return decryptData(localStorage.getItem("userid"));
}


/*****************************************/

function setCounterID(counterid) {
    localStorage.setItem("counterid", encryptData(counterid));
}

function getCounterID() {
    return decryptData(localStorage.getItem("counterid"));
}
function clearCounterID() {
    localStorage.removeItem("counterid");
}


/*****************************************/


/*****************************************/

function setCounterNo(counterno) {
    localStorage.setItem("counterno", encryptData(counterno));
}

function getCounterNo() {
    return decryptData(localStorage.getItem("counterno"));
}



/*****************************************/

function setCompanyID(companyid) {
    localStorage.setItem("companyid", encryptData(companyid));
}

function getEncryptedCompanyID() {
    return decryptData(localStorage.getItem("companyid"));
}

function getCompanyID() {
    return decryptData(localStorage.getItem("companyid"));
}
/*****************************************/

function setPropertyID(propertyid) {
    localStorage.setItem("defaultPropertyID", encryptData(propertyid));
}

function gePropertyID() {
    return decryptData(localStorage.getItem("defaultPropertyID"));
}

function clearPropertyId() {
    localStorage.removeItem("defaultPropertyID");

    clearPropertyName();
    clearCounterID();
}

/*****************************************/
function setDateFormat(dateformat) {
    localStorage.setItem(sessionModel.companyconfig.dateFormat_Tern, encryptData(dateformat));
}

function getDateFormat() {
    return decryptData(localStorage.getItem(sessionModel.companyconfig.dateFormat_Tern));
}

/*****************************************/
function setTimeFormat(timeformat) {
    localStorage.setItem(sessionModel.companyconfig.timeFormat_Term, encryptData(timeformat));
}

function getTimeformat() {
    return decryptData(localStorage.getItem(sessionModel.companyconfig.timeFormat_Term));
}

/*****************************************/
function setCurrency(currency) {
    localStorage.setItem(sessionModel.companyconfig.currency_Term, encryptData(currency));
}

function getCurrency() {
    return decryptData(localStorage.getItem(sessionModel.companyconfig.currency_Term));
}


/*****************************************/

function setUserEmail(emailid) {
    localStorage.setItem("emailid", encryptData(emailid));
}

function getUserEmail() {
    return decryptData(localStorage.getItem("emailid"));
}
/*****************************************/
function setUserDisplayName(userdisplayname) {
    localStorage.setItem("userdisplayname", encryptData(userdisplayname));
}
function getUserDisplayName() {
    return decryptData(localStorage.getItem("userdisplayname"));
}

/*****************************************/



/************* Implement Get Session ***************/

function setRefreshTokenWithData(item) {
    setToken(item.token);
    setRoles(item.roles);
    setPropertyName(item.propertyName);
}


function setReservationConfigData(item) {
    localStorage.setItem("ResConfig_IsAllowedOverBooking", encryptData(item.isAllowedOverBooking));
    localStorage.setItem("ResConfig_IsAllowedMoveRoom", encryptData(item.isAllowedMoveRoom));
    localStorage.setItem("ResConfig_IsAutoPostFirstChargeAtCheckIn", encryptData(item.isAutoPostFirstChargeAtCheckIn));
    localStorage.setItem("ResConfig_DefaultRateID", encryptData(item.defaultRateID));
    localStorage.setItem("ResConfig_DefaultRoomTypeID", encryptData(item.defaultRoomTypeID));
    localStorage.setItem("ResConfig_DefaultMOP_Term", encryptData(item.defaultMOP_Term));
    localStorage.setItem("ResConfig_CheckInTime", encryptData(item.checkInTime));
    localStorage.setItem("ResConfig_CheckOutTime", encryptData(item.checkOutTime));
    localStorage.setItem("ResConfig_AutoRemindProvisionalBooking", encryptData(item.autoRemindProvisionalBooking));
    localStorage.setItem("ResConfig_AutoRemindUnConfirmedReservation", encryptData(item.autoRemindUnConfirmedReservation));
    localStorage.setItem("ResConfig_AutoRemindWaitingReservationOnRoomAvailable", encryptData(item.autoRemindWaitingReservationOnRoomAvailable));
    localStorage.setItem("ResConfig_IsAllowToAssignRoomToUnConfirmedReservation", encryptData(item.isAllowToAssignRoomToUnConfirmedReservation));
    localStorage.setItem("ResConfig_IsGuestBankInformationRequired", encryptData(item.isGuestBankInformationRequired));
    localStorage.setItem("ResConfig_IsAssignRoomOnReservation", encryptData(item.isAssignRoomOnReservation));
    localStorage.setItem("ResConfig_IsShowDepositCompulsoryOnCheckIn", encryptData(item.isShowDepositCompulsoryOnCheckIn));
    localStorage.setItem("ResConfig_IsGuestIdentityCompulsoryOnCheckIn", encryptData(item.isGuestIdentityCompulsoryOnCheckIn));
    localStorage.setItem("ResConfig_IsWarnOnOverBooking", encryptData(item.isWarnOnOverBooking));
    localStorage.setItem("ResConfig_IsLatePaymentChargeApply", encryptData(item.isLatePaymentChargeApply));
}

function ResConfig_IsAllowedOverBooking() {
    return decryptData(localStorage.getItem("ResConfig_IsAllowedOverBooking"));
}

function ResConfig_IsAllowedMoveRoom() {
    return decryptData(localStorage.getItem("ResConfig_IsAllowedMoveRoom"));
}

function ResConfig_IsAutoPostFirstChargeAtCheckIn() {
    return decryptData(localStorage.getItem("ResConfig_IsAutoPostFirstChargeAtCheckIn"));
}

function ResConfig_DefaultRateID() {
    return decryptData(localStorage.getItem("ResConfig_DefaultRateID"));
}

function ResConfig_DefaultRoomTypeID() {
    return decryptData(localStorage.getItem("ResConfig_DefaultRoomTypeID"));
}

function ResConfig_DefaultMOP_Term() {
    return decryptData(localStorage.getItem("ResConfig_DefaultMOP_Term"));
}

function ResConfig_CheckInTime() {
    return decryptData(localStorage.getItem("ResConfig_CheckInTime"));
}

function ResConfig_CheckOutTime() {
    return decryptData(localStorage.getItem("ResConfig_CheckOutTime"));
}

function ResConfig_AutoRemindProvisionalBooking() {
    return decryptData(localStorage.getItem("ResConfig_AutoRemindProvisionalBooking"));
}

function ResConfig_AutoRemindUnConfirmedReservation() {
    return decryptData(localStorage.getItem("ResConfig_AutoRemindUnConfirmedReservation"));
}

function ResConfig_AutoRemindWaitingReservationOnRoomAvailable() {
    return decryptData(localStorage.getItem("ResConfig_AutoRemindWaitingReservationOnRoomAvailable"));
}

function ResConfig_IsAllowToAssignRoomToUnConfirmedReservation() {
    return decryptData(localStorage.getItem("ResConfig_IsAllowToAssignRoomToUnConfirmedReservation"));
}

function ResConfig_IsGuestBankInformationRequired() {
    return decryptData(localStorage.getItem("ResConfig_IsGuestBankInformationRequired"));
}

function ResConfig_IsAssignRoomOnReservation() {
    return decryptData(localStorage.getItem("ResConfig_IsAssignRoomOnReservation"));
}

function ResConfig_IsShowDepositCompulsoryOnCheckIn() {
    return decryptData(localStorage.getItem("ResConfig_IsShowDepositCompulsoryOnCheckIn"));
}

function ResConfig_IsGuestIdentityCompulsoryOnCheckIn() {
    return decryptData(localStorage.getItem("ResConfig_IsGuestIdentityCompulsoryOnCheckIn"));
}

function ResConfig_IsWarnOnOverBooking() {
    return decryptData(localStorage.getItem("ResConfig_IsWarnOnOverBooking"));
}

function ResConfig_IsLatePaymentChargeApply() {
    return decryptData(localStorage.getItem("ResConfig_IsLatePaymentChargeApply"));
}
function setCookie(name, value) {
    RemoveCookie(name, '', -1)
    document.cookie = name + "=" + value + "; path=/";
}
function RemoveCookie(name, value, days) {
    if (days) {
        var date = new Date();
        date.setTime(date.getTime() + (days * 24 * 60 * 60 * 1000));
        var expires = "; expires=" + date.toGMTString();
    } else {
        var expires = "";
    }
    document.cookie = name + "=" + value + expires + "; path=/";
}





