var isValidUser = true;
var isValidEmail = true;
var UserCheck = "Deny";
var EmailCheck = "Deny";
var _flagFormChanged = false;
var ItemCode = "";

$(document).ready(function () {
    var RolesBound = $.Deferred();
    $.when(RolesBound).done(function (v1) {
        LoadUsers();
    })
    $("#UnitQuantity, #Stock").keypress(function (e) {
        if (e.which != 8 && e.which != 0 && (e.which < 46 || e.which > 57)) {
            return false;
        }
    })
    $('#Price').keypress(function (event) {
        return isNumber(event, this)
    });

    if (CheckView != 'Edit') {
        GetCode();
        $("#Stock").val('0.00');
        $('#Stock').parent().addClass('input--filled');
    }
             
    BindValidation();
    //$("#ItemName_ur, #ItemName_en").keypress(function (key) {
    //    if ((key.charCode < 97 || key.charCode > 122) && (key.charCode < 65 || key.charCode > 90) && (key.charCode != 45) && (key.charCode != 32) && (key.charCode != 0)) return false;
    //});
    $("#UnitMeasures, #ProjectID, #ddItemType, #ddItemSubType,#DepartmentID, #LocationInStoreId,#AccountTypeCode,#AccountGroupCode,#AccountSubGroupCode").kendoDropDownList({
        filter: "contains",
    });
    $("#ddItemSubType").data("kendoDropDownList").readonly();
    $("#ddItemType").data("kendoDropDownList").readonly();
    if ($("#ItemIdUrl").val() == '')
    {
        GetLocationStoreDetail($("#LocationInStoreId").val(''))
    }
    $("#ProjectID").data('kendoDropDownList').select(1);
    $('#isItemStoreTypeChecked').change(function (event) {
        if ($(this).is(':checked')) {
            $('#JamiaLocation').hide();
        }
        else {
            $('#JamiaLocation').show();
        }
    });
    if (CheckView == 'Edit' && $('#JamiaLocations').val() != '') {
        $('#JamiaLocation').show();
    }
    else { $('#JamiaLocation').hide(); }

    
   
   // $("#LocationInStoreDetail").enabled = 'false';
})

function isNumber(evt, element) {

    var charCode = (evt.which) ? evt.which : event.keyCode
    if (
     
      (charCode != 46 || $(element).val().indexOf('.') != -1) && // “.” CHECK DOT, AND ONLY ONE.
      (charCode < 48 || charCode > 57))
        return false;

    return true;
}
function SaveUserSubmit() {

    var array = [];

    $('[data-save="true"]').each(function (index, row) {

        if ($(this)[0].id != '') {

            array.push({ ID: $(this)[0].id, privledge: $(this)[0].innerText })
        }

    });


    var newpar = JSON.stringify(array);

    if (array.length > 0) {

        $.ajax({
            type: "GET",
            url: 'SaveAddEdit',
            data: $("form#frmSaveUser").serialize() + "&List=" + newpar,      //data: { List: newpar },
            beforeSend: function () {
                ShowPreLoader();
            },
            success: function (data) {
                _flagFormChanged = false;
                if (data) {

                    if (userid__ != 0) {
                        $('#CustomAlertUserAdd').modal({ backdrop: 'static', keyboard: false }, 'show')
                        $('#CustomAlertUserAdd').find('#btnStay').attr('onclick', 'UserStay("' + data + '");');
                        $('#divAlertMessage').html('User has been updated successfully')

                    } else {
                        $('#CustomAlertUserAdd').modal({ backdrop: 'static', keyboard: false }, 'show')
                        $('#CustomAlertUserAdd').find('#btnStay').attr('onclick', 'UserStay("' + data + '");');
                        $('#divAlertMessage').html('User has been added successfully')
                    }

                } else {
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
    } else {
        ShowAlert('Please give atleast one access.');
    }




}

function SaveItem() {
    if (validateData()) {
 
        $.ajax({
            type: "POST",
            url: 'SaveAddEdit',
            data: $("form#frmSaveItem").serialize(),      //data: { List: newpar },
            beforeSend: function () {
                ShowPreLoader();
            },
            success: function (data) {
                if (data.result == 1) {
                    $('#CustomItemAlert').find('#divAlertMessage').html(data.Msg);
                    $('#CustomItemAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
                }
                else if (data.result == 2) {
                    $('#CustomItemAlert').find('#divAlertMessage').html(data.Msg);
                    $('#CustomItemAlert').modal({ backdrop: 'static', keyboard: false }, 'show');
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

function Stay(e) {
    _flagFormChanged = false;
    window.location.href = "/Item/AddEdit?id=" + e
}

function RedirectToList() {
    window.onbeforeunload = null;
    window.location.href = '/Item/ItemList';
}

function GetCode() {
    $.ajax({
        type: "GET",
        url: "GetItemCount",
        dataType: "json",
        success: function (response) {
            $('#ItemCode').val(response);
            $('#ItemCode').parent().addClass('input--filled');

            $('#IndividualAccountCode').val(response);
            $('#IndividualAccountCode').parent().addClass('input--filled');

            ItemCode = response;
        },
        failure: function (response) {
            alert(response.responseText);
        },
        error: function (response) {
            alert(response.responseText);
        }
    });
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

function GetSubItemType(obj) {

    $("#ddItemSubType").data("kendoDropDownList").value('')
    var ID = $(obj).val();
    if (ID != "") {
        $.ajax({
            type: "GET",
            url: "GetSubItemType",
            data: { Id: ID },
            dataType: "json",
            success: function (response) {


                //$('#ddItemSubType').empty().append('<option value> --Select-- </option>');
                //$.each(response, function () {
                //    $('#ddItemSubType').append($("<option></option>").val(this['Value']).html(this['Text']));
                //});
                $("#ddItemSubType").kendoDropDownList({
                    dataTextField: "Text",
                    dataValueField: "Value",
                    dataSource: response,
                    filter: "contains",
                    optionLabel: '---Select---',
                });
                 if (response.length) {
                     $("#ddItemSubType").data("kendoDropDownList").enable(true);
                 }
                 else {
                     $("#ddItemSubType").data("kendoDropDownList").enable(false);
                 }
            },
            failure: function (response) {
                alert(response.responseText);
            },
            error: function (response) {
                alert(response.responseText);
            }
        });
    }
}

function GetItemTypes(obj) {

    $("#ddItemType").data("kendoDropDownList").value('')
    var ID = $(obj).val();
    if (ID != "") {
        $.ajax({
            type: "GET",
            url: "GetItemType",
            data: { Id: ID },
            dataType: "json",
            success: function (response) {
                $("#ddItemType").kendoDropDownList({
                    dataTextField: "Text",
                    dataValueField: "Value",
                    dataSource: response,
                    filter: "contains",
                    optionLabel: '---Select---',
                });
                if (response.length) {
                    $("#ddItemType").data("kendoDropDownList").enable(true);
                }
                else {
                    $("#ddItemType").data("kendoDropDownList").enable(false);
                }
            },
            failure: function (response) {
                alert(response.responseText);
            },
            error: function (response) {
                alert(response.responseText);
            }
        });
    }
}

// Grid State

function GridStateonComplete(CurrentState, Page, Sort) {

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                async: true,
                type: 'GET',
                url: 'GetAllItems',
                contentType: 'application/json; charset=utf-8',
                dataType: 'json',
                beforeSend: function () {
                    ShowPreLoader();
                },
                cache: false
            }
        },
        schema: {
            data: function (resst) {
                return resst;
            },
            total: function (resst) {
                return resst.length; // total number of items
            },
            model: {
                fields: {
                    CreatedDate: { type: "date" }
                }
            }
        },
        serverFiltering: false,
        pageSize: 15,
        filter: GridState.dataSource.filter,
        page: Page,
        sort: Sort
    });
    $("#DivListItems").kendoGrid({
        dataSource: dataSource,
        height: 600,
        sortable: true,
        pageable: {
            pageSize: 15
        },
        noRecords: {
            template: "<b>" + NoRecordFound + "</b>"
        },
        rowTemplate: kendo.template($("#ItemListTemplate").html()),
        dataBound: function () {
            ContextMenuStop('DivListItems'),
            ListingHeaderSet("#DivListItems")
        },
        sort: function (e) {
            setTimeout(function () {
                ContextMenuStop('DivListItems')
                saveFilterState()
            }, 10)

        },
        page: function (e) {
            setTimeout(function () {
                ContextMenuStop('DivListItems')
                saveFilterState()
            }, 10)

        },
        columns: [
          {
              field: "ItemCode",
              title: "Item Code",
              width: 80
          },
          {
              field: "ItemName_en" + "ItemName_ur",
              title: "Item Name",
              width: 100, headerAttributes: { "class": "table-header-cell-left", style: "text-align: left" }
          },
          {
              field: "CreatedBy",
              title: "Created By",
              width: 85, headerAttributes: { "class": "table-header-cell-left", style: "text-align: left" }
          },
          {
              field: "CreatedDate",
              title: "Created Date",
              width: 80
          },
          {
              field: "ModifiedBy",
              title: "Modified By",
              width: 120, headerAttributes: { "class": "table-header-cell-left", style: "text-align: left" }
          },
          {
              field: "ModifiedDate",
              title: "Modified Date",
              width: 80
          },
          {

              title: " ",
              width: 90

          }
        ],

    });





}

function GetLocationStoreDetail(obj)
{
    var ID = $(obj).val();
    if (ID != "") {
        $('#LocationStock').show();
    }
    else
    {
        $('#LocationStock').show();
    }
}


function GetAccountGroupCode(obj) {
    $("#AccountGroupCode").text('--Select--')
    var ID = $(obj).val();
    if (ID != "") {
        $.ajax({
            type: "GET",
            url: "GetAccountGroupCodes",
            data: { Accountgroupcode: ID },
            dataType: "json",
            success: function (response) {
                //$('#DivisionId').empty().append('<option value> --Select-- </option>');
                //$.each(response, function () {
                //    $('#DivisionId').append($("<option></option>").val(this['Value']).html(this['Text']));
                //});

                $("#AccountGroupCode").kendoDropDownList({
                    dataTextField: "Text",
                    dataValueField: "Value",
                    dataSource: response,
                    filter: "contains",
                    optionLabel: '---Select---',
                });
            },
            failure: function (response) {
                alert(response.responseText);
            },
            error: function (response) {
                alert(response.responseText);
            }
        });
    }
}

function GetAccountSubGroupCode(obj) {
    $("#AccountSubGroupCode").text('--Select--')
    var ID = $(obj).val();
    if (ID != "") {
        $.ajax({
            type: "GET",
            url: "GetAccountSubGroupCodes",
            data: { AccountSubgroupcode: ID },
            dataType: "json",
            success: function (response) {
                //$('#DivisionId').empty().append('<option value> --Select-- </option>');
                //$.each(response, function () {
                //    $('#DivisionId').append($("<option></option>").val(this['Value']).html(this['Text']));
                //});

                $("#AccountSubGroupCode").kendoDropDownList({
                    dataTextField: "Text",
                    dataValueField: "Value",
                    dataSource: response,
                    filter: "contains",
                    optionLabel: '---Select---',
                });
            },
            failure: function (response) {
                alert(response.responseText);
            },
            error: function (response) {
                alert(response.responseText);
            }
        });
    }
}

function GetIndividualAccountCode(obj) {
    $("#IndividualAccountCode").text('--Select--')
    var ID = $(obj).val();
    if (ID != "") {
        $.ajax({
            type: "GET",
            url: "GetIndividualAccountCodes",
            data: { AccountSubgroupcode: ID },
            dataType: "json",
            success: function (response) {
                //$('#DivisionId').empty().append('<option value> --Select-- </option>');
                //$.each(response, function () {
                //    $('#DivisionId').append($("<option></option>").val(this['Value']).html(this['Text']));
                //});

                $("#IndividualAccountCode").kendoDropDownList({
                    dataTextField: "Text",
                    dataValueField: "Value",
                    dataSource: response,
                    filter: "contains",
                    optionLabel: '---Select---',
                });
            },
            failure: function (response) {
                alert(response.responseText);
            },
            error: function (response) {
                alert(response.responseText);
            }
        });
    }
}

function checkItemNameUr(val) {
    
    if (val.value) {       
        $('#IndividualAccountCode').val(ItemCode + ' ' + val.value);
        $('#IndividualAccountCode').parent().addClass('input--filled');
    }
    else {
        $('#IndividualAccountCode').val(ItemCode);
        $('#IndividualAccountCode').parent().addClass('input--filled');

    }
    //return EmailCheck;
}