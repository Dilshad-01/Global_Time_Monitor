var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => Results.Content("""
<!DOCTYPE html>
<html lang="en">
<head>
<meta charset="UTF-8">
<meta name="viewport" content="width=device-width, initial-scale=1.0">
<title>DARJS Test Dashboard</title>

<style>

*{
    margin:0;
    padding:0;
    box-sizing:border-box;
}

body{
    font-family:Segoe UI,Arial,sans-serif;
    background:#050816;
    color:white;
    min-height:100vh;
    overflow-x:hidden;
}

.background{
    position:fixed;
    inset:0;
    z-index:-1;
    overflow:hidden;
}

.particle{
    position:absolute;
    border-radius:50%;
    background:rgba(88,166,255,.25);
    animation:float linear infinite;
}

@keyframes float{
    from{
        transform:translateY(110vh);
    }
    to{
        transform:translateY(-120px);
    }
}

.header{
    text-align:center;
    padding:40px 20px;
}

.header h1{
    color:#58a6ff;
    font-size:3rem;
    text-shadow:0 0 25px rgba(88,166,255,.5);
}

.header p{
    margin-top:10px;
    color:#9ba7b4;
}

.dashboard{
    display:flex;
    justify-content:center;
    flex-wrap:wrap;
    gap:25px;
    padding:20px;
}

.card{
    width:300px;

    background:rgba(255,255,255,.08);
    backdrop-filter:blur(12px);

    border:1px solid rgba(255,255,255,.12);

    border-radius:20px;
    padding:25px;

    box-shadow:
        0 8px 30px rgba(0,0,0,.35),
        0 0 20px rgba(88,166,255,.15);

    transition:.3s;
}

.card:hover{
    transform:translateY(-6px);
}

.card-title{
    color:#58a6ff;
    font-size:22px;
    margin-bottom:15px;
}

.clock{
    font-size:42px;
    font-weight:bold;
    margin-bottom:10px;
}

.date{
    color:#c9d1d9;
    font-size:14px;
}

.weather-temp{
    font-size:48px;
    font-weight:bold;
    margin-bottom:10px;
}

.weather-desc{
    color:#c9d1d9;
    font-size:15px;
}

.footer{
    text-align:center;
    padding:40px 20px;
    color:#8b949e;
}

.badge{
    display:inline-block;
    background:#238636;
    padding:10px 18px;
    border-radius:20px;
    color:white;
    margin-top:15px;
}

</style>
</head>
<body>

<div class="background" id="background"></div>

<div class="header">
    <h1>DARJS DASHBOARD</h1>
    <p>• Global Time Monitor</p>
</div>

<div class="dashboard">

    <div class="card">
        <div class="card-title">🇮🇳 IST</div>
        <div class="clock" id="istClock">--:--:--</div>
        <div class="date" id="istDate"></div>
    </div>

    <div class="card">
        <div class="card-title">🇯🇵 JST</div>
        <div class="clock" id="jstClock">--:--:--</div>
        <div class="date" id="jstDate"></div>
    </div>

    <div class="card">
        <div class="card-title">🌍 UTC</div>
        <div class="clock" id="utcClock">--:--:--</div>
        <div class="date" id="utcDate"></div>
    </div>

    <div class="card">
        <div class="card-title">🌤 Kochi Weather</div>
        <div class="weather-temp" id="temp">--°C</div>
        <div class="weather-desc" id="weatherDesc">Loading...</div>
    </div>

</div>

<div class="footer">
    <div class="badge">SYSTEM STATUS : ONLINE</div>
    <div style="margin-top:15px;">
        DARJS Dashboard
    </div>
</div>

<script>

function setClock(idTime,idDate,zone){

    const now = new Date();

    const time = new Intl.DateTimeFormat('en-GB',{
        timeZone:zone,
        hour:'2-digit',
        minute:'2-digit',
        second:'2-digit',
        hour12:false
    }).format(now);

    const date = new Intl.DateTimeFormat('en-GB',{
        timeZone:zone,
        weekday:'long',
        year:'numeric',
        month:'long',
        day:'numeric'
    }).format(now);

    document.getElementById(idTime).innerText = time;
    document.getElementById(idDate).innerText = date;
}

function updateClocks(){

    setClock('istClock','istDate','Asia/Kolkata');
    setClock('jstClock','jstDate','Asia/Tokyo');
    setClock('utcClock','utcDate','UTC');
}

setInterval(updateClocks,1000);
updateClocks();

async function loadWeather(){

    try{

        const response = await fetch(
        'https://api.open-meteo.com/v1/forecast?latitude=9.9312&longitude=76.2673&current=temperature_2m');

        const data = await response.json();

        document.getElementById('temp').innerText =
            data.current.temperature_2m + '°C';

        document.getElementById('weatherDesc').innerText =
            'Kochi, Kerala';

    }
    catch{

        document.getElementById('weatherDesc').innerText =
            'Weather unavailable';
    }
}

loadWeather();

const bg = document.getElementById('background');

for(let i=0;i<50;i++){

    const p = document.createElement('div');

    p.className = 'particle';

    const size = Math.random()*8 + 4;

    p.style.width = size + 'px';
    p.style.height = size + 'px';

    p.style.left = Math.random()*100 + '%';

    p.style.animationDuration =
        (10 + Math.random()*20) + 's';

    p.style.animationDelay =
        (Math.random()*10) + 's';

    bg.appendChild(p);
}

</script>

</body>
</html>
""", "text/html"));

app.Run();