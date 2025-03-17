// Pricing Slider
const priceSliderElement = document.getElementById("priceSlider");
const initPriceSlider = sliderComp => {
  const sliderValue = +sliderComp.value;
  $(sliderComp.thumb).html(sliderValue);
  $("#pricingForm .total-users-input").val(sliderValue);
  initForm();
  calculateForm();
  $(".instance-price span").html(constants.notProfitOrgPrice);
  fetchPricingCardCostDetails("NotForProfit");
  $(".total-users-input").on("change", function() {
    calculateForm(sliderComp);
  });
  $('#priceSlider button').bind("mousedown", function(e){
    $(this).bind("mouseout", function(e){
      $("#pricingForm .total-users-input").val($('#priceSlider button').text());
      calculateForm();
      fetchPricingCardCostDetails();
    });
  });
  $('#priceSlider button').bind("mouseup touchend", function(e){
    $("#pricingForm .total-users-input").val($('#priceSlider button').text());
    calculateForm();
    fetchPricingCardCostDetails();
  });
  sliderComp.subscribe({
    onValueChanged: function(notification) {
      const thumbValue = +$(sliderComp.thumb).text();
      if (notification.value !== thumbValue) {
        $(sliderComp.thumb).html(Math.floor(notification.value));
        $("#pricingForm .total-users-input").val(
          Math.floor(notification.value)
        );
      }
    }
  });
};

// Pricing Dialog
const priceDialogElement = $("#priceDialog");
const dialogCloseElement = priceDialogElement.find(".close-button");

const initPriceDialog = DialogComp => {
  $(".price-card .know-more-button").click(function(ele) {
    calculateForm();
    $("#priceListTabsButtons > div > button").removeClass("active");
    $("#priceListTabs > .pricing-tab-panel").removeClass("active");
    var dataTab = $(this).attr("data-tab");
    $(dataTab).addClass("active");
    $($(this).attr("data-tabpanel")).addClass("active");
    $("#calculateButton").attr("data-tier", $(this).attr("data-tier"));
    $("#pricingTier").val($(this).attr("data-tier")).change();

    try {
        fetchCostDetails();
        DialogComp.show();
    } catch(error) {
      
    }
  });
  $("#priceDialog .close-button, #priceDialog .cancel-button").click(function(
    e
  ) {
    try {
      fetchPricingCardCostDetails();
      DialogComp.hide();
    } catch(error) {

    }
  });
};

// Pricing Dialog Tabs
$("#priceListTabsButtons > div > button").click(function(ele) {
  $("#priceListTabsButtons > div > button").removeClass("active");
  $("#priceListTabs > .pricing-tab-panel").removeClass("active");
  $(this).addClass("active");
    $($(this).attr("data-target")).addClass("active");
    var dataTier = $(this).attr("data-tier");

    $("#calculateButton").attr("data-tier", dataTier);
    $("#pricingTier").val($(this).attr("data-tier")).change();
    fetchCostDetails();
});

//pricing tier dropdown 
$("#pricingTier").on("change", function (e) {
  var optionSelected = $(this).find("option:selected");
  var valueSelected = optionSelected.val();
  $("#priceListTabsButtons > div > button").each(function(){
    if($(this).attr("class").search('active') > -1) {
      $(this).removeClass("active");
    }
    if($(this).attr("data-tier") == valueSelected){
      $("#priceListTabs > .pricing-tab-panel").removeClass("active");
      $($(this).attr("data-target")).addClass("active")
      $(this).addClass("active");
    }
  })
});

// Pricing Form
function initForm() {
  const totalUsers = $(".total-users-input").val();
  const monthlyUsers = constants.monthlyUsersDefaultPercent;
  $(".monthly-users-input").val(monthlyUsers);
  $(".total-videos-input").val(constants.totalVideosDefault);
}
function validateMonthlyUsersInput() {
  const totalUsers = $(".total-users-input").val();
  const monthlyUsers = $(".monthly-users-input").val();
  const min = constants.monthlyUsersInput_min;
  const maxPercent = constants.monthlyUsersInput_max;
  const max = Math.floor((maxPercent / 100) * totalUsers);
  if (monthlyUsers <= min) {
    $(".monthly-users-input").val(min);
  } else if (monthlyUsers >= max) {
    $(".monthly-users-input").val(max);
  } else {
    $(".monthly-users-input").val(monthlyUsers);
  }
}

function setRecommended(totalUsers) {
  const recommended = (totalUsers <= constants.totalUsersDefault) ? 'Standard' : 'Premium'
  $("#priceListTabsButtons > div > p").each(function(){
    if($(this).attr("class").search('active') > -1) {
      $(this).removeClass("active");
    }
    if($(this).attr("data-tier") == recommended){
      $(this).addClass("active");
    } 
  })
}

function calculateForm(sliderComp) {
  calculateTotalUsersInput(sliderComp);
  calculateMonthlyUsersInput();
  calculateVideosInput();
}
function calculateTotalUsersInput(sliderComp) {
  const min = constants.totalUsersInput_min;
  const max = constants.totalUsersInput_max;
  const totalUsers = $(".total-users-input").val();
  setRecommended(totalUsers);
  if (sliderComp) {
    sliderComp.setValue(+totalUsers);
  }
  if (totalUsers <= min) {
    $(".total-users-input").val(min);
    if (sliderComp) {
      sliderComp.setValue(min);
    }
  } else if (totalUsers >= max) {
    $(".total-users-input").val(max);
    if (sliderComp) {
      sliderComp.setValue(max);
    }
  }
}
function calculateMonthlyUsersInput() {
  const totalUsers = $(".total-users-input").val();
  const monthlyUsers = constants.monthlyUsersDefaultPercent;
  const min = constants.monthlyUsersInput_min;
  const maxPercent = constants.monthlyUsersInput_max;
  const max = Math.floor((maxPercent / 100) * totalUsers);
  if (monthlyUsers <= min) {
    $(".monthly-users-input").val(min);
  } else if (monthlyUsers >= max) {
    $(".monthly-users-input").val(max);
  } else {
    $(".monthly-users-input").val(monthlyUsers);
  }
}
function calculateVideosInput() {
  const totalVideos = $(".total-videos-input").val();
  const min = constants.totalVideosInput_min;
  const max = constants.totalVideosInput_max;
  if (totalVideos <= min) {
    $(".total-videos-input").val(min);
  } else if (totalVideos >= max) {
    $(".total-videos-input").val(max);
  }
}
$(".monthly-users-input").on("change", function(input) {
  const inputVal = input.target.value
  if(inputVal > constants.monthlyUsersInput_maxPercentage) {
    $(".monthly-users-input").val(constants.monthlyUsersInput_maxPercentage)
  }
  validateMonthlyUsersInput();
});
$(".total-videos-input").on("change", function() {
  calculateVideosInput();
});
$(".calculate-button").click(function() {
  fetchCostDetails();
});

// Api
const serialize = function(obj) {
  var str = [];
  for (var p in obj)
    if (obj.hasOwnProperty(p)) {
      str.push(encodeURIComponent(p) + "=" + encodeURIComponent(obj[p]));
    }
  return str.join("&");
};

function fetchPricingCardCostDetails(orgType) {
  const totalUsers = $("#pricingForm .total-users-input").val();
  const monthlyActiveUsersPercentage = $("#pricingForm .monthly-users-input").val();
  const watchedVideos = 45;
  const numofVideos = $("#pricingForm .total-videos-input").val();
  var monthlyActiveUsers = ((monthlyActiveUsersPercentage * totalUsers) / 100).toFixed();

  let data = {
    totalUsers,
    monthlyActiveUsers,
    watchedVideos,
    numofVideos,
    tier: "all",
    zonalRedundancy: "LRS",
    disasterRecovery: false,
    organizationType: orgType
  };
  const params = serialize(data);
  const pricingUrl = `${constants.pricingUrl}?${params}`;
  $.ajax({
      url: pricingUrl,
      success: function (response) {
      const premiumData = response.premium;
      const standardData = response.standard;
      const total_per_year_premium = premiumData.TotalAzureConsumption;
      const total_per_user_premium = (total_per_year_premium / +totalUsers).toFixed(2);
      const total_per_year_standard = standardData.TotalAzureConsumption;
      const total_per_user_standard = (total_per_year_standard / +totalUsers).toFixed(2);
      $(`#premiumPriceCard`)
        .find(".total_per_year_premium > span")
        .text(total_per_year_premium);
      $(`#premiumPriceCard`)
        .find(".total_per_user_premium > span")
        .text(total_per_user_premium);
      $(`#standardPriceCard`)
        .find(".total_per_year_standard > span")
        .text(total_per_year_standard);
      $(`#standardPriceCard`)
        .find(".total_per_user_standard > span")
              .text(total_per_user_standard);
    },
    error: function(error) {
    }
  });
}

function fetchCostDetails() {
  $(".loading-spinner").removeClass("hidden");
  const totalUsers = $("#pricingForm .total-users-input").val();
  const monthlyActiveUsersPercentage = $("#pricingForm .monthly-users-input").val();
  const watchedVideos = 45;
  const numofVideos = $("#pricingForm .total-videos-input").val();
  const tier = $("#pricingTier").val();

  var organizationType = "Commercial";
  var notProfitButton = document.querySelector('#notProfit-tier');
  if (notProfitButton.classList == 'active-pricing-tier') {
      organizationType = "NotForProfit";
  }

  let data = {};
  if (totalUsers === "" || monthlyActiveUsersPercentage === "" || numofVideos === "") {
      $(".loading-spinner").addClass("hidden");
      return false;
  }
  var monthlyActiveUsers = ((monthlyActiveUsersPercentage * totalUsers) / 100).toFixed();
  data = {
    totalUsers,
    monthlyActiveUsers,
    watchedVideos,
    numofVideos,
    tier,
    organizationType
    };

  data["zonalRedundancy"] = $("#zonalRedundancy").val();
  data["disasterRecovery"] = $("#disasterRecovery").prop("checked");

  const params = serialize(data);
    const pricingUrl = `${constants.pricingUrl}?${params}`;

  $.ajax({
      url: pricingUrl,
      success: function (response) {
          const total_per_year_per_user = (response.TotalAzureConsumption / +totalUsers).toFixed(2);
      $(`#${data.tier}Table`)
        .find(".platform_hosting > span")
        .text(response.PlatformHostingCost);
      $(`#${data.tier}Table`)
        .find(".video_streaming > span")
        .text(response.VideoStreamingCost);
      $(`#${data.tier}Table`)
         .find(".license_fee > span")
          .text(response.LicenseFee);
      $(`#${data.tier}Table`)
        .find(".total_cost > span")
        .text(response.TotalAzureConsumption);
      $(`#${data.tier}Table`)
        .find(".total_per_month > span")
          .text(response.TotalAzureConsumption);
      $(`#${data.tier}Table`)
        .find(".cost_per_year > span")
        .text(total_per_year_per_user);
          $(".loading-spinner").addClass("hidden");
    },
    error: function(error) {
      $(".loading-spinner").addClass("hidden");
    }
  });
}

function navigateToContact() {
    window.location.href = "/contact";
};

function navigateToMarketplace() {
    window.open('https://azuremarketplace.microsoft.com/en-us/marketplace/apps/project-sangam.microsoft-community-training', '_blank');
};

function selectNotProfitTier() {
    var notProfitButton = document.querySelector('#notProfit-tier');
    var commercialButton = document.querySelector('#commercial-tier');
    notProfitButton.classList = 'active-pricing-tier';
    commercialButton.classList = 'inactive-pricing-tier';
    $(".instance-price span").html(constants.notProfitOrgPrice);

    fetchPricingCardCostDetails("NotForProfit");
}

function selectCommercialTier() {
    var notProfitButton = document.querySelector('#notProfit-tier');
    var commercialButton = document.querySelector('#commercial-tier');
    notProfitButton.classList = 'inactive-pricing-tier';
    commercialButton.classList = 'active-pricing-tier';
    $(".instance-price span").text(constants.commercialOrgPrice);

    fetchPricingCardCostDetails("Commercial");
}

// tooltips
$(".tooltip-content img").on("click", function() {
  $(".tooltip-content").css("display", "none");
  $(".pricing-input-cell > img").css("display","inline-flex")
});

$(".pricing-input-cell > img").on("click", function() {
  const tooltipClass = $(this).attr("class").split(' ')[0];
  $(".pricing-input-cell > img").css("display", "inline-flex");
  $(".pricing-input-cell > img."+tooltipClass).css("display", "none");
  $(".tooltip-content").css("display", "none");
  $(this).siblings('.tooltip-content').css("display","inline-flex");
});

// disaster recovery switch
$("#disasterRecovery").change(function(){
  const switchValEle = $(".disaster-recovery-switch").siblings('span');
  if($("#disasterRecovery").is(":checked")) {
    switchValEle.html("Yes")
  } else {
    switchValEle.html("No")
  }
})

mwfAutoInit.ComponentFactory.create([
    {
        c: mwfAutoInit.Slider,
        elements: [priceSliderElement],
        callback: results => {
            if (results && results.length) {
                initPriceSlider(results[0]);
            }
        },
        eventToBind: "DOMContentLoaded"
    }
]);


mwfAutoInit.ComponentFactory.create([
    {
        c: mwfAutoInit.Dialog,
        elements: [priceDialogElement[0]],
        callback: function (results) {
            if (results && results.length) {
                initPriceDialog(results[0]);
            }
        },
        eventToBind: "DOMContentLoaded"
    }
]);