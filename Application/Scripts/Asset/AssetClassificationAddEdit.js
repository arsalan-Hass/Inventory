var isValidUser = true;
var isValidEmail = true;
var UserCheck = "Deny";
var EmailCheck = "Deny";
var _flagFormChanged = false;

$(document).ready(function () {
    var RolesBound = $.Deferred();
    if (CheckView != 'Edit')
        GetCode();

    //$("#DepartmentID").kendoDropDownList({
    //    filter: "contains",
    //});
    BindValidation();
})

function SaveAssetClassification() {
    if (validateData()) {
        window.onbeforeunload = null;
        $.ajax({
            type: "POST",
            url: 'AssetClassificationSaveAddEdit',
            data: $("form#frmSaveAssetClassification").serialize(),      //data: { List: newpar },
            beforeSend: function () {
                ShowPreLoader();
            },
            success: function (data) {
                if (data.result == 1) {
                    $('#CustomAssetClassificationAlert').find('#divAlertMessage').html(data.Msg);
                    $('#CustomAssetClassificationAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                }
                else if (data.result == 2) {
                    $('#CustomAssetClassificationAlert').find('#divAlertMessage').html(data.Msg);
                    $('#CustomAssetClassificationAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                }
                else {
                    HidePreLoader();
                    ShowAlert('Please Try Again Later');
                }

            },
            complete: function () {
                _flagFormChanged = false;
                HidePreLoader();
            },
            error: function (xhr, status, error) {
                HidePreLoader();
                var err = eval("(" + xhr.responseText + ")");
                console.log(err.message);
            }
        });
    }



}

function GetCode() {
    $.ajax({
        type: "GET",
        url: "GetAssetClassificationCounts",
        dataType: "json",
        success: function (response) {
            $('#AssetClassificationCode').val(response);
            $('#AssetClassificationCode').parent().addClass('input--filled');
        },
        failure: function (response) {
            alert(response.responseText);
        },
        error: function (response) {
            alert(response.responseText);
        }
    });
}

function Stay(e) {
    _flagFormChanged = false;
    window.location.href = "/ItemType/AddEdit?id=" + e
}

function RedirectToList() {
    window.onbeforeunload = null;
    window.location.href = '/Asset/AssetClassificationList';
}

function UnsaveChanges() {
    if ($('input, select').hasClass('DataChanged') == true) {
        $('#lblConfirmMessage').text(UnsaveChangesMsg);

        $('#btnConfirmYes').unbind("click");
        $('#btnConfirmYes').click(function () {
            window.onbeforeunload = null;
            $('#AlterConfirm').modal('hide');
            RedirectToList();
            return true;
        });
        $('#btnConfirmNo').unbind("click");
        $('#btnConfirmNo').click(function () {
            $('#AlterConfirm').modal('hide');
            return true;
        });
        $('#AlterConfirm').modal({ backdrop: 'static', keyboard: false }, 'show');

        return false;
    }
    else
        RedirectToList();
}