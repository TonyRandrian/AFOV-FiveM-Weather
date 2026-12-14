fx_version 'cerulean'
game 'gta5'

name 'afov_weather'
description 'Weather: server-authoritative weather, world clock and ambient temperature'
version '0.1.0'

server_script 'server/Afov.Weather.Server.net.dll'
client_script 'client/Afov.Weather.Client.net.dll'

files {
    'client/*.dll',
}