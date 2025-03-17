$DevicesJson = '[
    {
      "model": "iPhone SE(2016)",
      "width": 320,
      "height": 568
    },
    {
      "model": "iPhone 7S",
      "width": 375,
      "height": 667
    },
    {
      "model": "iPhone 11",
      "width": 414,
      "height": 896
    },
    {
      "model": "Redmi Note 4",
      "width": 540,
      "height": 960
    },
    {
      "model": "Redmi Note 7 Pro(+ Note 10 + One Plus 6T)",
      "width": 540,
      "height": 1170
    },
    {
      "model": "Vivo Y12",
      "width": 360,
      "height": 772
    },
    {
      "model": "Samsung Galaxy On 7(+J 7)",
      "width": 360,
      "height": 640
    },
    {
      "model": "Samsung Galaxy S7",
      "width": 720,
      "height": 1280
    },
    {
      "model": "Samsung Galaxy M30",
      "width": 540,
      "height": 1140
    },
    {
      "model": "MacBook Air 2017",
      "width": 1440,
      "height": 900
    },
    {
      "model": "Macbook Pro(15) 2017",
      "width": 2880,
      "height": 1800
    },
    {
      "model": "Windows High Resolution Device 1",
      "width": 1920,
      "height": 1080
    },
    {
      "model": "Windows High Resolution Device 2",
      "width": 1600,
      "height": 900
    },
    {
      "model": "Windows Mid Resolution Device 1",
      "width": 1440,
      "height": 900
    },
    {
      "model": "Windows Mid Resolution Device 2",
      "width": 1366,
      "height": 768
    },
    {
      "model": "Windows Low Resolution Device 1",
      "width": 1280,
      "height": 1024
    },
    {
      "model": "Windows Low Resolution Device 2",
      "width": 1024,
      "height": 768
    }
  ]'
$devices = ConvertFrom-Json -InputObject $DevicesJson

npm install
npm run delete-reports

$devices | foreach {
    $model = $_.model
    $width = $_.width
    $height = $_.height

    node .\node-scripts\delete-user.js "$(SQLServerPassword)"

    npm run cypress:chrome Login_Phone_Number="$(Learner_Number)",Login_OTP="$(Learner_OTP)",Browser=Chrome,Device_Model=$model,Device_Width=$width,Device_Height=$height
    
    node .\node-scripts\delete-user.js "$(SQLServerPassword)"
    
    npm run cypress:firefox Login_Phone_Number="$(Learner_Number)",Login_OTP="$(Learner_OTP)",Browser=Firefox,Device_Model=$model,Device_Width=$width,Device_Height=$height
}

npm run combine-report