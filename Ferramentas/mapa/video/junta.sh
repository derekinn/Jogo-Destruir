#!/bin/bash
# junta.sh pasta_dos_quadros legenda.png som.wav saida.mp4
FC="[0]scale=in_range=pc:out_range=pc,format=gbrp,split[a][b];[a]scale=1080:608:flags=lanczos,pad=1080:1244:0:0:color=0x17191D[t];[b]crop=504:504:0:0,scale=604:604:flags=lanczos[m];[t][m]overlay=16:624:format=gbrp[u];[1]format=gbrap[l];[u][l]overlay=0:608:format=gbrp"
ffmpeg -y -loglevel error -framerate 30 -i "$1/%04d.jpg" -i "$2" -i "$3" -filter_complex "$FC,scale=out_color_matrix=bt709:out_range=tv,format=yuv420p[v]" -map "[v]" -map 2:a -shortest -c:v libx264 -crf 24 -preset veryfast -colorspace bt709 -color_primaries bt709 -color_trc bt709 -color_range tv -c:a aac -b:a 160k -movflags +faststart "$4"
