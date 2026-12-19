import { createRequire as __cr } from 'node:module'; const require = __cr(import.meta.url);
var uf=Object.create;var Cl=Object.defineProperty;var hf=Object.getOwnPropertyDescriptor;var ff=Object.getOwnPropertyNames;var df=Object.getPrototypeOf,pf=Object.prototype.hasOwnProperty;var de=(i=>typeof require<"u"?require:typeof Proxy<"u"?new Proxy(i,{get:(e,t)=>(typeof require<"u"?require:e)[t]}):i)(function(i){if(typeof require<"u")return require.apply(this,arguments);throw Error('Dynamic require of "'+i+'" is not supported')});var Ye=(i,e)=>()=>{try{return e||i((e={exports:{}}).exports,e),e.exports}catch(t){throw e=0,t}};var mf=(i,e,t,n)=>{if(e&&typeof e=="object"||typeof e=="function")for(let s of ff(e))!pf.call(i,s)&&s!==t&&Cl(i,s,{get:()=>e[s],enumerable:!(n=hf(e,s))||n.enumerable});return i};var Zt=(i,e,t)=>(t=i!=null?uf(df(i)):{},mf(e||!i||!i.__esModule?Cl(t,"default",{value:i,enumerable:!0}):t,i));var It=Ye((hx,Nl)=>{"use strict";var Pl=["nodebuffer","arraybuffer","fragments"],Il=typeof Blob<"u";Il&&Pl.push("blob");Nl.exports={BINARY_TYPES:Pl,CLOSE_TIMEOUT:3e4,EMPTY_BUFFER:Buffer.alloc(0),GUID:"258EAFA5-E914-47DA-95CA-C5AB0DC85B11",hasBlob:Il,kForOnEventAttribute:Symbol("kIsForOnEventAttribute"),kListener:Symbol("kListener"),kStatusCode:Symbol("status-code"),kWebSocket:Symbol("websocket"),NOOP:()=>{}}});var Bi=Ye((fx,zn)=>{"use strict";var{websocketMask:Ll,websocketUnmask:gf}=de("http"),{types:{isAnyArrayBuffer:_f}}=de("util"),{EMPTY_BUFFER:Dl}=It(),Cs=Buffer[Symbol.species];function xf(i,e){if(i.length===0)return Dl;if(i.length===1)return i[0];let t=Buffer.allocUnsafe(e),n=0;for(let s=0;s<i.length;s++){let r=i[s];t.set(r,n),n+=r.length}return n<e?new Cs(t.buffer,t.byteOffset,n):t}function yf(i,e){if(i.length===0)return Dl;if(i.length===1){let s=i[0];if(s.length===s.buffer.byteLength)return s;let r=Buffer.allocUnsafeSlow(s.length);return r.set(s),r}let t=Buffer.allocUnsafeSlow(e),n=0;for(let s=0;s<i.length;s++){let r=i[s];t.set(r,n),n+=r.length}return n<e?new Cs(t.buffer,t.byteOffset,n):t}function lo(i,e,t,n,s){for(let r=0;r<s;r++)t[n+r]=i[r]^e[r&3]}function co(i,e){for(let t=0;t<i.length;t++)i[t]^=e[t&3]}function vf(i){return i.length===i.buffer.byteLength?i.buffer:i.buffer.slice(i.byteOffset,i.byteOffset+i.length)}function uo(i){if(uo.readOnly=!0,Buffer.isBuffer(i))return i;let e;return _f(i)?e=new Cs(i):ArrayBuffer.isView(i)?e=new Cs(i.buffer,i.byteOffset,i.byteLength):(e=Buffer.from(i),uo.readOnly=!1),e}zn.exports={concat:xf,concatSlow:yf,mask:lo,toArrayBuffer:vf,toBuffer:uo,unmask:co};if(Ll)zn.exports.mask=function(i,e,t,n,s){s<24?lo(i,e,t,n,s):Ll(i,e,t,n,s)},zn.exports.unmask=function(i,e){i.length<24?co(i,e):gf(i,e)};else if(!process.env.WS_NO_BUFFER_UTIL)try{let i=de("bufferutil");zn.exports.mask=function(e,t,n,s,r){r<48?lo(e,t,n,s,r):i.mask(e,t,n,s,r)},zn.exports.unmask=function(e,t){e.length<32?co(e,t):i.unmask(e,t)}}catch{}});var Fl=Ye((dx,Ol)=>{"use strict";var Ul=Symbol("kDone"),ho=Symbol("kRun"),fo=class{constructor(e){this[Ul]=()=>{this.pending--,this[ho]()},this.concurrency=e||1/0,this.jobs=[],this.pending=0}add(e){this.jobs.push(e),this[ho]()}[ho](){if(this.pending!==this.concurrency&&this.jobs.length){let e=this.jobs.shift();this.pending++,e(this[Ul])}}};Ol.exports=fo});var Gn=Ye((px,Vl)=>{"use strict";var ki=de("zlib"),po=Bi(),Sf=Fl(),{kStatusCode:kl}=It(),Mf=Buffer[Symbol.species],bf=Buffer.from([0,0,255,255]),Is=Symbol("permessage-deflate"),Nt=Symbol("total-length"),Vn=Symbol("callback"),$t=Symbol("buffers"),Hn=Symbol("error"),Bl=/^(?:[89]|1[0-5])$/,Ps,mo=class{constructor(e){if(this._options=e||{},this._threshold=this._options.threshold!==void 0?this._options.threshold:1024,this._maxPayload=this._options.maxPayload|0,this._isServer=!!this._options.isServer,this._deflate=null,this._inflate=null,this.params=null,!Ps){let t=this._options.concurrencyLimit!==void 0?this._options.concurrencyLimit:10;Ps=new Sf(t)}}static get extensionName(){return"permessage-deflate"}offer(){let e={};return this._options.serverNoContextTakeover&&(e.server_no_context_takeover=!0),this._options.clientNoContextTakeover&&(e.client_no_context_takeover=!0),this._options.serverMaxWindowBits&&(e.server_max_window_bits=this._options.serverMaxWindowBits),this._options.clientMaxWindowBits?e.client_max_window_bits=this._options.clientMaxWindowBits:this._options.clientMaxWindowBits==null&&(e.client_max_window_bits=!0),e}accept(e){return e=this.normalizeParams(e),this.params=this._isServer?this.acceptAsServer(e):this.acceptAsClient(e),this.params}cleanup(){if(this._inflate&&(this._inflate.close(),this._inflate=null),this._deflate){let e=this._deflate[Vn];this._deflate.close(),this._deflate=null,e&&e(new Error("The deflate stream was closed while data was being processed"))}}acceptAsServer(e){let t=this._options,n=e.find(s=>!(t.serverNoContextTakeover===!1&&s.server_no_context_takeover||s.server_max_window_bits&&(t.serverMaxWindowBits===!1||typeof t.serverMaxWindowBits=="number"&&t.serverMaxWindowBits>s.server_max_window_bits)||typeof t.clientMaxWindowBits=="number"&&(typeof s.client_max_window_bits=="number"?t.clientMaxWindowBits>s.client_max_window_bits:!s.client_max_window_bits)));if(!n)throw new Error("None of the extension offers can be accepted");return t.serverNoContextTakeover&&(n.server_no_context_takeover=!0),t.clientNoContextTakeover&&(n.client_no_context_takeover=!0),typeof t.serverMaxWindowBits=="number"&&(n.server_max_window_bits=t.serverMaxWindowBits),typeof t.clientMaxWindowBits=="number"?n.client_max_window_bits=t.clientMaxWindowBits:(n.client_max_window_bits===!0||t.clientMaxWindowBits===!1)&&delete n.client_max_window_bits,n}acceptAsClient(e){if(e.length>1)throw new Error("Multiple extension negotiation responses");let t=e[0];if(!t.client_no_context_takeover)this._options.clientNoContextTakeover&&(t.client_no_context_takeover=!0);else if(this._options.clientNoContextTakeover===!1)throw new Error('Unexpected parameter "client_no_context_takeover"');if(this._options.serverNoContextTakeover&&!t.server_no_context_takeover)throw new Error('Missing parameter "server_no_context_takeover"');if(!t.client_max_window_bits)typeof this._options.clientMaxWindowBits=="number"&&(t.client_max_window_bits=this._options.clientMaxWindowBits);else if(this._options.clientMaxWindowBits===!1||typeof this._options.clientMaxWindowBits=="number"&&t.client_max_window_bits>this._options.clientMaxWindowBits)throw new Error('Unexpected or invalid parameter "client_max_window_bits"');if(typeof this._options.serverMaxWindowBits=="number"&&(!t.server_max_window_bits||t.server_max_window_bits>this._options.serverMaxWindowBits))throw new Error('Missing or invalid parameter "server_max_window_bits"');return t}normalizeParams(e){return e.forEach(t=>{Object.keys(t).forEach(n=>{let s=t[n];if(s.length>1)throw new Error(`Parameter "${n}" must have only a single value`);if(s=s[0],n==="client_max_window_bits"){if(s!==!0){if(!Bl.test(s))throw new TypeError(`Invalid value for parameter "${n}": ${s}`);s=+s}else if(!this._isServer)throw new TypeError(`Invalid value for parameter "${n}": ${s}`)}else if(n==="server_max_window_bits"){if(!Bl.test(s))throw new TypeError(`Invalid value for parameter "${n}": ${s}`);s=+s}else if(n==="client_no_context_takeover"||n==="server_no_context_takeover"){if(s!==!0)throw new TypeError(`Invalid value for parameter "${n}": ${s}`)}else throw new Error(`Unknown parameter "${n}"`);t[n]=s})}),e}decompress(e,t,n){Ps.add(s=>{this._decompress(e,t,(r,o)=>{s(),n(r,o)})})}compress(e,t,n){Ps.add(s=>{this._compress(e,t,(r,o)=>{s(),n(r,o)})})}_decompress(e,t,n){let s=this._isServer?"client":"server";if(!this._inflate){let r=`${s}_max_window_bits`,o=typeof this.params[r]!="number"?ki.Z_DEFAULT_WINDOWBITS:this.params[r];this._inflate=ki.createInflateRaw({...this._options.zlibInflateOptions,windowBits:o}),this._inflate[Is]=this,this._inflate[Nt]=0,this._inflate[$t]=[],this._inflate.on("error",Ef),this._inflate.on("data",zl)}this._inflate[Vn]=n,this._inflate.write(e),t&&this._inflate.write(bf),this._inflate.flush(()=>{let r=this._inflate[Hn];if(r){this._inflate.close(),this._inflate=null,n(r);return}let a=(t?po.concat:po.concatSlow)(this._inflate[$t],this._inflate[Nt]);this._inflate._readableState.endEmitted?(this._inflate.close(),this._inflate=null):(this._inflate[Nt]=0,this._inflate[$t]=[],t&&this.params[`${s}_no_context_takeover`]&&this._inflate.reset()),n(null,a)})}_compress(e,t,n){let s=this._isServer?"server":"client";if(!this._deflate){let r=`${s}_max_window_bits`,o=typeof this.params[r]!="number"?ki.Z_DEFAULT_WINDOWBITS:this.params[r];this._deflate=ki.createDeflateRaw({...this._options.zlibDeflateOptions,windowBits:o}),this._deflate[Nt]=0,this._deflate[$t]=[],this._deflate.on("data",Tf)}this._deflate[Vn]=n,this._deflate.write(e),this._deflate.flush(ki.Z_SYNC_FLUSH,()=>{if(!this._deflate)return;let r=po.concat(this._deflate[$t],this._deflate[Nt]);t&&(r=new Mf(r.buffer,r.byteOffset,r.length-4)),this._deflate[Vn]=null,this._deflate[Nt]=0,this._deflate[$t]=[],t&&this.params[`${s}_no_context_takeover`]&&this._deflate.reset(),n(null,r)})}};Vl.exports=mo;function Tf(i){this[$t].push(i),this[Nt]+=i.length}function zl(i){if(this[Nt]+=i.length,this[Is]._maxPayload<1||this[Nt]<=this[Is]._maxPayload){this[$t].push(i);return}this[Hn]=new RangeError("Max payload size exceeded"),this[Hn].code="WS_ERR_UNSUPPORTED_MESSAGE_LENGTH",this[Hn][kl]=1009,this.removeListener("data",zl),this.reset()}function Ef(i){if(this[Is]._inflate=null,this[Hn]){this[Vn](this[Hn]);return}i[kl]=1007,this[Vn](i)}});var Wn=Ye((mx,Ns)=>{"use strict";var{isUtf8:Hl}=de("buffer"),{hasBlob:wf}=It(),Af=[0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,1,0,1,1,1,1,1,0,0,1,1,0,1,1,0,1,1,1,1,1,1,1,1,1,1,0,0,0,0,0,0,0,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,0,0,0,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,0,1,0,1,0];function Rf(i){return i>=1e3&&i<=1014&&i!==1004&&i!==1005&&i!==1006||i>=3e3&&i<=4999}function go(i){let e=i.length,t=0;for(;t<e;)if((i[t]&128)===0)t++;else if((i[t]&224)===192){if(t+1===e||(i[t+1]&192)!==128||(i[t]&254)===192)return!1;t+=2}else if((i[t]&240)===224){if(t+2>=e||(i[t+1]&192)!==128||(i[t+2]&192)!==128||i[t]===224&&(i[t+1]&224)===128||i[t]===237&&(i[t+1]&224)===160)return!1;t+=3}else if((i[t]&248)===240){if(t+3>=e||(i[t+1]&192)!==128||(i[t+2]&192)!==128||(i[t+3]&192)!==128||i[t]===240&&(i[t+1]&240)===128||i[t]===244&&i[t+1]>143||i[t]>244)return!1;t+=4}else return!1;return!0}function Cf(i){return wf&&typeof i=="object"&&typeof i.arrayBuffer=="function"&&typeof i.type=="string"&&typeof i.stream=="function"&&(i[Symbol.toStringTag]==="Blob"||i[Symbol.toStringTag]==="File")}Ns.exports={isBlob:Cf,isValidStatusCode:Rf,isValidUTF8:go,tokenChars:Af};if(Hl)Ns.exports.isValidUTF8=function(i){return i.length<24?go(i):Hl(i)};else if(!process.env.WS_NO_UTF_8_VALIDATE)try{let i=de("utf-8-validate");Ns.exports.isValidUTF8=function(e){return e.length<32?go(e):i(e)}}catch{}});var vo=Ye((gx,$l)=>{"use strict";var{Writable:Pf}=de("stream"),Gl=Gn(),{BINARY_TYPES:If,EMPTY_BUFFER:Wl,kStatusCode:Nf,kWebSocket:Lf}=It(),{concat:_o,toArrayBuffer:Df,unmask:Uf}=Bi(),{isValidStatusCode:Of,isValidUTF8:Xl}=Wn(),zi=Buffer[Symbol.species],tt=0,ql=1,Yl=2,Zl=3,Xn=4,xo=5,Ls=6,yo=class extends Pf{constructor(e={}){super(),this._allowSynchronousEvents=e.allowSynchronousEvents!==void 0?e.allowSynchronousEvents:!0,this._binaryType=e.binaryType||If[0],this._extensions=e.extensions||{},this._isServer=!!e.isServer,this._maxBufferedChunks=e.maxBufferedChunks|0,this._maxFragments=e.maxFragments|0,this._maxPayload=e.maxPayload|0,this._skipUTF8Validation=!!e.skipUTF8Validation,this[Lf]=void 0,this._bufferedBytes=0,this._buffers=[],this._compressed=!1,this._payloadLength=0,this._mask=void 0,this._fragmented=0,this._masked=!1,this._fin=!1,this._opcode=0,this._totalPayloadLength=0,this._messageLength=0,this._numFragments=0,this._fragments=[],this._errored=!1,this._loop=!1,this._state=tt}_write(e,t,n){if(this._errored||this._opcode===8&&this._state===tt){n();return}if(this._maxBufferedChunks>0&&this._buffers.length>=this._maxBufferedChunks){n(this.createError(RangeError,"Too many buffered chunks",!1,1008,"WS_ERR_TOO_MANY_BUFFERED_PARTS"));return}this._bufferedBytes+=e.length,this._buffers.push(e),this.startLoop(n)}consume(e){if(this._bufferedBytes-=e,e===this._buffers[0].length){let n=this._buffers.shift();if(!this._fin&&!this._compressed&&this._state===Xn&&n.length!==n.buffer.byteLength){let s=Buffer.allocUnsafeSlow(e);return s.set(n),s}return n}if(e<this._buffers[0].length){let n=this._buffers[0];if(this._buffers[0]=new zi(n.buffer,n.byteOffset+e,n.length-e),!this._fin&&!this._compressed&&this._state===Xn){let s=Buffer.allocUnsafeSlow(e);return s.set(new Uint8Array(n.buffer,n.byteOffset,e)),s}return new zi(n.buffer,n.byteOffset,e)}let t;!this._fin&&!this._compressed&&this._state===Xn?t=Buffer.allocUnsafeSlow(e):t=Buffer.allocUnsafe(e);do{let n=this._buffers[0],s=t.length-e;e>=n.length?t.set(this._buffers.shift(),s):(t.set(new Uint8Array(n.buffer,n.byteOffset,e),s),this._buffers[0]=new zi(n.buffer,n.byteOffset+e,n.length-e)),e-=n.length}while(e>0);return t}startLoop(e){this._loop=!0;do switch(this._state){case tt:this.getInfo(e);break;case ql:this.getPayloadLength16(e);break;case Yl:this.getPayloadLength64(e);break;case Zl:this.getMask();break;case Xn:this.getData(e);break;case xo:case Ls:this._loop=!1;return}while(this._loop);this._errored||e()}getInfo(e){if(this._bufferedBytes<2){this._loop=!1;return}let t=this._buffers[0];if(t.length>2?(this._bufferedBytes-=2,this._buffers[0]=new zi(t.buffer,t.byteOffset+2,t.length-2)):t=this.consume(2),(t[0]&48)!==0){let s=this.createError(RangeError,"RSV2 and RSV3 must be clear",!0,1002,"WS_ERR_UNEXPECTED_RSV_2_3");e(s);return}let n=(t[0]&64)===64;if(n&&!this._extensions[Gl.extensionName]){let s=this.createError(RangeError,"RSV1 must be clear",!0,1002,"WS_ERR_UNEXPECTED_RSV_1");e(s);return}if(this._fin=(t[0]&128)===128,this._opcode=t[0]&15,this._payloadLength=t[1]&127,this._opcode===0){if(n){let s=this.createError(RangeError,"RSV1 must be clear",!0,1002,"WS_ERR_UNEXPECTED_RSV_1");e(s);return}if(!this._fragmented){let s=this.createError(RangeError,"invalid opcode 0",!0,1002,"WS_ERR_INVALID_OPCODE");e(s);return}this._opcode=this._fragmented}else if(this._opcode===1||this._opcode===2){if(this._fragmented){let s=this.createError(RangeError,`invalid opcode ${this._opcode}`,!0,1002,"WS_ERR_INVALID_OPCODE");e(s);return}this._compressed=n}else if(this._opcode>7&&this._opcode<11){if(!this._fin){let s=this.createError(RangeError,"FIN must be set",!0,1002,"WS_ERR_EXPECTED_FIN");e(s);return}if(n){let s=this.createError(RangeError,"RSV1 must be clear",!0,1002,"WS_ERR_UNEXPECTED_RSV_1");e(s);return}if(this._payloadLength>125||this._opcode===8&&this._payloadLength===1){let s=this.createError(RangeError,`invalid payload length ${this._payloadLength}`,!0,1002,"WS_ERR_INVALID_CONTROL_PAYLOAD_LENGTH");e(s);return}}else{let s=this.createError(RangeError,`invalid opcode ${this._opcode}`,!0,1002,"WS_ERR_INVALID_OPCODE");e(s);return}if(!this._fin&&!this._fragmented&&(this._fragmented=this._opcode),this._masked=(t[1]&128)===128,this._isServer){if(!this._masked){let s=this.createError(RangeError,"MASK must be set",!0,1002,"WS_ERR_EXPECTED_MASK");e(s);return}}else if(this._masked){let s=this.createError(RangeError,"MASK must be clear",!0,1002,"WS_ERR_UNEXPECTED_MASK");e(s);return}this._payloadLength===126?this._state=ql:this._payloadLength===127?this._state=Yl:this.haveLength(e)}getPayloadLength16(e){if(this._bufferedBytes<2){this._loop=!1;return}this._payloadLength=this.consume(2).readUInt16BE(0),this.haveLength(e)}getPayloadLength64(e){if(this._bufferedBytes<8){this._loop=!1;return}let t=this.consume(8),n=t.readUInt32BE(0);if(n>Math.pow(2,21)-1){let s=this.createError(RangeError,"Unsupported WebSocket frame: payload length > 2^53 - 1",!1,1009,"WS_ERR_UNSUPPORTED_DATA_PAYLOAD_LENGTH");e(s);return}this._payloadLength=n*Math.pow(2,32)+t.readUInt32BE(4),this.haveLength(e)}haveLength(e){if(this._payloadLength&&this._opcode<8&&(this._totalPayloadLength+=this._payloadLength,this._totalPayloadLength>this._maxPayload&&this._maxPayload>0)){let t=this.createError(RangeError,"Max payload size exceeded",!1,1009,"WS_ERR_UNSUPPORTED_MESSAGE_LENGTH");e(t);return}this._masked?this._state=Zl:this._state=Xn}getMask(){if(this._bufferedBytes<4){this._loop=!1;return}this._mask=this.consume(4),this._state=Xn}getData(e){let t=Wl;if(this._payloadLength){if(this._bufferedBytes<this._payloadLength){this._loop=!1;return}t=this.consume(this._payloadLength),this._masked&&(this._mask[0]|this._mask[1]|this._mask[2]|this._mask[3])!==0&&Uf(t,this._mask)}if(this._mask=void 0,this._opcode>7){this.controlMessage(t,e);return}if(this._maxFragments>0&&++this._numFragments>this._maxFragments){let n=this.createError(RangeError,"Too many message fragments",!1,1008,"WS_ERR_TOO_MANY_BUFFERED_PARTS");e(n);return}if(this._compressed){this._state=xo,this.decompress(t,e);return}t.length&&(this._messageLength=this._totalPayloadLength,this._fragments.push(t)),this.dataMessage(e)}decompress(e,t){this._extensions[Gl.extensionName].decompress(e,this._fin,(s,r)=>{if(s)return t(s);if(r.length){if(this._messageLength+=r.length,this._messageLength>this._maxPayload&&this._maxPayload>0){let o=this.createError(RangeError,"Max payload size exceeded",!1,1009,"WS_ERR_UNSUPPORTED_MESSAGE_LENGTH");t(o);return}this._fragments.push(r)}this.dataMessage(t),this._state===tt&&this.startLoop(t)})}dataMessage(e){if(!this._fin){this._state=tt;return}let t=this._messageLength,n=this._fragments;if(this._totalPayloadLength=0,this._messageLength=0,this._fragmented=0,this._numFragments=0,this._fragments=[],this._opcode===2){let s;this._binaryType==="nodebuffer"?s=_o(n,t):this._binaryType==="arraybuffer"?s=Df(_o(n,t)):this._binaryType==="blob"?s=new Blob(n):s=n,this._allowSynchronousEvents?(this.emit("message",s,!0),this._state=tt):(this._state=Ls,setImmediate(()=>{this.emit("message",s,!0),this._state=tt,this.startLoop(e)}))}else{let s=_o(n,t);if(!this._skipUTF8Validation&&!Xl(s)){let r=this.createError(Error,"invalid UTF-8 sequence",!0,1007,"WS_ERR_INVALID_UTF8");e(r);return}this._state===xo||this._allowSynchronousEvents?(this.emit("message",s,!1),this._state=tt):(this._state=Ls,setImmediate(()=>{this.emit("message",s,!1),this._state=tt,this.startLoop(e)}))}}controlMessage(e,t){if(this._opcode===8){if(e.length===0)this._loop=!1,this.emit("conclude",1005,Wl),this.end();else{let n=e.readUInt16BE(0);if(!Of(n)){let r=this.createError(RangeError,`invalid status code ${n}`,!0,1002,"WS_ERR_INVALID_CLOSE_CODE");t(r);return}let s=new zi(e.buffer,e.byteOffset+2,e.length-2);if(!this._skipUTF8Validation&&!Xl(s)){let r=this.createError(Error,"invalid UTF-8 sequence",!0,1007,"WS_ERR_INVALID_UTF8");t(r);return}this._loop=!1,this.emit("conclude",n,s),this.end()}this._state=tt;return}this._allowSynchronousEvents?(this.emit(this._opcode===9?"ping":"pong",e),this._state=tt):(this._state=Ls,setImmediate(()=>{this.emit(this._opcode===9?"ping":"pong",e),this._state=tt,this.startLoop(t)}))}createError(e,t,n,s,r){this._loop=!1,this._errored=!0;let o=new e(n?`Invalid WebSocket frame: ${t}`:t);return Error.captureStackTrace(o,this.createError),o.code=r,o[Nf]=s,o}};$l.exports=yo});var bo=Ye((xx,jl)=>{"use strict";var{Duplex:_x}=de("stream"),{randomFillSync:Ff}=de("crypto"),{types:{isUint8Array:Bf}}=de("util"),Jl=Gn(),{EMPTY_BUFFER:kf,kWebSocket:zf,NOOP:Vf}=It(),{isBlob:qn,isValidStatusCode:Hf}=Wn(),{mask:Kl,toBuffer:_n}=Bi(),nt=Symbol("kByteLength"),Gf=Buffer.alloc(4),Ds=8*1024,xn,Yn=Ds,ft=0,Wf=1,Xf=2,So=class i{constructor(e,t,n){this._extensions=t||{},n&&(this._generateMask=n,this._maskBuffer=Buffer.alloc(4)),this._socket=e,this._firstFragment=!0,this._compress=!1,this._bufferedBytes=0,this._queue=[],this._state=ft,this.onerror=Vf,this[zf]=void 0}static frame(e,t){let n,s=!1,r=2,o=!1;t.mask&&(n=t.maskBuffer||Gf,t.generateMask?t.generateMask(n):(Yn===Ds&&(xn===void 0&&(xn=Buffer.alloc(Ds)),Ff(xn,0,Ds),Yn=0),n[0]=xn[Yn++],n[1]=xn[Yn++],n[2]=xn[Yn++],n[3]=xn[Yn++]),o=(n[0]|n[1]|n[2]|n[3])===0,r=6);let a;typeof e=="string"?(!t.mask||o)&&t[nt]!==void 0?a=t[nt]:(e=Buffer.from(e),a=e.length):(a=e.length,s=t.mask&&t.readOnly&&!o);let l=a;a>=65536?(r+=8,l=127):a>125&&(r+=2,l=126);let c=Buffer.allocUnsafe(s?a+r:r);return c[0]=t.fin?t.opcode|128:t.opcode,t.rsv1&&(c[0]|=64),c[1]=l,l===126?c.writeUInt16BE(a,2):l===127&&(c[2]=c[3]=0,c.writeUIntBE(a,4,6)),t.mask?(c[1]|=128,c[r-4]=n[0],c[r-3]=n[1],c[r-2]=n[2],c[r-1]=n[3],a?o?[c,e]:s?(Kl(e,n,c,r,a),[c]):(Kl(e,n,e,0,a),[c,e]):[c]):a?[c,e]:[c]}close(e,t,n,s){let r;if(e===void 0)r=kf;else{if(typeof e!="number"||!Hf(e))throw new TypeError("First argument must be a valid error code number");if(t===void 0||!t.length)r=Buffer.allocUnsafe(2),r.writeUInt16BE(e,0);else{let a=Buffer.byteLength(t);if(a>123)throw new RangeError("The message must not be greater than 123 bytes");if(r=Buffer.allocUnsafe(2+a),r.writeUInt16BE(e,0),typeof t=="string")r.write(t,2);else if(Bf(t))r.set(t,2);else throw new TypeError("Second argument must be a string or a Uint8Array")}}let o={[nt]:r.length,fin:!0,generateMask:this._generateMask,mask:n,maskBuffer:this._maskBuffer,opcode:8,readOnly:!1,rsv1:!1};this._state!==ft?this.enqueue([this.dispatch,r,!1,o,s]):this.sendFrame(i.frame(r,o),s)}ping(e,t,n){let s,r;if(typeof e=="string"?(s=Buffer.byteLength(e),r=!1):qn(e)?(s=e.size,r=!1):(e=_n(e),s=e.length,r=_n.readOnly),s>125)throw new RangeError("The data size must not be greater than 125 bytes");let o={[nt]:s,fin:!0,generateMask:this._generateMask,mask:t,maskBuffer:this._maskBuffer,opcode:9,readOnly:r,rsv1:!1};qn(e)?this._state!==ft?this.enqueue([this.getBlobData,e,!1,o,n]):this.getBlobData(e,!1,o,n):this._state!==ft?this.enqueue([this.dispatch,e,!1,o,n]):this.sendFrame(i.frame(e,o),n)}pong(e,t,n){let s,r;if(typeof e=="string"?(s=Buffer.byteLength(e),r=!1):qn(e)?(s=e.size,r=!1):(e=_n(e),s=e.length,r=_n.readOnly),s>125)throw new RangeError("The data size must not be greater than 125 bytes");let o={[nt]:s,fin:!0,generateMask:this._generateMask,mask:t,maskBuffer:this._maskBuffer,opcode:10,readOnly:r,rsv1:!1};qn(e)?this._state!==ft?this.enqueue([this.getBlobData,e,!1,o,n]):this.getBlobData(e,!1,o,n):this._state!==ft?this.enqueue([this.dispatch,e,!1,o,n]):this.sendFrame(i.frame(e,o),n)}send(e,t,n){let s=this._extensions[Jl.extensionName],r=t.binary?2:1,o=t.compress,a,l;typeof e=="string"?(a=Buffer.byteLength(e),l=!1):qn(e)?(a=e.size,l=!1):(e=_n(e),a=e.length,l=_n.readOnly),this._firstFragment?(this._firstFragment=!1,o&&s&&s.params[s._isServer?"server_no_context_takeover":"client_no_context_takeover"]&&(o=a>=s._threshold),this._compress=o):(o=!1,r=0),t.fin&&(this._firstFragment=!0);let c={[nt]:a,fin:t.fin,generateMask:this._generateMask,mask:t.mask,maskBuffer:this._maskBuffer,opcode:r,readOnly:l,rsv1:o};qn(e)?this._state!==ft?this.enqueue([this.getBlobData,e,this._compress,c,n]):this.getBlobData(e,this._compress,c,n):this._state!==ft?this.enqueue([this.dispatch,e,this._compress,c,n]):this.dispatch(e,this._compress,c,n)}getBlobData(e,t,n,s){this._bufferedBytes+=n[nt],this._state=Xf,e.arrayBuffer().then(r=>{if(this._socket.destroyed){let a=new Error("The socket was closed while the blob was being read");process.nextTick(Mo,this,a,s);return}this._bufferedBytes-=n[nt];let o=_n(r);t?this.dispatch(o,t,n,s):(this._state=ft,this.sendFrame(i.frame(o,n),s),this.dequeue())}).catch(r=>{process.nextTick(qf,this,r,s)})}dispatch(e,t,n,s){if(!t){this.sendFrame(i.frame(e,n),s);return}let r=this._extensions[Jl.extensionName];this._bufferedBytes+=n[nt],this._state=Wf,r.compress(e,n.fin,(o,a)=>{if(this._socket.destroyed){let l=new Error("The socket was closed while data was being compressed");Mo(this,l,s);return}this._bufferedBytes-=n[nt],this._state=ft,n.readOnly=!1,this.sendFrame(i.frame(a,n),s),this.dequeue()})}dequeue(){for(;this._state===ft&&this._queue.length;){let e=this._queue.shift();this._bufferedBytes-=e[3][nt],Reflect.apply(e[0],this,e.slice(1))}}enqueue(e){this._bufferedBytes+=e[3][nt],this._queue.push(e)}sendFrame(e,t){e.length===2?(this._socket.cork(),this._socket.write(e[0]),this._socket.write(e[1],t),this._socket.uncork()):this._socket.write(e[0],t)}};jl.exports=So;function Mo(i,e,t){typeof t=="function"&&t(e);for(let n=0;n<i._queue.length;n++){let s=i._queue[n],r=s[s.length-1];typeof r=="function"&&r(e)}}function qf(i,e,t){Mo(i,e,t),i.onerror(e)}});var ac=Ye((yx,oc)=>{"use strict";var{kForOnEventAttribute:Vi,kListener:To}=It(),Ql=Symbol("kCode"),ec=Symbol("kData"),tc=Symbol("kError"),nc=Symbol("kMessage"),ic=Symbol("kReason"),Zn=Symbol("kTarget"),sc=Symbol("kType"),rc=Symbol("kWasClean"),Lt=class{constructor(e){this[Zn]=null,this[sc]=e}get target(){return this[Zn]}get type(){return this[sc]}};Object.defineProperty(Lt.prototype,"target",{enumerable:!0});Object.defineProperty(Lt.prototype,"type",{enumerable:!0});var yn=class extends Lt{constructor(e,t={}){super(e),this[Ql]=t.code===void 0?0:t.code,this[ic]=t.reason===void 0?"":t.reason,this[rc]=t.wasClean===void 0?!1:t.wasClean}get code(){return this[Ql]}get reason(){return this[ic]}get wasClean(){return this[rc]}};Object.defineProperty(yn.prototype,"code",{enumerable:!0});Object.defineProperty(yn.prototype,"reason",{enumerable:!0});Object.defineProperty(yn.prototype,"wasClean",{enumerable:!0});var $n=class extends Lt{constructor(e,t={}){super(e),this[tc]=t.error===void 0?null:t.error,this[nc]=t.message===void 0?"":t.message}get error(){return this[tc]}get message(){return this[nc]}};Object.defineProperty($n.prototype,"error",{enumerable:!0});Object.defineProperty($n.prototype,"message",{enumerable:!0});var Hi=class extends Lt{constructor(e,t={}){super(e),this[ec]=t.data===void 0?null:t.data}get data(){return this[ec]}};Object.defineProperty(Hi.prototype,"data",{enumerable:!0});var Yf={addEventListener(i,e,t={}){for(let s of this.listeners(i))if(!t[Vi]&&s[To]===e&&!s[Vi])return;let n;if(i==="message")n=function(r,o){let a=new Hi("message",{data:o?r:r.toString()});a[Zn]=this,Us(e,this,a)};else if(i==="close")n=function(r,o){let a=new yn("close",{code:r,reason:o.toString(),wasClean:this._closeFrameReceived&&this._closeFrameSent});a[Zn]=this,Us(e,this,a)};else if(i==="error")n=function(r){let o=new $n("error",{error:r,message:r.message});o[Zn]=this,Us(e,this,o)};else if(i==="open")n=function(){let r=new Lt("open");r[Zn]=this,Us(e,this,r)};else return;n[Vi]=!!t[Vi],n[To]=e,t.once?this.once(i,n):this.on(i,n)},removeEventListener(i,e){for(let t of this.listeners(i))if(t[To]===e&&!t[Vi]){this.removeListener(i,t);break}}};oc.exports={CloseEvent:yn,ErrorEvent:$n,Event:Lt,EventTarget:Yf,MessageEvent:Hi};function Us(i,e,t){typeof i=="object"&&i.handleEvent?i.handleEvent.call(i,t):i.call(e,t)}});var Os=Ye((vx,lc)=>{"use strict";var{tokenChars:Gi}=Wn();function Et(i,e,t){i[e]===void 0?i[e]=[t]:i[e].push(t)}function Zf(i){let e=Object.create(null),t=Object.create(null),n=!1,s=!1,r=!1,o,a,l=-1,c=-1,u=-1,f=0;for(;f<i.length;f++)if(c=i.charCodeAt(f),o===void 0)if(u===-1&&Gi[c]===1)l===-1&&(l=f);else if(f!==0&&(c===32||c===9))u===-1&&l!==-1&&(u=f);else if(c===59||c===44){if(l===-1)throw new SyntaxError(`Unexpected character at index ${f}`);u===-1&&(u=f);let d=i.slice(l,u);c===44?(Et(e,d,t),t=Object.create(null)):o=d,l=u=-1}else throw new SyntaxError(`Unexpected character at index ${f}`);else if(a===void 0)if(u===-1&&Gi[c]===1)l===-1&&(l=f);else if(c===32||c===9)u===-1&&l!==-1&&(u=f);else if(c===59||c===44){if(l===-1)throw new SyntaxError(`Unexpected character at index ${f}`);u===-1&&(u=f),Et(t,i.slice(l,u),!0),c===44&&(Et(e,o,t),t=Object.create(null),o=void 0),l=u=-1}else if(c===61&&l!==-1&&u===-1)a=i.slice(l,f),l=u=-1;else throw new SyntaxError(`Unexpected character at index ${f}`);else if(s){if(Gi[c]!==1)throw new SyntaxError(`Unexpected character at index ${f}`);l===-1?l=f:n||(n=!0),s=!1}else if(r)if(Gi[c]===1)l===-1&&(l=f);else if(c===34&&l!==-1)r=!1,u=f;else if(c===92)s=!0;else throw new SyntaxError(`Unexpected character at index ${f}`);else if(c===34&&i.charCodeAt(f-1)===61)r=!0;else if(u===-1&&Gi[c]===1)l===-1&&(l=f);else if(l!==-1&&(c===32||c===9))u===-1&&(u=f);else if(c===59||c===44){if(l===-1)throw new SyntaxError(`Unexpected character at index ${f}`);u===-1&&(u=f);let d=i.slice(l,u);n&&(d=d.replace(/\\/g,""),n=!1),Et(t,a,d),c===44&&(Et(e,o,t),t=Object.create(null),o=void 0),a=void 0,l=u=-1}else throw new SyntaxError(`Unexpected character at index ${f}`);if(l===-1||r||c===32||c===9)throw new SyntaxError("Unexpected end of input");u===-1&&(u=f);let h=i.slice(l,u);return o===void 0?Et(e,h,t):(a===void 0?Et(t,h,!0):n?Et(t,a,h.replace(/\\/g,"")):Et(t,a,h),Et(e,o,t)),e}function $f(i){return Object.keys(i).map(e=>{let t=i[e];return Array.isArray(t)||(t=[t]),t.map(n=>[e].concat(Object.keys(n).map(s=>{let r=n[s];return Array.isArray(r)||(r=[r]),r.map(o=>o===!0?s:`${s}=${o}`).join("; ")})).join("; ")).join(", ")}).join(", ")}lc.exports={format:$f,parse:Zf}});var ks=Ye((bx,yc)=>{"use strict";var Jf=de("events"),Kf=de("https"),jf=de("http"),fc=de("net"),cc=de("querystring"),Qf=de("tls"),{randomBytes:ed,createHash:td}=de("crypto"),{Duplex:Sx,Readable:Mx}=de("stream"),{URL:Fs}=de("url"),Jt=Gn(),nd=vo(),id=bo(),{isBlob:sd}=Wn(),{BINARY_TYPES:uc,CLOSE_TIMEOUT:rd,EMPTY_BUFFER:Wi,GUID:od,kForOnEventAttribute:Eo,kListener:ad,kStatusCode:ld,kWebSocket:Ee,NOOP:cd}=It(),{EventTarget:{addEventListener:ud,removeEventListener:hd}}=ac(),{format:fd,parse:dd}=Os(),{toBuffer:pd}=Bi(),Xi=Symbol("kAborted"),wo=[8,13],Dt=["CONNECTING","OPEN","CLOSING","CLOSED"],md=/^[!#$%&'*+\-.0-9A-Z^_`|a-z~]+$/,ce=class i extends Jf{constructor(e,t,n){super(),this._binaryType=uc[0],this._closeCode=1006,this._closeFrameReceived=!1,this._closeFrameSent=!1,this._closeMessage=Wi,this._closeTimer=null,this._errorEmitted=!1,this._extensions={},this._paused=!1,this._protocol="",this._readyState=i.CONNECTING,this._receiver=null,this._sender=null,this._socket=null,e!==null?(this._bufferedAmount=0,this._isServer=!1,this._redirects=0,t===void 0?!n||n.protocols===void 0?t=[]:Array.isArray(n.protocols)?t=n.protocols:t=[n.protocols]:Array.isArray(t)||(typeof t=="object"&&t!==null?(n=t,n.protocols===void 0?t=[]:Array.isArray(n.protocols)?t=n.protocols:t=[n.protocols]):t=[t]),n=dc(this,e,t,n)):this._isServer=!0,n.autoPong&&(this._autoPong=!0,this._autoPongComplete=()=>bd(this),this._pendingAutoPongs=0,this._maxPendingAutoPongs=n.maxPendingAutoPongs|0),this._closeTimeout=n.closeTimeout}get binaryType(){return this._binaryType}set binaryType(e){uc.includes(e)&&(this._binaryType=e,this._receiver&&(this._receiver._binaryType=e))}get bufferedAmount(){return this._socket?this._socket._writableState.length+this._sender._bufferedBytes:this._bufferedAmount}get extensions(){return Object.keys(this._extensions).join()}get isPaused(){return this._paused}get onclose(){return null}get onerror(){return null}get onopen(){return null}get onmessage(){return null}get protocol(){return this._protocol}get readyState(){return this._readyState}get url(){return this._url}setSocket(e,t,n){let s=new nd({allowSynchronousEvents:n.allowSynchronousEvents,binaryType:this.binaryType,extensions:this._extensions,isServer:this._isServer,maxBufferedChunks:n.maxBufferedChunks,maxFragments:n.maxFragments,maxPayload:n.maxPayload,skipUTF8Validation:n.skipUTF8Validation}),r=new id(e,this._extensions,n.generateMask);this._receiver=s,this._sender=r,this._socket=e,s[Ee]=this,r[Ee]=this,e[Ee]=this,s.on("conclude",xd),s.on("drain",yd),s.on("error",vd),s.on("message",Sd),s.on("ping",Md),s.on("pong",Td),r.onerror=Ed,e.setTimeout&&e.setTimeout(0),e.setNoDelay&&e.setNoDelay(),t.length>0&&e.unshift(t),e.on("close",gc),e.on("data",Bs),e.on("end",_c),e.on("error",xc),this._readyState=i.OPEN,this.emit("open")}emitClose(){if(!this._socket){this._readyState=i.CLOSED,this.emit("close",this._closeCode,this._closeMessage);return}this._extensions[Jt.extensionName]&&this._extensions[Jt.extensionName].cleanup(),this._receiver.removeAllListeners(),this._readyState=i.CLOSED,this.emit("close",this._closeCode,this._closeMessage)}close(e,t){if(this.readyState!==i.CLOSED){if(this.readyState===i.CONNECTING){qe(this,this._req,"WebSocket was closed before the connection was established");return}if(this.readyState===i.CLOSING){this._closeFrameSent&&(this._closeFrameReceived||this._receiver._writableState.errorEmitted)&&this._socket.end();return}this._sender.close(e,t,!this._isServer,n=>{n||(this._closeFrameSent=!0,(this._closeFrameReceived||this._receiver._writableState.errorEmitted)&&this._socket.end())}),this._readyState=i.CLOSING,mc(this)}}pause(){this.readyState===i.CONNECTING||this.readyState===i.CLOSED||(this._paused=!0,this._socket.pause())}ping(e,t,n){if(this.readyState===i.CONNECTING)throw new Error("WebSocket is not open: readyState 0 (CONNECTING)");if(typeof e=="function"?(n=e,e=t=void 0):typeof t=="function"&&(n=t,t=void 0),typeof e=="number"&&(e=e.toString()),this.readyState!==i.OPEN){Ao(this,e,n);return}t===void 0&&(t=!this._isServer),this._sender.ping(e||Wi,t,n)}pong(e,t,n){if(this.readyState===i.CONNECTING)throw new Error("WebSocket is not open: readyState 0 (CONNECTING)");if(typeof e=="function"?(n=e,e=t=void 0):typeof t=="function"&&(n=t,t=void 0),typeof e=="number"&&(e=e.toString()),this.readyState!==i.OPEN){Ao(this,e,n);return}t===void 0&&(t=!this._isServer),this._sender.pong(e||Wi,t,n)}resume(){this.readyState===i.CONNECTING||this.readyState===i.CLOSED||(this._paused=!1,this._receiver._writableState.needDrain||this._socket.resume())}send(e,t,n){if(this.readyState===i.CONNECTING)throw new Error("WebSocket is not open: readyState 0 (CONNECTING)");if(typeof t=="function"&&(n=t,t={}),typeof e=="number"&&(e=e.toString()),this.readyState!==i.OPEN){Ao(this,e,n);return}let s={binary:typeof e!="string",mask:!this._isServer,compress:!0,fin:!0,...t};this._extensions[Jt.extensionName]||(s.compress=!1),this._sender.send(e||Wi,s,n)}terminate(){if(this.readyState!==i.CLOSED){if(this.readyState===i.CONNECTING){qe(this,this._req,"WebSocket was closed before the connection was established");return}this._socket&&(this._readyState=i.CLOSING,this._socket.destroy())}}};Object.defineProperty(ce,"CONNECTING",{enumerable:!0,value:Dt.indexOf("CONNECTING")});Object.defineProperty(ce.prototype,"CONNECTING",{enumerable:!0,value:Dt.indexOf("CONNECTING")});Object.defineProperty(ce,"OPEN",{enumerable:!0,value:Dt.indexOf("OPEN")});Object.defineProperty(ce.prototype,"OPEN",{enumerable:!0,value:Dt.indexOf("OPEN")});Object.defineProperty(ce,"CLOSING",{enumerable:!0,value:Dt.indexOf("CLOSING")});Object.defineProperty(ce.prototype,"CLOSING",{enumerable:!0,value:Dt.indexOf("CLOSING")});Object.defineProperty(ce,"CLOSED",{enumerable:!0,value:Dt.indexOf("CLOSED")});Object.defineProperty(ce.prototype,"CLOSED",{enumerable:!0,value:Dt.indexOf("CLOSED")});["binaryType","bufferedAmount","extensions","isPaused","protocol","readyState","url"].forEach(i=>{Object.defineProperty(ce.prototype,i,{enumerable:!0})});["open","error","close","message"].forEach(i=>{Object.defineProperty(ce.prototype,`on${i}`,{enumerable:!0,get(){for(let e of this.listeners(i))if(e[Eo])return e[ad];return null},set(e){for(let t of this.listeners(i))if(t[Eo]){this.removeListener(i,t);break}typeof e=="function"&&this.addEventListener(i,e,{[Eo]:!0})}})});ce.prototype.addEventListener=ud;ce.prototype.removeEventListener=hd;yc.exports=ce;function dc(i,e,t,n){let s={allowSynchronousEvents:!0,autoPong:!0,closeTimeout:rd,protocolVersion:wo[1],maxBufferedChunks:262144,maxFragments:16384,maxPayload:104857600,maxPendingAutoPongs:60,skipUTF8Validation:!1,perMessageDeflate:!0,followRedirects:!1,maxRedirects:10,...n,socketPath:void 0,hostname:void 0,protocol:void 0,protocols:void 0,timeout:void 0,method:"GET",host:void 0,path:void 0,port:void 0};if(!wo.includes(s.protocolVersion))throw new RangeError(`Unsupported protocol version: ${s.protocolVersion} (supported versions: ${wo.join(", ")})`);let r;if(e instanceof Fs)r=e;else try{r=new Fs(e)}catch{throw new SyntaxError(`Invalid URL: ${e}`)}(r.protocol==="http:"||r.protocol==="https:")&&(r=new Fs(r),r.protocol=r.protocol==="http:"?"ws:":"wss:"),i._url=r.href;let o=r.protocol==="wss:",a=r.protocol==="ws+unix:",l;if(r.protocol!=="ws:"&&!o&&!a?l=`The URL's protocol must be one of "ws:", "wss:", "http:", "https:", or "ws+unix:"`:a&&!r.pathname?l="The URL's pathname is empty":r.hash&&(l="The URL contains a fragment identifier"),l){let m=new SyntaxError(l);if(i._redirects===0)throw m;qi(i,m);return}let c=o?443:80,u=ed(16).toString("base64"),f=o?Kf.request:jf.request,h=new Set,d;if(s.createConnection=s.createConnection||(o?_d:gd),s.defaultPort=s.defaultPort||c,s.port=r.port||c,s.host=r.hostname.startsWith("[")?r.hostname.slice(1,-1):r.hostname,s.headers={...s.headers,"Sec-WebSocket-Version":s.protocolVersion,"Sec-WebSocket-Key":u,Connection:"Upgrade",Upgrade:"websocket"},s.path=r.pathname+r.search,s.timeout=s.handshakeTimeout,s.perMessageDeflate&&(d=new Jt({...s.perMessageDeflate,isServer:!1,maxPayload:s.maxPayload}),s.headers["Sec-WebSocket-Extensions"]=fd({[Jt.extensionName]:d.offer()})),t.length){for(let m of t){if(typeof m!="string"||!md.test(m)||h.has(m))throw new SyntaxError("An invalid or duplicated subprotocol was specified");h.add(m)}s.headers["Sec-WebSocket-Protocol"]=t.join(",")}if(s.origin&&(s.protocolVersion<13?s.headers["Sec-WebSocket-Origin"]=s.origin:s.headers.Origin=s.origin),r.username||r.password){let m=cc.unescape(r.username),g=cc.unescape(r.password);s.auth=`${m}:${g}`}if(a){let m=s.path.indexOf(":");m===-1?(s.socketPath=s.path,s.path=""):(s.socketPath=s.path.slice(0,m),s.path=s.path.slice(m+1))}let p;if(s.followRedirects){if(i._redirects===0){i._originalIpc=a,i._originalSecure=o,i._originalHostOrSocketPath=a?s.socketPath:r.host;let m=n&&n.headers;if(n={...n,headers:{}},m)for(let[g,_]of Object.entries(m))n.headers[g.toLowerCase()]=_}else if(i.listenerCount("redirect")===0){let m=a?i._originalIpc?s.socketPath===i._originalHostOrSocketPath:!1:i._originalIpc?!1:r.host===i._originalHostOrSocketPath;(!m||i._originalSecure&&!o)&&(delete s.headers.authorization,delete s.headers.cookie,m||delete s.headers.host,s.auth=void 0)}s.auth&&!n.headers.authorization&&(n.headers.authorization="Basic "+Buffer.from(s.auth).toString("base64"));try{p=i._req=f(s)}catch(m){if(i._redirects===0)throw m;qi(i,m);return}i._redirects&&i.emit("redirect",i.url,p)}else p=i._req=f(s);return s.timeout&&p.on("timeout",()=>{qe(i,p,"Opening handshake has timed out")}),p.on("error",m=>{p===null||p[Xi]||(p=i._req=null,qi(i,m))}),p.on("information",m=>{p[Xi]||qe(i,p,`Unexpected server response: ${m.statusCode}`)}),p.on("response",m=>{if(p[Xi])return;let g=m.headers.location,_=m.statusCode;if(g&&s.followRedirects&&_>=300&&_<400){if(++i._redirects>s.maxRedirects){qe(i,p,"Maximum redirects exceeded");return}p.abort();let x;try{x=new Fs(g,e)}catch{let y=new SyntaxError(`Invalid URL: ${g}`);qi(i,y);return}dc(i,x,t,n)}else i.emit("unexpected-response",p,m)||qe(i,p,`Unexpected server response: ${m.statusCode}`)}),p.on("upgrade",(m,g,_)=>{if(p[Xi]||(i.emit("upgrade",m),i.readyState!==ce.CONNECTING))return;p=i._req=null;let x=m.headers.upgrade;if(x===void 0||x.toLowerCase()!=="websocket"){qe(i,g,"Invalid Upgrade header");return}let v=td("sha1").update(u+od).digest("base64");if(m.headers["sec-websocket-accept"]!==v){qe(i,g,"Invalid Sec-WebSocket-Accept header");return}let y=m.headers["sec-websocket-protocol"],S;if(y!==void 0?h.size?h.has(y)||(S="Server sent an invalid subprotocol"):S="Server sent a subprotocol but none was requested":h.size&&(S="Server sent no subprotocol"),S){qe(i,g,S);return}y&&(i._protocol=y);let A=m.headers["sec-websocket-extensions"];if(A!==void 0){if(!d){qe(i,g,"Server sent a Sec-WebSocket-Extensions header but no extension was requested");return}let T;try{T=dd(A)}catch{qe(i,g,"Invalid Sec-WebSocket-Extensions header");return}let M=Object.keys(T);if(M.length!==1||M[0]!==Jt.extensionName){qe(i,g,"Server indicated an extension that was not requested");return}try{d.accept(T[Jt.extensionName])}catch{qe(i,g,"Invalid Sec-WebSocket-Extensions header");return}i._extensions[Jt.extensionName]=d}i.setSocket(g,_,{allowSynchronousEvents:s.allowSynchronousEvents,generateMask:s.generateMask,maxBufferedChunks:s.maxBufferedChunks,maxFragments:s.maxFragments,maxPayload:s.maxPayload,skipUTF8Validation:s.skipUTF8Validation})}),s.finishRequest?s.finishRequest(p,i):p.end(),s}function qi(i,e){i._readyState=ce.CLOSING,i._errorEmitted=!0,i.emit("error",e),i.emitClose()}function gd(i){return i.path=i.socketPath,fc.connect(i)}function _d(i){return i.path=void 0,!i.servername&&i.servername!==""&&(i.servername=fc.isIP(i.host)?"":i.host),Qf.connect(i)}function qe(i,e,t){i._readyState=ce.CLOSING;let n=new Error(t);Error.captureStackTrace(n,qe),e.setHeader?(e[Xi]=!0,e.abort(),e.socket&&!e.socket.destroyed&&e.socket.destroy(),process.nextTick(qi,i,n)):(e.destroy(n),e.once("error",i.emit.bind(i,"error")),e.once("close",i.emitClose.bind(i)))}function Ao(i,e,t){if(e){let n=sd(e)?e.size:pd(e).length;i._socket?i._sender._bufferedBytes+=n:i._bufferedAmount+=n}if(t){let n=new Error(`WebSocket is not open: readyState ${i.readyState} (${Dt[i.readyState]})`);process.nextTick(t,n)}}function xd(i,e){let t=this[Ee];t._closeFrameReceived=!0,t._closeCode=i,e.length===0?t._closeMessage=Wi:(t._closeMessage=Buffer.allocUnsafeSlow(e.length),t._closeMessage.set(e)),t._socket[Ee]!==void 0&&(t._socket.removeListener("data",Bs),process.nextTick(pc,t._socket),i===1005?t.close():t.close(i,e))}function yd(){let i=this[Ee];i.isPaused||i._socket.resume()}function vd(i){let e=this[Ee];e._socket[Ee]!==void 0&&(e._socket.removeListener("data",Bs),process.nextTick(pc,e._socket),e.close(i[ld])),e._errorEmitted||(e._errorEmitted=!0,e.emit("error",i))}function hc(){this[Ee].emitClose()}function Sd(i,e){this[Ee].emit("message",i,e)}function Md(i){let e=this[Ee];e._autoPong&&e.readyState===ce.OPEN&&(e._maxPendingAutoPongs>0&&e._pendingAutoPongs>=e._maxPendingAutoPongs?e.terminate():(e._pendingAutoPongs++,e.pong(i,!this._isServer,e._autoPongComplete))),e.emit("ping",i)}function bd(i){i._pendingAutoPongs--}function Td(i){this[Ee].emit("pong",i)}function pc(i){i.resume()}function Ed(i){let e=this[Ee];e.readyState!==ce.CLOSED&&(e.readyState===ce.OPEN&&(e._readyState=ce.CLOSING,mc(e)),this._socket.end(),e._errorEmitted||(e._errorEmitted=!0,e.emit("error",i)))}function mc(i){i._closeTimer=setTimeout(i._socket.destroy.bind(i._socket),i._closeTimeout)}function gc(){let i=this[Ee];if(this.removeListener("close",gc),this.removeListener("data",Bs),this.removeListener("end",_c),i._readyState=ce.CLOSING,!this._readableState.endEmitted&&!i._closeFrameReceived&&!i._receiver._writableState.errorEmitted&&this._readableState.length!==0){let e=this.read(this._readableState.length);i._receiver.write(e)}i._receiver.end(),this[Ee]=void 0,clearTimeout(i._closeTimer),i._receiver._writableState.finished||i._receiver._writableState.errorEmitted?i.emitClose():(i._receiver.on("error",hc),i._receiver.on("finish",hc))}function Bs(i){this[Ee]._receiver.write(i)||this.pause()}function _c(){let i=this[Ee];i._readyState=ce.CLOSING,i._receiver.end(),this.end()}function xc(){let i=this[Ee];this.removeListener("error",xc),this.on("error",cd),i&&(i._readyState=ce.CLOSING,this.destroy())}});var bc=Ye((Ex,Mc)=>{"use strict";var Tx=ks(),{Duplex:wd}=de("stream");function vc(i){i.emit("close")}function Ad(){!this.destroyed&&this._writableState.finished&&this.destroy()}function Sc(i){this.removeListener("error",Sc),this.destroy(),this.listenerCount("error")===0&&this.emit("error",i)}function Rd(i,e){let t=!0,n=new wd({...e,autoDestroy:!1,emitClose:!1,objectMode:!1,writableObjectMode:!1});return i.on("message",function(r,o){let a=!o&&n._readableState.objectMode?r.toString():r;n.push(a)||i.pause()}),i.once("error",function(r){n.destroyed||(t=!1,n.destroy(r))}),i.once("close",function(){n.destroyed||n.push(null)}),n._destroy=function(s,r){if(i.readyState===i.CLOSED){r(s),process.nextTick(vc,n);return}let o=!1;i.once("error",function(l){o=!0,r(l)}),i.once("close",function(){o||r(s),process.nextTick(vc,n)}),t&&i.terminate()},n._final=function(s){if(i.readyState===i.CONNECTING){i.once("open",function(){n._final(s)});return}i._socket!==null&&(i._socket._writableState.finished?(s(),n._readableState.endEmitted&&n.destroy()):(i._socket.once("finish",function(){s()}),i.close()))},n._read=function(){i.isPaused&&i.resume()},n._write=function(s,r,o){if(i.readyState===i.CONNECTING){i.once("open",function(){n._write(s,r,o)});return}i.send(s,o)},n.on("end",Ad),n.on("error",Sc),n}Mc.exports=Rd});var Ro=Ye((wx,Tc)=>{"use strict";var{tokenChars:Cd}=Wn();function Pd(i){let e=new Set,t=-1,n=-1,s=0;for(s;s<i.length;s++){let o=i.charCodeAt(s);if(n===-1&&Cd[o]===1)t===-1&&(t=s);else if(s!==0&&(o===32||o===9))n===-1&&t!==-1&&(n=s);else if(o===44){if(t===-1)throw new SyntaxError(`Unexpected character at index ${s}`);n===-1&&(n=s);let a=i.slice(t,n);if(e.has(a))throw new SyntaxError(`The "${a}" subprotocol is duplicated`);e.add(a),t=n=-1}else throw new SyntaxError(`Unexpected character at index ${s}`)}if(t===-1||n!==-1)throw new SyntaxError("Unexpected end of input");let r=i.slice(t,s);if(e.has(r))throw new SyntaxError(`The "${r}" subprotocol is duplicated`);return e.add(r),e}Tc.exports={parse:Pd}});var Ic=Ye((Rx,Pc)=>{"use strict";var Id=de("events"),zs=de("http"),{Duplex:Ax}=de("stream"),{createHash:Nd}=de("crypto"),Ec=Os(),vn=Gn(),Ld=Ro(),Dd=ks(),{CLOSE_TIMEOUT:Ud,GUID:Od,kWebSocket:Fd}=It(),Bd=/^[+/0-9A-Za-z]{22}==$/,wc=0,Ac=1,Cc=2,Co=class extends Id{constructor(e,t){if(super(),e={allowSynchronousEvents:!0,autoPong:!0,maxBufferedChunks:256*1024,maxFragments:16*1024,maxPayload:100*1024*1024,maxPendingAutoPongs:60,skipUTF8Validation:!1,perMessageDeflate:!1,handleProtocols:null,clientTracking:!0,closeTimeout:Ud,verifyClient:null,noServer:!1,backlog:null,server:null,host:null,path:null,port:null,WebSocket:Dd,...e},e.port==null&&!e.server&&!e.noServer||e.port!=null&&(e.server||e.noServer)||e.server&&e.noServer)throw new TypeError('One and only one of the "port", "server", or "noServer" options must be specified');if(e.port!=null?(this._server=zs.createServer((n,s)=>{let r=zs.STATUS_CODES[426];s.writeHead(426,{Connection:"Upgrade","Content-Length":r.length,"Content-Type":"text/plain",Upgrade:"websocket"}),s.end(r)}),this._server.listen(e.port,e.host,e.backlog,t)):e.server&&(this._server=e.server),this._server){let n=this.emit.bind(this,"connection");this._removeListeners=kd(this._server,{listening:this.emit.bind(this,"listening"),error:this.emit.bind(this,"error"),upgrade:(s,r,o)=>{this.handleUpgrade(s,r,o,n)}})}e.perMessageDeflate===!0&&(e.perMessageDeflate={}),e.clientTracking&&(this.clients=new Set,this._shouldEmitClose=!1),this.options=e,this._state=wc}address(){if(this.options.noServer)throw new Error('The server is operating in "noServer" mode');return this._server?this._server.address():null}close(e){if(this._state===Cc){e&&this.once("close",()=>{e(new Error("The server is not running"))}),process.nextTick(Yi,this);return}if(e&&this.once("close",e),this._state!==Ac)if(this._state=Ac,this.options.noServer||this.options.server)this._server&&(this._removeListeners(),this._removeListeners=this._server=null),this.clients?this.clients.size?this._shouldEmitClose=!0:process.nextTick(Yi,this):process.nextTick(Yi,this);else{let t=this._server;this._removeListeners(),this._removeListeners=this._server=null,t.close(()=>{Yi(this)})}}shouldHandle(e){if(this.options.path){let t=e.url.indexOf("?");if((t!==-1?e.url.slice(0,t):e.url)!==this.options.path)return!1}return!0}handleUpgrade(e,t,n,s){t.on("error",Rc);let r=e.headers["sec-websocket-key"],o=e.headers.upgrade,a=e.headers["sec-websocket-version"];if(e.method!=="GET"){Sn(this,e,t,405,"Invalid HTTP method",{Allow:"GET"});return}if(o===void 0||o.toLowerCase()!=="websocket"){Sn(this,e,t,400,"Invalid Upgrade header");return}if(r===void 0||!Bd.test(r)){Sn(this,e,t,400,"Missing or invalid Sec-WebSocket-Key header");return}if(a!=="13"&&a!=="8"){Sn(this,e,t,400,"Missing or invalid Sec-WebSocket-Version header",{"Sec-WebSocket-Version":"13, 8"});return}if(!this.shouldHandle(e)){Zi(t,400);return}let l=e.headers["sec-websocket-protocol"],c=new Set;if(l!==void 0)try{c=Ld.parse(l)}catch{Sn(this,e,t,400,"Invalid Sec-WebSocket-Protocol header");return}let u=e.headers["sec-websocket-extensions"],f={};if(this.options.perMessageDeflate&&u!==void 0){let h=new vn({...this.options.perMessageDeflate,isServer:!0,maxPayload:this.options.maxPayload});try{let d=Ec.parse(u);d[vn.extensionName]&&(h.accept(d[vn.extensionName]),f[vn.extensionName]=h)}catch{Sn(this,e,t,400,"Invalid or unacceptable Sec-WebSocket-Extensions header");return}}if(this.options.verifyClient){let h={origin:e.headers[`${a==="8"?"sec-websocket-origin":"origin"}`],secure:!!(e.socket.authorized||e.socket.encrypted),req:e};if(this.options.verifyClient.length===2){this.options.verifyClient(h,(d,p,m,g)=>{if(!d)return Zi(t,p||401,m,g);this.completeUpgrade(f,r,c,e,t,n,s)});return}if(!this.options.verifyClient(h))return Zi(t,401)}this.completeUpgrade(f,r,c,e,t,n,s)}completeUpgrade(e,t,n,s,r,o,a){if(!r.readable||!r.writable)return r.destroy();if(r[Fd])throw new Error("server.handleUpgrade() was called more than once with the same socket, possibly due to a misconfiguration");if(this._state>wc)return Zi(r,503);let c=["HTTP/1.1 101 Switching Protocols","Upgrade: websocket","Connection: Upgrade",`Sec-WebSocket-Accept: ${Nd("sha1").update(t+Od).digest("base64")}`],u=new this.options.WebSocket(null,void 0,this.options);if(n.size){let f=this.options.handleProtocols?this.options.handleProtocols(n,s):n.values().next().value;f&&(c.push(`Sec-WebSocket-Protocol: ${f}`),u._protocol=f)}if(e[vn.extensionName]){let f=e[vn.extensionName].params,h=Ec.format({[vn.extensionName]:[f]});c.push(`Sec-WebSocket-Extensions: ${h}`),u._extensions=e}this.emit("headers",c,s),r.write(c.concat(`\r
`).join(`\r
`)),r.removeListener("error",Rc),u.setSocket(r,o,{allowSynchronousEvents:this.options.allowSynchronousEvents,maxBufferedChunks:this.options.maxBufferedChunks,maxFragments:this.options.maxFragments,maxPayload:this.options.maxPayload,skipUTF8Validation:this.options.skipUTF8Validation}),this.clients&&(this.clients.add(u),u.on("close",()=>{this.clients.delete(u),this._shouldEmitClose&&!this.clients.size&&process.nextTick(Yi,this)})),a(u,s)}};Pc.exports=Co;function kd(i,e){for(let t of Object.keys(e))i.on(t,e[t]);return function(){for(let n of Object.keys(e))i.removeListener(n,e[n])}}function Yi(i){i._state=Cc,i.emit("close")}function Rc(){this.destroy()}function Zi(i,e,t,n){t=t||zs.STATUS_CODES[e],n={Connection:"close","Content-Type":"text/html","Content-Length":Buffer.byteLength(t),...n},i.once("finish",i.destroy),i.end(`HTTP/1.1 ${e} ${zs.STATUS_CODES[e]}\r
`+Object.keys(n).map(s=>`${s}: ${n[s]}`).join(`\r
`)+`\r
\r
`+t)}function Sn(i,e,t,n,s,r){if(i.listenerCount("wsClientError")){let o=new Error(s);Error.captureStackTrace(o,Sn),i.emit("wsClientError",o,t,e)}else Zi(t,n,s,r)}});import $_ from"node:http";import Tl from"node:fs";import Bn from"node:path";import{fileURLToPath as J_}from"node:url";var zd=Zt(bc(),1),Vd=Zt(Os(),1),Hd=Zt(Gn(),1),Gd=Zt(vo(),1),Wd=Zt(bo(),1),Xd=Zt(Ro(),1),qd=Zt(ks(),1),Po=Zt(Ic(),1);import{DatabaseSync as Yd}from"node:sqlite";import Zd from"node:fs";import $d from"node:path";function Nc(i){Zd.mkdirSync(i,{recursive:!0});let e=new Yd($d.join(i,"tdm.sqlite"));e.exec(`
    PRAGMA journal_mode = WAL;
    PRAGMA foreign_keys = ON;
    CREATE TABLE IF NOT EXISTS users (
      id INTEGER PRIMARY KEY AUTOINCREMENT,
      username TEXT NOT NULL UNIQUE,
      pass TEXT NOT NULL,                -- scrypt: N$r$p$salt$hash (hex)
      display TEXT NOT NULL,
      dob TEXT NOT NULL,                 -- ng\xE0y sinh: ch\u1EC9 m\xE1y ch\u1EE7 gi\u1EEF, kh\xF4ng g\u1EEDi cho ng\u01B0\u1EDDi ch\u01A1i kh\xE1c
      agegrp TEXT NOT NULL,              -- 'teen' (13-17 l\xFAc t\u1EA1o) ho\u1EB7c 'adult'
      coins INTEGER NOT NULL DEFAULT 0,
      save TEXT NOT NULL DEFAULT '{}',
      avatar BLOB, avatar_type TEXT, avatar_ver INTEGER NOT NULL DEFAULT 0,
      banned INTEGER NOT NULL DEFAULT 0, ban_reason TEXT,
      created INTEGER NOT NULL, last_seen INTEGER NOT NULL DEFAULT 0,
      games INTEGER NOT NULL DEFAULT 0, wins INTEGER NOT NULL DEFAULT 0
    );
    CREATE TABLE IF NOT EXISTS sessions (
      token TEXT PRIMARY KEY,            -- sha256 c\u1EE7a m\xE3 phi\xEAn, kh\xF4ng l\u01B0u m\xE3 g\u1ED1c
      user_id INTEGER NOT NULL REFERENCES users(id) ON DELETE CASCADE,
      expires INTEGER NOT NULL
    );
    CREATE INDEX IF NOT EXISTS sessions_user ON sessions(user_id);
    CREATE TABLE IF NOT EXISTS friends (
      a INTEGER NOT NULL REFERENCES users(id) ON DELETE CASCADE,   -- ng\u01B0\u1EDDi g\u1EEDi l\u1EDDi m\u1EDDi
      b INTEGER NOT NULL REFERENCES users(id) ON DELETE CASCADE,
      ok INTEGER NOT NULL DEFAULT 0,     -- 0 \u0111ang ch\u1EDD, 1 \u0111\xE3 l\xE0 b\u1EA1n
      created INTEGER NOT NULL,
      PRIMARY KEY (a, b)
    );
    CREATE INDEX IF NOT EXISTS friends_b ON friends(b);
    CREATE TABLE IF NOT EXISTS blocks (
      user_id INTEGER NOT NULL REFERENCES users(id) ON DELETE CASCADE,
      blocked INTEGER NOT NULL REFERENCES users(id) ON DELETE CASCADE,
      created INTEGER NOT NULL,
      PRIMARY KEY (user_id, blocked)
    );
    CREATE TABLE IF NOT EXISTS reports (
      id INTEGER PRIMARY KEY AUTOINCREMENT,
      reporter INTEGER NOT NULL, target INTEGER NOT NULL,
      reason TEXT NOT NULL, note TEXT, context TEXT,
      created INTEGER NOT NULL, handled INTEGER NOT NULL DEFAULT 0
    );
  `);let t={},n=(s,r)=>{t[s]=e.prepare(r)};return n("userByName","SELECT * FROM users WHERE username = ?"),n("userById","SELECT * FROM users WHERE id = ?"),n("addUser","INSERT INTO users (username, pass, display, dob, agegrp, save, created, last_seen) VALUES (?, ?, ?, ?, ?, ?, ?, ?)"),n("setSave","UPDATE users SET save = ? WHERE id = ?"),n("setDisplay","UPDATE users SET display = ? WHERE id = ?"),n("setPass","UPDATE users SET pass = ? WHERE id = ?"),n("addCoins","UPDATE users SET coins = coins + ?, games = games + 1, wins = wins + ? WHERE id = ?"),n("seen","UPDATE users SET last_seen = ? WHERE id = ?"),n("setAvatar","UPDATE users SET avatar = ?, avatar_type = ?, avatar_ver = avatar_ver + 1 WHERE id = ?"),n("clearAvatar","UPDATE users SET avatar = NULL, avatar_type = NULL, avatar_ver = avatar_ver + 1 WHERE id = ?"),n("getAvatar","SELECT avatar, avatar_type, avatar_ver FROM users WHERE id = ?"),n("ban","UPDATE users SET banned = 1, ban_reason = ? WHERE id = ?"),n("unban","UPDATE users SET banned = 0, ban_reason = NULL WHERE id = ?"),n("addSession","INSERT INTO sessions (token, user_id, expires) VALUES (?, ?, ?)"),n("session","SELECT * FROM sessions WHERE token = ?"),n("delSession","DELETE FROM sessions WHERE token = ?"),n("delSessionsOf","DELETE FROM sessions WHERE user_id = ?"),n("cleanSessions","DELETE FROM sessions WHERE expires < ?"),n("friendRow","SELECT * FROM friends WHERE (a = ? AND b = ?) OR (a = ? AND b = ?)"),n("addFriendReq","INSERT OR IGNORE INTO friends (a, b, ok, created) VALUES (?, ?, 0, ?)"),n("acceptFriend","UPDATE friends SET ok = 1 WHERE a = ? AND b = ?"),n("delFriend","DELETE FROM friends WHERE (a = ? AND b = ?) OR (a = ? AND b = ?)"),n("friendsOf","SELECT f.a, f.b, f.ok, u.id, u.display, u.avatar_ver FROM friends f JOIN users u ON u.id = CASE WHEN f.a = ? THEN f.b ELSE f.a END WHERE f.a = ? OR f.b = ?"),n("countFriends","SELECT COUNT(*) AS n FROM friends WHERE a = ? OR b = ?"),n("addBlock","INSERT OR IGNORE INTO blocks (user_id, blocked, created) VALUES (?, ?, ?)"),n("delBlock","DELETE FROM blocks WHERE user_id = ? AND blocked = ?"),n("blocksOf","SELECT b.blocked AS id, u.display FROM blocks b JOIN users u ON u.id = b.blocked WHERE b.user_id = ?"),n("blockedEither","SELECT 1 FROM blocks WHERE (user_id = ? AND blocked = ?) OR (user_id = ? AND blocked = ?)"),n("addReport","INSERT INTO reports (reporter, target, reason, note, context, created) VALUES (?, ?, ?, ?, ?, ?)"),n("reportsOpen","SELECT r.*, a.username AS reporter_name, b.username AS target_name, b.display AS target_display FROM reports r JOIN users a ON a.id = r.reporter JOIN users b ON b.id = r.target WHERE r.handled = 0 ORDER BY r.id"),n("handleReport","UPDATE reports SET handled = 1 WHERE id = ?"),n("reportsToday","SELECT COUNT(*) AS n FROM reports WHERE reporter = ? AND created > ?"),{db:e,q:t}}import $i from"node:crypto";var Vs={N:16384,r:8,p:1,len:32},Dc=(i,e,t)=>new Promise((n,s)=>$i.scrypt(i,e,t.len,{N:t.N,r:t.r,p:t.p,maxmem:64*1024*1024},(r,o)=>r?s(r):n(o)));async function Hs(i){let e=$i.randomBytes(16),t=await Dc(i.normalize("NFKC"),e,Vs);return[Vs.N,Vs.r,Vs.p,e.toString("hex"),t.toString("hex")].join("$")}async function Gs(i,e){let[t,n,s,r,o]=String(e).split("$");if(!o)return!1;let a=Buffer.from(o,"hex"),l=await Dc(i.normalize("NFKC"),Buffer.from(r,"hex"),{N:+t,r:+n,p:+s,len:a.length});return l.length===a.length&&$i.timingSafeEqual(l,a)}var Lc=null;async function Uc(i){return Lc||=await Hs("khong-co-tai-khoan-nay"),await Gs(i,Lc),!1}var Oc=30,Fc=()=>$i.randomBytes(32).toString("base64url"),Ji=i=>$i.createHash("sha256").update(String(i)).digest("hex"),ke=class{constructor(e,t){this.cap=e,this.rate=t,this.m=new Map}take(e,t=1){let n=Date.now()/1e3,s=this.m.get(e);return s||(s={v:this.cap,t:n},this.m.set(e,s)),s.v=Math.min(this.cap,s.v+(n-s.t)*this.rate),s.t=n,s.v<t?!1:(s.v-=t,!0)}can(e,t=1){let n=Date.now()/1e3,s=this.m.get(e);return!s||Math.min(this.cap,s.v+(n-s.t)*this.rate)>=t}sweep(){let e=Date.now()/1e3;for(let[t,n]of this.m)n.v+(e-n.t)*this.rate>=this.cap&&this.m.delete(t)}};var tu=1;var nu=3,Mr=0,ga=1,Re=2;var Jo=0,Ko=1,jo=2,Qo=3,ea=4,ta=5,na=6,ia=7,iu=0,su=1,ru=2;var _a=1,xa=2,ya=3,va=4,Sa=5,Ma=6,ba=7;var Ta=300;var ou=302;var sa=1e3,ts=1001,ra=1002;var au=1006;var lu=1008;var cu=1009;var uu=1015;var hu=1023;var ss=2300,sr=2301,tr=2302,oa=2303,aa=2400,la=2401,ca=2402;var Ea="",rt="srgb",ua="srgb-linear",ha="linear",nr="srgb";var fu=35044;var ns=2e3,fa=2001;function Jd(i){for(let e=i.length-1;e>=0;--e)if(i[e]>=65535)return!0;return!1}function Kd(i){return ArrayBuffer.isView(i)&&!(i instanceof DataView)}function da(i){return document.createElementNS("http://www.w3.org/1999/xhtml",i)}var Bc={},rr=null;function du(i){let e=i[0];if(typeof e=="string"&&e.startsWith("TSL:")){let t=i[1];t&&t.isStackTrace?i[0]+=" "+t.getLocation():i[1]='Stack trace not available. Enable "THREE.Node.captureStackTrace" to capture stack traces.'}return i}function Te(...i){i=du(i);let e="THREE."+i.shift();if(rr)rr("warn",e,...i);else{let t=i[0];t&&t.isStackTrace?console.warn(t.getError(e)):console.warn(e,...i)}}function pe(...i){i=du(i);let e="THREE."+i.shift();if(rr)rr("error",e,...i);else{let t=i[0];t&&t.isStackTrace?console.error(t.getError(e)):console.error(e,...i)}}function ir(...i){let e=i.join(" ");e in Bc||(Bc[e]=!0,Te(...i))}var jd={[Jo]:Jo,[jo]:na,[ea]:ea,[Qo]:ta,[Ko]:Ko,[na]:jo,[ia]:ia,[ta]:Qo},Tn=class{addEventListener(e,t){this._listeners===void 0&&(this._listeners={});let n=this._listeners;n[e]===void 0&&(n[e]=[]),n[e].indexOf(t)===-1&&n[e].push(t)}hasEventListener(e,t){let n=this._listeners;return n===void 0?!1:n[e]!==void 0&&n[e].indexOf(t)!==-1}removeEventListener(e,t){let n=this._listeners;if(n===void 0)return;let s=n[e];if(s!==void 0){let r=s.indexOf(t);r!==-1&&s.splice(r,1)}}dispatchEvent(e){let t=this._listeners;if(t===void 0)return;let n=t[e.type];if(n!==void 0){e.target=this;let s=n.slice(0);for(let r=0,o=s.length;r<o;r++)s[r].call(this,e);e.target=null}}},De=["00","01","02","03","04","05","06","07","08","09","0a","0b","0c","0d","0e","0f","10","11","12","13","14","15","16","17","18","19","1a","1b","1c","1d","1e","1f","20","21","22","23","24","25","26","27","28","29","2a","2b","2c","2d","2e","2f","30","31","32","33","34","35","36","37","38","39","3a","3b","3c","3d","3e","3f","40","41","42","43","44","45","46","47","48","49","4a","4b","4c","4d","4e","4f","50","51","52","53","54","55","56","57","58","59","5a","5b","5c","5d","5e","5f","60","61","62","63","64","65","66","67","68","69","6a","6b","6c","6d","6e","6f","70","71","72","73","74","75","76","77","78","79","7a","7b","7c","7d","7e","7f","80","81","82","83","84","85","86","87","88","89","8a","8b","8c","8d","8e","8f","90","91","92","93","94","95","96","97","98","99","9a","9b","9c","9d","9e","9f","a0","a1","a2","a3","a4","a5","a6","a7","a8","a9","aa","ab","ac","ad","ae","af","b0","b1","b2","b3","b4","b5","b6","b7","b8","b9","ba","bb","bc","bd","be","bf","c0","c1","c2","c3","c4","c5","c6","c7","c8","c9","ca","cb","cc","cd","ce","cf","d0","d1","d2","d3","d4","d5","d6","d7","d8","d9","da","db","dc","dd","de","df","e0","e1","e2","e3","e4","e5","e6","e7","e8","e9","ea","eb","ec","ed","ee","ef","f0","f1","f2","f3","f4","f5","f6","f7","f8","f9","fa","fb","fc","fd","fe","ff"],kc=1234567,pu=Math.PI/180,wa=180/Math.PI;function as(){let i=Math.random()*4294967295|0,e=Math.random()*4294967295|0,t=Math.random()*4294967295|0,n=Math.random()*4294967295|0;return(De[i&255]+De[i>>8&255]+De[i>>16&255]+De[i>>24&255]+"-"+De[e&255]+De[e>>8&255]+"-"+De[e>>16&15|64]+De[e>>24&255]+"-"+De[t&63|128]+De[t>>8&255]+"-"+De[t>>16&255]+De[t>>24&255]+De[n&255]+De[n>>8&255]+De[n>>16&255]+De[n>>24&255]).toLowerCase()}function Y(i,e,t){return Math.max(e,Math.min(t,i))}function Aa(i,e){return(i%e+e)%e}function Qd(i,e,t,n,s){return n+(i-e)*(s-n)/(t-e)}function ep(i,e,t){return i!==e?(t-i)/(e-i):0}function is(i,e,t){return(1-t)*i+t*e}function tp(i,e,t,n){return is(i,e,1-Math.exp(-t*n))}function np(i,e=1){return e-Math.abs(Aa(i,e*2)-e)}function ip(i,e,t){return i<=e?0:i>=t?1:(i=(i-e)/(t-e),i*i*(3-2*i))}function sp(i,e,t){return i<=e?0:i>=t?1:(i=(i-e)/(t-e),i*i*i*(i*(i*6-15)+10))}function rp(i,e){return i+Math.floor(Math.random()*(e-i+1))}function op(i,e){return i+Math.random()*(e-i)}function ap(i){return i*(.5-Math.random())}function lp(i){i!==void 0&&(kc=i);let e=kc+=1831565813;return e=Math.imul(e^e>>>15,e|1),e^=e+Math.imul(e^e>>>7,e|61),((e^e>>>14)>>>0)/4294967296}function cp(i){return i*pu}function up(i){return i*wa}function hp(i){return i>0&&Number.isInteger(i)&&2**Math.round(Math.log2(i))===i}function fp(i){return Math.pow(2,Math.ceil(Math.log(i)/Math.LN2))}function mu(i){return Math.pow(2,Math.floor(Math.log(i)/Math.LN2))}function dp(i,e,t,n,s){let r=Math.cos,o=Math.sin,a=r(t/2),l=o(t/2),c=r((e+n)/2),u=o((e+n)/2),f=r((e-n)/2),h=o((e-n)/2),d=r((n-e)/2),p=o((n-e)/2);switch(s){case"XYX":i.set(a*u,l*f,l*h,a*c);break;case"YZY":i.set(l*h,a*u,l*f,a*c);break;case"ZXZ":i.set(l*f,l*h,a*u,a*c);break;case"XZX":i.set(a*u,l*p,l*d,a*c);break;case"YXY":i.set(l*d,a*u,l*p,a*c);break;case"ZYZ":i.set(l*p,l*d,a*u,a*c);break;default:Te("MathUtils: .setQuaternionFromProperEuler() encountered an unknown order: "+s)}}function Ra(i){switch(i.constructor){case Uint32Array:return 4294967295;case Uint16Array:return 65535;case Uint8Array:case Uint8ClampedArray:return 255;case Int32Array:return 2147483647;case Int16Array:return 32767;case Int8Array:return 127;default:return}}function gu(i,e){if(e.constructor===Float32Array)return i;let t=Ra(e);if(t===void 0)throw new Error("THREE.MathUtils: Invalid component type.");return Math.max(i/t,-1)}function _u(i,e){if(e.constructor===Float32Array)return i;let t=Ra(e);if(t===void 0)throw new Error("THREE.MathUtils: Invalid component type.");return Math.round(i*t)}var br={DEG2RAD:pu,RAD2DEG:wa,generateUUID:as,clamp:Y,euclideanModulo:Aa,mapLinear:Qd,inverseLerp:ep,lerp:is,damp:tp,pingpong:np,smoothstep:ip,smootherstep:sp,randInt:rp,randFloat:op,randFloatSpread:ap,seededRandom:lp,degToRad:cp,radToDeg:up,isPowerOfTwo:hp,ceilPowerOfTwo:fp,floorPowerOfTwo:mu,setQuaternionFromProperEuler:dp,normalize:_u,denormalize:gu},oe=class{static{this.prototype.isVector2=!0}constructor(e=0,t=0){this.x=e,this.y=t}get width(){return this.x}set width(e){this.x=e}get height(){return this.y}set height(e){this.y=e}set(e,t){return this.x=e,this.y=t,this}setScalar(e){return this.x=e,this.y=e,this}setX(e){return this.x=e,this}setY(e){return this.y=e,this}setComponent(e,t){switch(e){case 0:this.x=t;break;case 1:this.y=t;break;default:throw new Error("THREE.Vector2: index is out of range: "+e)}return this}getComponent(e){switch(e){case 0:return this.x;case 1:return this.y;default:throw new Error("THREE.Vector2: index is out of range: "+e)}}clone(){return new this.constructor(this.x,this.y)}copy(e){return this.x=e.x,this.y=e.y,this}add(e){return this.x+=e.x,this.y+=e.y,this}addScalar(e){return this.x+=e,this.y+=e,this}addVectors(e,t){return this.x=e.x+t.x,this.y=e.y+t.y,this}addScaledVector(e,t){return this.x+=e.x*t,this.y+=e.y*t,this}sub(e){return this.x-=e.x,this.y-=e.y,this}subScalar(e){return this.x-=e,this.y-=e,this}subVectors(e,t){return this.x=e.x-t.x,this.y=e.y-t.y,this}multiply(e){return this.x*=e.x,this.y*=e.y,this}multiplyScalar(e){return this.x*=e,this.y*=e,this}divide(e){return this.x/=e.x,this.y/=e.y,this}divideScalar(e){return this.multiplyScalar(1/e)}applyMatrix3(e){let t=this.x,n=this.y,s=e.elements;return this.x=s[0]*t+s[3]*n+s[6],this.y=s[1]*t+s[4]*n+s[7],this}min(e){return this.x=Math.min(this.x,e.x),this.y=Math.min(this.y,e.y),this}max(e){return this.x=Math.max(this.x,e.x),this.y=Math.max(this.y,e.y),this}clamp(e,t){return this.x=Y(this.x,e.x,t.x),this.y=Y(this.y,e.y,t.y),this}clampScalar(e,t){return this.x=Y(this.x,e,t),this.y=Y(this.y,e,t),this}clampLength(e,t){let n=this.length();return this.divideScalar(n||1).multiplyScalar(Y(n,e,t))}floor(){return this.x=Math.floor(this.x),this.y=Math.floor(this.y),this}ceil(){return this.x=Math.ceil(this.x),this.y=Math.ceil(this.y),this}round(){return this.x=Math.round(this.x),this.y=Math.round(this.y),this}roundToZero(){return this.x=Math.trunc(this.x),this.y=Math.trunc(this.y),this}negate(){return this.x=-this.x,this.y=-this.y,this}dot(e){return this.x*e.x+this.y*e.y}cross(e){return this.x*e.y-this.y*e.x}lengthSq(){return this.x*this.x+this.y*this.y}length(){return Math.sqrt(this.x*this.x+this.y*this.y)}manhattanLength(){return Math.abs(this.x)+Math.abs(this.y)}normalize(){return this.divideScalar(this.length()||1)}angle(){return Math.atan2(-this.y,-this.x)+Math.PI}angleTo(e){let t=Math.sqrt(this.lengthSq()*e.lengthSq());if(t===0)return Math.PI/2;let n=this.dot(e)/t;return Math.acos(Y(n,-1,1))}distanceTo(e){return Math.sqrt(this.distanceToSquared(e))}distanceToSquared(e){let t=this.x-e.x,n=this.y-e.y;return t*t+n*n}manhattanDistanceTo(e){return Math.abs(this.x-e.x)+Math.abs(this.y-e.y)}setLength(e){return this.normalize().multiplyScalar(e)}lerp(e,t){return this.x+=(e.x-this.x)*t,this.y+=(e.y-this.y)*t,this}lerpVectors(e,t,n){return this.x=e.x+(t.x-e.x)*n,this.y=e.y+(t.y-e.y)*n,this}equals(e){return e.x===this.x&&e.y===this.y}fromArray(e,t=0){return this.x=e[t],this.y=e[t+1],this}toArray(e=[],t=0){return e[t]=this.x,e[t+1]=this.y,e}fromBufferAttribute(e,t){return this.x=e.getX(t),this.y=e.getY(t),this}rotateAround(e,t){let n=Math.cos(t),s=Math.sin(t),r=this.x-e.x,o=this.y-e.y;return this.x=r*n-o*s+e.x,this.y=r*s+o*n+e.y,this}random(){return this.x=Math.random(),this.y=Math.random(),this}*[Symbol.iterator](){yield this.x,yield this.y}},Vt=class{constructor(e=0,t=0,n=0,s=1){this.isQuaternion=!0,this._x=e,this._y=t,this._z=n,this._w=s}static slerpFlat(e,t,n,s,r,o,a){let l=n[s+0],c=n[s+1],u=n[s+2],f=n[s+3],h=r[o+0],d=r[o+1],p=r[o+2],m=r[o+3];if(f!==m||l!==h||c!==d||u!==p){let g=l*h+c*d+u*p+f*m;g<0&&(h=-h,d=-d,p=-p,m=-m,g=-g);let _=1-a;if(g<.9995){let x=Math.acos(g),v=Math.sin(x);_=Math.sin(_*x)/v,a=Math.sin(a*x)/v,l=l*_+h*a,c=c*_+d*a,u=u*_+p*a,f=f*_+m*a}else{l=l*_+h*a,c=c*_+d*a,u=u*_+p*a,f=f*_+m*a;let x=1/Math.sqrt(l*l+c*c+u*u+f*f);l*=x,c*=x,u*=x,f*=x}}e[t]=l,e[t+1]=c,e[t+2]=u,e[t+3]=f}static multiplyQuaternionsFlat(e,t,n,s,r,o){let a=n[s],l=n[s+1],c=n[s+2],u=n[s+3],f=r[o],h=r[o+1],d=r[o+2],p=r[o+3];return e[t]=a*p+u*f+l*d-c*h,e[t+1]=l*p+u*h+c*f-a*d,e[t+2]=c*p+u*d+a*h-l*f,e[t+3]=u*p-a*f-l*h-c*d,e}get x(){return this._x}set x(e){this._x=e,this._onChangeCallback()}get y(){return this._y}set y(e){this._y=e,this._onChangeCallback()}get z(){return this._z}set z(e){this._z=e,this._onChangeCallback()}get w(){return this._w}set w(e){this._w=e,this._onChangeCallback()}set(e,t,n,s){return this._x=e,this._y=t,this._z=n,this._w=s,this._onChangeCallback(),this}clone(){return new this.constructor(this._x,this._y,this._z,this._w)}copy(e){return this._x=e.x,this._y=e.y,this._z=e.z,this._w=e.w,this._onChangeCallback(),this}setFromEuler(e,t=!0){let n=e._x,s=e._y,r=e._z,o=e._order,a=Math.cos,l=Math.sin,c=a(n/2),u=a(s/2),f=a(r/2),h=l(n/2),d=l(s/2),p=l(r/2);switch(o){case"XYZ":this._x=h*u*f+c*d*p,this._y=c*d*f-h*u*p,this._z=c*u*p+h*d*f,this._w=c*u*f-h*d*p;break;case"YXZ":this._x=h*u*f+c*d*p,this._y=c*d*f-h*u*p,this._z=c*u*p-h*d*f,this._w=c*u*f+h*d*p;break;case"ZXY":this._x=h*u*f-c*d*p,this._y=c*d*f+h*u*p,this._z=c*u*p+h*d*f,this._w=c*u*f-h*d*p;break;case"ZYX":this._x=h*u*f-c*d*p,this._y=c*d*f+h*u*p,this._z=c*u*p-h*d*f,this._w=c*u*f+h*d*p;break;case"YZX":this._x=h*u*f+c*d*p,this._y=c*d*f+h*u*p,this._z=c*u*p-h*d*f,this._w=c*u*f-h*d*p;break;case"XZY":this._x=h*u*f-c*d*p,this._y=c*d*f-h*u*p,this._z=c*u*p+h*d*f,this._w=c*u*f+h*d*p;break;default:Te("Quaternion: .setFromEuler() encountered an unknown order: "+o)}return t===!0&&this._onChangeCallback(),this}setFromAxisAngle(e,t){let n=t/2,s=Math.sin(n);return this._x=e.x*s,this._y=e.y*s,this._z=e.z*s,this._w=Math.cos(n),this._onChangeCallback(),this}setFromRotationMatrix(e){let t=e.elements,n=t[0],s=t[4],r=t[8],o=t[1],a=t[5],l=t[9],c=t[2],u=t[6],f=t[10],h=n+a+f;if(h>0){let d=.5/Math.sqrt(h+1);this._w=.25/d,this._x=(u-l)*d,this._y=(r-c)*d,this._z=(o-s)*d}else if(n>a&&n>f){let d=2*Math.sqrt(1+n-a-f);this._w=(u-l)/d,this._x=.25*d,this._y=(s+o)/d,this._z=(r+c)/d}else if(a>f){let d=2*Math.sqrt(1+a-n-f);this._w=(r-c)/d,this._x=(s+o)/d,this._y=.25*d,this._z=(l+u)/d}else{let d=2*Math.sqrt(1+f-n-a);this._w=(o-s)/d,this._x=(r+c)/d,this._y=(l+u)/d,this._z=.25*d}return this._onChangeCallback(),this}setFromUnitVectors(e,t){let n=e.dot(t)+1;return n<1e-8?(n=0,Math.abs(e.x)>Math.abs(e.z)?(this._x=-e.y,this._y=e.x,this._z=0,this._w=n):(this._x=0,this._y=-e.z,this._z=e.y,this._w=n)):(this._x=e.y*t.z-e.z*t.y,this._y=e.z*t.x-e.x*t.z,this._z=e.x*t.y-e.y*t.x,this._w=n),this.normalize()}angleTo(e){return 2*Math.acos(Math.abs(Y(this.dot(e),-1,1)))}rotateTowards(e,t){let n=this.angleTo(e);if(n===0)return this;let s=Math.min(1,t/n);return this.slerp(e,s),this}identity(){return this.set(0,0,0,1)}invert(){return this.conjugate()}conjugate(){return this._x*=-1,this._y*=-1,this._z*=-1,this._onChangeCallback(),this}dot(e){return this._x*e._x+this._y*e._y+this._z*e._z+this._w*e._w}lengthSq(){return this._x*this._x+this._y*this._y+this._z*this._z+this._w*this._w}length(){return Math.sqrt(this._x*this._x+this._y*this._y+this._z*this._z+this._w*this._w)}normalize(){let e=this.length();return e===0?(this._x=0,this._y=0,this._z=0,this._w=1):(e=1/e,this._x=this._x*e,this._y=this._y*e,this._z=this._z*e,this._w=this._w*e),this._onChangeCallback(),this}multiply(e){return this.multiplyQuaternions(this,e)}premultiply(e){return this.multiplyQuaternions(e,this)}multiplyQuaternions(e,t){let n=e._x,s=e._y,r=e._z,o=e._w,a=t._x,l=t._y,c=t._z,u=t._w;return this._x=n*u+o*a+s*c-r*l,this._y=s*u+o*l+r*a-n*c,this._z=r*u+o*c+n*l-s*a,this._w=o*u-n*a-s*l-r*c,this._onChangeCallback(),this}slerp(e,t){let n=e._x,s=e._y,r=e._z,o=e._w,a=this.dot(e);a<0&&(n=-n,s=-s,r=-r,o=-o,a=-a);let l=1-t;if(a<.9995){let c=Math.acos(a),u=Math.sin(c);l=Math.sin(l*c)/u,t=Math.sin(t*c)/u,this._x=this._x*l+n*t,this._y=this._y*l+s*t,this._z=this._z*l+r*t,this._w=this._w*l+o*t,this._onChangeCallback()}else this._x=this._x*l+n*t,this._y=this._y*l+s*t,this._z=this._z*l+r*t,this._w=this._w*l+o*t,this.normalize();return this}slerpQuaternions(e,t,n){return this.copy(e).slerp(t,n)}random(){let e=2*Math.PI*Math.random(),t=2*Math.PI*Math.random(),n=Math.random(),s=Math.sqrt(1-n),r=Math.sqrt(n);return this.set(s*Math.sin(e),s*Math.cos(e),r*Math.sin(t),r*Math.cos(t))}equals(e){return e._x===this._x&&e._y===this._y&&e._z===this._z&&e._w===this._w}fromArray(e,t=0){return this._x=e[t],this._y=e[t+1],this._z=e[t+2],this._w=e[t+3],this._onChangeCallback(),this}toArray(e=[],t=0){return e[t]=this._x,e[t+1]=this._y,e[t+2]=this._z,e[t+3]=this._w,e}fromBufferAttribute(e,t){return this._x=e.getX(t),this._y=e.getY(t),this._z=e.getZ(t),this._w=e.getW(t),this._onChangeCallback(),this}toJSON(){return this.toArray()}_onChange(e){return this._onChangeCallback=e,this}_onChangeCallback(){}*[Symbol.iterator](){yield this._x,yield this._y,yield this._z,yield this._w}},b=class{static{this.prototype.isVector3=!0}constructor(e=0,t=0,n=0){this.x=e,this.y=t,this.z=n}set(e,t,n){return n===void 0&&(n=this.z),this.x=e,this.y=t,this.z=n,this}setScalar(e){return this.x=e,this.y=e,this.z=e,this}setX(e){return this.x=e,this}setY(e){return this.y=e,this}setZ(e){return this.z=e,this}setComponent(e,t){switch(e){case 0:this.x=t;break;case 1:this.y=t;break;case 2:this.z=t;break;default:throw new Error("THREE.Vector3: index is out of range: "+e)}return this}getComponent(e){switch(e){case 0:return this.x;case 1:return this.y;case 2:return this.z;default:throw new Error("THREE.Vector3: index is out of range: "+e)}}clone(){return new this.constructor(this.x,this.y,this.z)}copy(e){return this.x=e.x,this.y=e.y,this.z=e.z,this}add(e){return this.x+=e.x,this.y+=e.y,this.z+=e.z,this}addScalar(e){return this.x+=e,this.y+=e,this.z+=e,this}addVectors(e,t){return this.x=e.x+t.x,this.y=e.y+t.y,this.z=e.z+t.z,this}addScaledVector(e,t){return this.x+=e.x*t,this.y+=e.y*t,this.z+=e.z*t,this}sub(e){return this.x-=e.x,this.y-=e.y,this.z-=e.z,this}subScalar(e){return this.x-=e,this.y-=e,this.z-=e,this}subVectors(e,t){return this.x=e.x-t.x,this.y=e.y-t.y,this.z=e.z-t.z,this}multiply(e){return this.x*=e.x,this.y*=e.y,this.z*=e.z,this}multiplyScalar(e){return this.x*=e,this.y*=e,this.z*=e,this}multiplyVectors(e,t){return this.x=e.x*t.x,this.y=e.y*t.y,this.z=e.z*t.z,this}applyEuler(e){return this.applyQuaternion(zc.setFromEuler(e))}applyAxisAngle(e,t){return this.applyQuaternion(zc.setFromAxisAngle(e,t))}applyMatrix3(e){let t=this.x,n=this.y,s=this.z,r=e.elements;return this.x=r[0]*t+r[3]*n+r[6]*s,this.y=r[1]*t+r[4]*n+r[7]*s,this.z=r[2]*t+r[5]*n+r[8]*s,this}applyNormalMatrix(e){return this.applyMatrix3(e).normalize()}applyMatrix4(e){let t=this.x,n=this.y,s=this.z,r=e.elements,o=1/(r[3]*t+r[7]*n+r[11]*s+r[15]);return this.x=(r[0]*t+r[4]*n+r[8]*s+r[12])*o,this.y=(r[1]*t+r[5]*n+r[9]*s+r[13])*o,this.z=(r[2]*t+r[6]*n+r[10]*s+r[14])*o,this}applyQuaternion(e){let t=this.x,n=this.y,s=this.z,r=e.x,o=e.y,a=e.z,l=e.w,c=2*(o*s-a*n),u=2*(a*t-r*s),f=2*(r*n-o*t);return this.x=t+l*c+o*f-a*u,this.y=n+l*u+a*c-r*f,this.z=s+l*f+r*u-o*c,this}project(e){return this.applyMatrix4(e.matrixWorldInverse).applyMatrix4(e.projectionMatrix)}unproject(e){return this.applyMatrix4(e.projectionMatrixInverse).applyMatrix4(e.matrixWorld)}transformDirection(e){let t=this.x,n=this.y,s=this.z,r=e.elements;return this.x=r[0]*t+r[4]*n+r[8]*s,this.y=r[1]*t+r[5]*n+r[9]*s,this.z=r[2]*t+r[6]*n+r[10]*s,this.normalize()}divide(e){return this.x/=e.x,this.y/=e.y,this.z/=e.z,this}divideScalar(e){return this.multiplyScalar(1/e)}min(e){return this.x=Math.min(this.x,e.x),this.y=Math.min(this.y,e.y),this.z=Math.min(this.z,e.z),this}max(e){return this.x=Math.max(this.x,e.x),this.y=Math.max(this.y,e.y),this.z=Math.max(this.z,e.z),this}clamp(e,t){return this.x=Y(this.x,e.x,t.x),this.y=Y(this.y,e.y,t.y),this.z=Y(this.z,e.z,t.z),this}clampScalar(e,t){return this.x=Y(this.x,e,t),this.y=Y(this.y,e,t),this.z=Y(this.z,e,t),this}clampLength(e,t){let n=this.length();return this.divideScalar(n||1).multiplyScalar(Y(n,e,t))}floor(){return this.x=Math.floor(this.x),this.y=Math.floor(this.y),this.z=Math.floor(this.z),this}ceil(){return this.x=Math.ceil(this.x),this.y=Math.ceil(this.y),this.z=Math.ceil(this.z),this}round(){return this.x=Math.round(this.x),this.y=Math.round(this.y),this.z=Math.round(this.z),this}roundToZero(){return this.x=Math.trunc(this.x),this.y=Math.trunc(this.y),this.z=Math.trunc(this.z),this}negate(){return this.x=-this.x,this.y=-this.y,this.z=-this.z,this}dot(e){return this.x*e.x+this.y*e.y+this.z*e.z}lengthSq(){return this.x*this.x+this.y*this.y+this.z*this.z}length(){return Math.sqrt(this.x*this.x+this.y*this.y+this.z*this.z)}manhattanLength(){return Math.abs(this.x)+Math.abs(this.y)+Math.abs(this.z)}normalize(){return this.divideScalar(this.length()||1)}setLength(e){return this.normalize().multiplyScalar(e)}lerp(e,t){return this.x+=(e.x-this.x)*t,this.y+=(e.y-this.y)*t,this.z+=(e.z-this.z)*t,this}lerpVectors(e,t,n){return this.x=e.x+(t.x-e.x)*n,this.y=e.y+(t.y-e.y)*n,this.z=e.z+(t.z-e.z)*n,this}cross(e){return this.crossVectors(this,e)}crossVectors(e,t){let n=e.x,s=e.y,r=e.z,o=t.x,a=t.y,l=t.z;return this.x=s*l-r*a,this.y=r*o-n*l,this.z=n*a-s*o,this}projectOnVector(e){let t=e.lengthSq();if(t===0)return this.set(0,0,0);let n=e.dot(this)/t;return this.copy(e).multiplyScalar(n)}projectOnPlane(e){return Io.copy(this).projectOnVector(e),this.sub(Io)}reflect(e){return this.sub(Io.copy(e).multiplyScalar(2*this.dot(e)))}angleTo(e){let t=Math.sqrt(this.lengthSq()*e.lengthSq());if(t===0)return Math.PI/2;let n=this.dot(e)/t;return Math.acos(Y(n,-1,1))}distanceTo(e){return Math.sqrt(this.distanceToSquared(e))}distanceToSquared(e){let t=this.x-e.x,n=this.y-e.y,s=this.z-e.z;return t*t+n*n+s*s}manhattanDistanceTo(e){return Math.abs(this.x-e.x)+Math.abs(this.y-e.y)+Math.abs(this.z-e.z)}setFromSpherical(e){return this.setFromSphericalCoords(e.radius,e.phi,e.theta)}setFromSphericalCoords(e,t,n){let s=Math.sin(t)*e;return this.x=s*Math.sin(n),this.y=Math.cos(t)*e,this.z=s*Math.cos(n),this}setFromCylindrical(e){return this.setFromCylindricalCoords(e.radius,e.theta,e.y)}setFromCylindricalCoords(e,t,n){return this.x=e*Math.sin(t),this.y=n,this.z=e*Math.cos(t),this}setFromMatrixPosition(e){let t=e.elements;return this.x=t[12],this.y=t[13],this.z=t[14],this}setFromMatrixScale(e){let t=this.setFromMatrixColumn(e,0).length(),n=this.setFromMatrixColumn(e,1).length(),s=this.setFromMatrixColumn(e,2).length();return this.x=t,this.y=n,this.z=s,this}setFromMatrixColumn(e,t){return this.fromArray(e.elements,t*4)}setFromMatrix3Column(e,t){return this.fromArray(e.elements,t*3)}setFromEuler(e){return this.x=e._x,this.y=e._y,this.z=e._z,this}setFromColor(e){return this.x=e.r,this.y=e.g,this.z=e.b,this}equals(e){return e.x===this.x&&e.y===this.y&&e.z===this.z}fromArray(e,t=0){return this.x=e[t],this.y=e[t+1],this.z=e[t+2],this}toArray(e=[],t=0){return e[t]=this.x,e[t+1]=this.y,e[t+2]=this.z,e}fromBufferAttribute(e,t){return this.x=e.getX(t),this.y=e.getY(t),this.z=e.getZ(t),this}random(){return this.x=Math.random(),this.y=Math.random(),this.z=Math.random(),this}randomDirection(){let e=Math.random()*Math.PI*2,t=Math.random()*2-1,n=Math.sqrt(1-t*t);return this.x=n*Math.cos(e),this.y=t,this.z=n*Math.sin(e),this}*[Symbol.iterator](){yield this.x,yield this.y,yield this.z}},Io=new b,zc=new Vt,q=class{static{this.prototype.isMatrix3=!0}constructor(e,t,n,s,r,o,a,l,c){this.elements=[1,0,0,0,1,0,0,0,1],e!==void 0&&this.set(e,t,n,s,r,o,a,l,c)}set(e,t,n,s,r,o,a,l,c){let u=this.elements;return u[0]=e,u[1]=s,u[2]=a,u[3]=t,u[4]=r,u[5]=l,u[6]=n,u[7]=o,u[8]=c,this}identity(){return this.set(1,0,0,0,1,0,0,0,1),this}copy(e){let t=this.elements,n=e.elements;return t[0]=n[0],t[1]=n[1],t[2]=n[2],t[3]=n[3],t[4]=n[4],t[5]=n[5],t[6]=n[6],t[7]=n[7],t[8]=n[8],this}extractBasis(e,t,n){return e.setFromMatrix3Column(this,0),t.setFromMatrix3Column(this,1),n.setFromMatrix3Column(this,2),this}setFromMatrix4(e){let t=e.elements;return this.set(t[0],t[4],t[8],t[1],t[5],t[9],t[2],t[6],t[10]),this}multiply(e){return this.multiplyMatrices(this,e)}premultiply(e){return this.multiplyMatrices(e,this)}multiplyMatrices(e,t){let n=e.elements,s=t.elements,r=this.elements,o=n[0],a=n[3],l=n[6],c=n[1],u=n[4],f=n[7],h=n[2],d=n[5],p=n[8],m=s[0],g=s[3],_=s[6],x=s[1],v=s[4],y=s[7],S=s[2],A=s[5],T=s[8];return r[0]=o*m+a*x+l*S,r[3]=o*g+a*v+l*A,r[6]=o*_+a*y+l*T,r[1]=c*m+u*x+f*S,r[4]=c*g+u*v+f*A,r[7]=c*_+u*y+f*T,r[2]=h*m+d*x+p*S,r[5]=h*g+d*v+p*A,r[8]=h*_+d*y+p*T,this}multiplyScalar(e){let t=this.elements;return t[0]*=e,t[3]*=e,t[6]*=e,t[1]*=e,t[4]*=e,t[7]*=e,t[2]*=e,t[5]*=e,t[8]*=e,this}determinant(){let e=this.elements,t=e[0],n=e[1],s=e[2],r=e[3],o=e[4],a=e[5],l=e[6],c=e[7],u=e[8];return t*o*u-t*a*c-n*r*u+n*a*l+s*r*c-s*o*l}invert(){let e=this.elements,t=e[0],n=e[1],s=e[2],r=e[3],o=e[4],a=e[5],l=e[6],c=e[7],u=e[8],f=u*o-a*c,h=a*l-u*r,d=c*r-o*l,p=t*f+n*h+s*d;if(p===0)return this.set(0,0,0,0,0,0,0,0,0);let m=1/p;return e[0]=f*m,e[1]=(s*c-u*n)*m,e[2]=(a*n-s*o)*m,e[3]=h*m,e[4]=(u*t-s*l)*m,e[5]=(s*r-a*t)*m,e[6]=d*m,e[7]=(n*l-c*t)*m,e[8]=(o*t-n*r)*m,this}transpose(){let e,t=this.elements;return e=t[1],t[1]=t[3],t[3]=e,e=t[2],t[2]=t[6],t[6]=e,e=t[5],t[5]=t[7],t[7]=e,this}getNormalMatrix(e){return this.setFromMatrix4(e).invert().transpose()}transposeIntoArray(e){let t=this.elements;return e[0]=t[0],e[1]=t[3],e[2]=t[6],e[3]=t[1],e[4]=t[4],e[5]=t[7],e[6]=t[2],e[7]=t[5],e[8]=t[8],this}setUvTransform(e,t,n,s,r,o,a){let l=Math.cos(r),c=Math.sin(r);return this.set(n*l,n*c,-n*(l*o+c*a)+o+e,-s*c,s*l,-s*(-c*o+l*a)+a+t,0,0,1),this}scale(e,t){return ir("Matrix3: .scale() is deprecated. Use .makeScale() instead."),this.premultiply(No.makeScale(e,t)),this}rotate(e){return ir("Matrix3: .rotate() is deprecated. Use .makeRotation() instead."),this.premultiply(No.makeRotation(-e)),this}translate(e,t){return ir("Matrix3: .translate() is deprecated. Use .makeTranslation() instead."),this.premultiply(No.makeTranslation(e,t)),this}makeTranslation(e,t){return e.isVector2?this.set(1,0,e.x,0,1,e.y,0,0,1):this.set(1,0,e,0,1,t,0,0,1),this}makeRotation(e){let t=Math.cos(e),n=Math.sin(e);return this.set(t,-n,0,n,t,0,0,0,1),this}makeScale(e,t){return this.set(e,0,0,0,t,0,0,0,1),this}equals(e){let t=this.elements,n=e.elements;for(let s=0;s<9;s++)if(t[s]!==n[s])return!1;return!0}fromArray(e,t=0){for(let n=0;n<9;n++)this.elements[n]=e[n+t];return this}toArray(e=[],t=0){let n=this.elements;return e[t]=n[0],e[t+1]=n[1],e[t+2]=n[2],e[t+3]=n[3],e[t+4]=n[4],e[t+5]=n[5],e[t+6]=n[6],e[t+7]=n[7],e[t+8]=n[8],e}clone(){return new this.constructor().fromArray(this.elements)}},No=new q,Vc=new q().set(.4123908,.3575843,.1804808,.212639,.7151687,.0721923,.0193308,.1191948,.9505322),Hc=new q().set(3.2409699,-1.5373832,-.4986108,-.9692436,1.8759675,.0415551,.0556301,-.203977,1.0569715);function pp(){let i={enabled:!0,workingColorSpace:ua,spaces:{},convert:function(s,r,o){return this.enabled===!1||r===o||!r||!o||(this.spaces[r].transfer===nr&&(s.r=zt(s.r),s.g=zt(s.g),s.b=zt(s.b)),this.spaces[r].primaries!==this.spaces[o].primaries&&(s.applyMatrix3(this.spaces[r].toXYZ),s.applyMatrix3(this.spaces[o].fromXYZ)),this.spaces[o].transfer===nr&&(s.r=ci(s.r),s.g=ci(s.g),s.b=ci(s.b))),s},workingToColorSpace:function(s,r){return this.convert(s,this.workingColorSpace,r)},colorSpaceToWorking:function(s,r){return this.convert(s,r,this.workingColorSpace)},getPrimaries:function(s){return this.spaces[s].primaries},getTransfer:function(s){return s===Ea?ha:this.spaces[s].transfer},getToneMappingMode:function(s){return this.spaces[s].outputColorSpaceConfig.toneMappingMode||"standard"},getLuminanceCoefficients:function(s,r=this.workingColorSpace){return s.fromArray(this.spaces[r].luminanceCoefficients)},define:function(s){Object.assign(this.spaces,s)},_getMatrix:function(s,r,o){return s.copy(this.spaces[o].fromXYZ).multiply(this.spaces[r].toXYZ)},_getDrawingBufferColorSpace:function(s){return this.spaces[s].outputColorSpaceConfig.drawingBufferColorSpace},_getUnpackColorSpace:function(s=this.workingColorSpace){return this.spaces[s].workingColorSpaceConfig.unpackColorSpace}},e=[.64,.33,.3,.6,.15,.06],t=[.2126,.7152,.0722],n=[.3127,.329];return i.define({[ua]:{primaries:e,whitePoint:n,transfer:ha,toXYZ:Vc,fromXYZ:Hc,luminanceCoefficients:t,workingColorSpaceConfig:{unpackColorSpace:rt},outputColorSpaceConfig:{drawingBufferColorSpace:rt}},[rt]:{primaries:e,whitePoint:n,transfer:nr,toXYZ:Vc,fromXYZ:Hc,luminanceCoefficients:t,outputColorSpaceConfig:{drawingBufferColorSpace:rt}}}),i}var st=pp();function zt(i){return i<.04045?i*.0773993808:Math.pow(i*.9478672986+.0521327014,2.4)}function ci(i){return i<.0031308?i*12.92:1.055*Math.pow(i,.41666)-.055}var Jn,or=class{static getDataURL(e,t="image/png"){if(/^data:/i.test(e.src)||typeof HTMLCanvasElement>"u")return e.src;let n;if(e instanceof HTMLCanvasElement)n=e;else{Jn===void 0&&(Jn=da("canvas")),Jn.width=e.width,Jn.height=e.height;let s=Jn.getContext("2d");e instanceof ImageData?s.putImageData(e,0,0):s.drawImage(e,0,0,e.width,e.height),n=Jn}return n.toDataURL(t)}static sRGBToLinear(e){if(typeof HTMLImageElement<"u"&&e instanceof HTMLImageElement||typeof HTMLCanvasElement<"u"&&e instanceof HTMLCanvasElement||typeof ImageBitmap<"u"&&e instanceof ImageBitmap){let t=da("canvas");t.width=e.width,t.height=e.height;let n=t.getContext("2d");n.drawImage(e,0,0,e.width,e.height);let s=n.getImageData(0,0,e.width,e.height),r=s.data;for(let o=0;o<r.length;o++)r[o]=zt(r[o]/255)*255;return n.putImageData(s,0,0),t}else if(e.data){let t=e.data.slice(0);for(let n=0;n<t.length;n++)t instanceof Uint8Array||t instanceof Uint8ClampedArray?t[n]=Math.floor(zt(t[n]/255)*255):t[n]=zt(t[n]);return{data:t,width:e.width,height:e.height}}else return Te("ImageUtils.sRGBToLinear(): Unsupported image type. No color space conversion applied."),e}},mp=0,ar=class{constructor(e=null){this.isTextureSource=!0,Object.defineProperty(this,"id",{value:mp++}),this.uuid=as(),this.data=e,this.dataReady=!0,this.version=0}getSize(e){let t=this.data;return typeof HTMLVideoElement<"u"&&t instanceof HTMLVideoElement?e.set(t.videoWidth,t.videoHeight,0):typeof VideoFrame<"u"&&t instanceof VideoFrame?e.set(t.displayWidth,t.displayHeight,0):t!==null?e.set(t.width||0,t.height||0,t.depth||0):e.set(0,0,0),e}set needsUpdate(e){e===!0&&this.version++}toJSON(e){let t=e===void 0||typeof e=="string";if(!t&&e.images[this.uuid]!==void 0)return e.images[this.uuid];let n={uuid:this.uuid,url:""},s=this.data;if(s!==null){let r;if(Array.isArray(s)){r=[];for(let o=0,a=s.length;o<a;o++)s[o].isDataTexture?r.push(Lo(s[o].image)):r.push(Lo(s[o]))}else r=Lo(s);n.url=r}return t||(e.images[this.uuid]=n),n}};function Lo(i){return typeof HTMLImageElement<"u"&&i instanceof HTMLImageElement||typeof HTMLCanvasElement<"u"&&i instanceof HTMLCanvasElement||typeof ImageBitmap<"u"&&i instanceof ImageBitmap?or.getDataURL(i):i.data?{data:Array.from(i.data),width:i.width,height:i.height,type:i.data.constructor.name}:(Te("Texture: Unable to serialize Texture."),{})}var gp=0,Do=new b,ui=class i extends Tn{constructor(e=i.DEFAULT_IMAGE,t=i.DEFAULT_MAPPING,n=ts,s=ts,r=au,o=lu,a=hu,l=cu,c=i.DEFAULT_ANISOTROPY,u=Ea){super(),this.isTexture=!0,Object.defineProperty(this,"id",{value:gp++}),this.uuid=as(),this.name="",this.source=new ar(e),this.mipmaps=[],this.mapping=t,this.channel=0,this.wrapS=n,this.wrapT=s,this.magFilter=r,this.minFilter=o,this.anisotropy=c,this.format=a,this.internalFormat=null,this.type=l,this.offset=new oe(0,0),this.repeat=new oe(1,1),this.center=new oe(0,0),this.rotation=0,this.matrixAutoUpdate=!0,this.matrix=new q,this.generateMipmaps=!0,this.mipmapsAutoUpdate=!0,this.premultiplyAlpha=!1,this.flipY=!0,this.unpackAlignment=4,this.colorSpace=u,this.userData={},this.updateRanges=[],this.version=0,this.onUpdate=null,this.renderTarget=null,this.isRenderTargetTexture=!1,this.isArrayTexture=!!(e&&e.depth&&e.depth>1),this.pmremVersion=0,this.isPMREMTexture=!1,this.normalized=!1}get width(){return this.source.getSize(Do).x}get height(){return this.source.getSize(Do).y}get depth(){return this.source.getSize(Do).z}get image(){return this.source.data}set image(e){this.source.data=e}updateMatrix(){this.matrix.setUvTransform(this.offset.x,this.offset.y,this.repeat.x,this.repeat.y,this.rotation,this.center.x,this.center.y)}addUpdateRange(e,t){this.updateRanges.push({start:e,count:t})}clearUpdateRanges(){this.updateRanges.length=0}clone(){return new this.constructor().copy(this)}copy(e){return this.name=e.name,this.source=e.source,this.mipmaps=e.mipmaps.slice(0),this.mapping=e.mapping,this.channel=e.channel,this.wrapS=e.wrapS,this.wrapT=e.wrapT,this.magFilter=e.magFilter,this.minFilter=e.minFilter,this.anisotropy=e.anisotropy,this.format=e.format,this.internalFormat=e.internalFormat,this.type=e.type,this.normalized=e.normalized,this.offset.copy(e.offset),this.repeat.copy(e.repeat),this.center.copy(e.center),this.rotation=e.rotation,this.matrixAutoUpdate=e.matrixAutoUpdate,this.matrix.copy(e.matrix),this.generateMipmaps=e.generateMipmaps,this.mipmapsAutoUpdate=e.mipmapsAutoUpdate,this.premultiplyAlpha=e.premultiplyAlpha,this.flipY=e.flipY,this.unpackAlignment=e.unpackAlignment,this.colorSpace=e.colorSpace,this.renderTarget=e.renderTarget,this.isRenderTargetTexture=e.isRenderTargetTexture,this.isPMREMTexture=e.isPMREMTexture,this.isArrayTexture=e.isArrayTexture,this.userData=JSON.parse(JSON.stringify(e.userData)),this.needsUpdate=!0,this}setValues(e){for(let t in e){let n=e[t];if(n===void 0){Te(`Texture.setValues(): parameter '${t}' has value of undefined.`);continue}let s=this[t];if(s===void 0){Te(`Texture.setValues(): property '${t}' does not exist.`);continue}s&&n&&s.isVector2&&n.isVector2||s&&n&&s.isVector3&&n.isVector3||s&&n&&s.isMatrix3&&n.isMatrix3?s.copy(n):this[t]=n}}toJSON(e){let t=e===void 0||typeof e=="string";if(!t&&e.textures[this.uuid]!==void 0)return e.textures[this.uuid];let n={metadata:{version:4.7,type:"Texture",generator:"Texture.toJSON"},uuid:this.uuid,name:this.name,image:this.source.toJSON(e).uuid,mapping:this.mapping,channel:this.channel,repeat:[this.repeat.x,this.repeat.y],offset:[this.offset.x,this.offset.y],center:[this.center.x,this.center.y],rotation:this.rotation,wrap:[this.wrapS,this.wrapT],format:this.format,internalFormat:this.internalFormat,type:this.type,normalized:this.normalized,colorSpace:this.colorSpace,minFilter:this.minFilter,magFilter:this.magFilter,anisotropy:this.anisotropy,flipY:this.flipY,generateMipmaps:this.generateMipmaps,mipmapsAutoUpdate:this.mipmapsAutoUpdate,premultiplyAlpha:this.premultiplyAlpha,unpackAlignment:this.unpackAlignment};return Object.keys(this.userData).length>0&&(n.userData=this.userData),t||(e.textures[this.uuid]=n),n}dispose(){this.dispatchEvent({type:"dispose"})}transformUv(e){if(this.mapping!==Ta)return e;if(e.applyMatrix3(this.matrix),e.x<0||e.x>1)switch(this.wrapS){case sa:e.x=e.x-Math.floor(e.x);break;case ts:e.x=e.x<0?0:1;break;case ra:Math.abs(Math.floor(e.x)%2)===1?e.x=Math.ceil(e.x)-e.x:e.x=e.x-Math.floor(e.x);break}if(e.y<0||e.y>1)switch(this.wrapT){case sa:e.y=e.y-Math.floor(e.y);break;case ts:e.y=e.y<0?0:1;break;case ra:Math.abs(Math.floor(e.y)%2)===1?e.y=Math.ceil(e.y)-e.y:e.y=e.y-Math.floor(e.y);break}return this.flipY&&(e.y=1-e.y),e}set needsUpdate(e){e===!0&&(this.version++,this.source.needsUpdate=!0)}set needsPMREMUpdate(e){e===!0&&this.pmremVersion++}};ui.DEFAULT_IMAGE=null;ui.DEFAULT_MAPPING=Ta;ui.DEFAULT_ANISOTROPY=1;var hi=class{static{this.prototype.isVector4=!0}constructor(e=0,t=0,n=0,s=1){this.x=e,this.y=t,this.z=n,this.w=s}get width(){return this.z}set width(e){this.z=e}get height(){return this.w}set height(e){this.w=e}set(e,t,n,s){return this.x=e,this.y=t,this.z=n,this.w=s,this}setScalar(e){return this.x=e,this.y=e,this.z=e,this.w=e,this}setX(e){return this.x=e,this}setY(e){return this.y=e,this}setZ(e){return this.z=e,this}setW(e){return this.w=e,this}setComponent(e,t){switch(e){case 0:this.x=t;break;case 1:this.y=t;break;case 2:this.z=t;break;case 3:this.w=t;break;default:throw new Error("THREE.Vector4: index is out of range: "+e)}return this}getComponent(e){switch(e){case 0:return this.x;case 1:return this.y;case 2:return this.z;case 3:return this.w;default:throw new Error("THREE.Vector4: index is out of range: "+e)}}clone(){return new this.constructor(this.x,this.y,this.z,this.w)}copy(e){return this.x=e.x,this.y=e.y,this.z=e.z,this.w=e.w!==void 0?e.w:1,this}add(e){return this.x+=e.x,this.y+=e.y,this.z+=e.z,this.w+=e.w,this}addScalar(e){return this.x+=e,this.y+=e,this.z+=e,this.w+=e,this}addVectors(e,t){return this.x=e.x+t.x,this.y=e.y+t.y,this.z=e.z+t.z,this.w=e.w+t.w,this}addScaledVector(e,t){return this.x+=e.x*t,this.y+=e.y*t,this.z+=e.z*t,this.w+=e.w*t,this}sub(e){return this.x-=e.x,this.y-=e.y,this.z-=e.z,this.w-=e.w,this}subScalar(e){return this.x-=e,this.y-=e,this.z-=e,this.w-=e,this}subVectors(e,t){return this.x=e.x-t.x,this.y=e.y-t.y,this.z=e.z-t.z,this.w=e.w-t.w,this}multiply(e){return this.x*=e.x,this.y*=e.y,this.z*=e.z,this.w*=e.w,this}multiplyScalar(e){return this.x*=e,this.y*=e,this.z*=e,this.w*=e,this}applyMatrix4(e){let t=this.x,n=this.y,s=this.z,r=this.w,o=e.elements;return this.x=o[0]*t+o[4]*n+o[8]*s+o[12]*r,this.y=o[1]*t+o[5]*n+o[9]*s+o[13]*r,this.z=o[2]*t+o[6]*n+o[10]*s+o[14]*r,this.w=o[3]*t+o[7]*n+o[11]*s+o[15]*r,this}divide(e){return this.x/=e.x,this.y/=e.y,this.z/=e.z,this.w/=e.w,this}divideScalar(e){return this.multiplyScalar(1/e)}setAxisAngleFromQuaternion(e){this.w=2*Math.acos(e.w);let t=Math.sqrt(1-e.w*e.w);return t<1e-4?(this.x=1,this.y=0,this.z=0):(this.x=e.x/t,this.y=e.y/t,this.z=e.z/t),this}setAxisAngleFromRotationMatrix(e){let t,n,s,r,l=e.elements,c=l[0],u=l[4],f=l[8],h=l[1],d=l[5],p=l[9],m=l[2],g=l[6],_=l[10];if(Math.abs(u-h)<.01&&Math.abs(f-m)<.01&&Math.abs(p-g)<.01){if(Math.abs(u+h)<.1&&Math.abs(f+m)<.1&&Math.abs(p+g)<.1&&Math.abs(c+d+_-3)<.1)return this.set(1,0,0,0),this;t=Math.PI;let v=(c+1)/2,y=(d+1)/2,S=(_+1)/2,A=(u+h)/4,T=(f+m)/4,M=(p+g)/4;return v>y&&v>S?v<.01?(n=0,s=.707106781,r=.707106781):(n=Math.sqrt(v),s=A/n,r=T/n):y>S?y<.01?(n=.707106781,s=0,r=.707106781):(s=Math.sqrt(y),n=A/s,r=M/s):S<.01?(n=.707106781,s=.707106781,r=0):(r=Math.sqrt(S),n=T/r,s=M/r),this.set(n,s,r,t),this}let x=Math.sqrt((g-p)*(g-p)+(f-m)*(f-m)+(h-u)*(h-u));return Math.abs(x)<.001&&(x=1),this.x=(g-p)/x,this.y=(f-m)/x,this.z=(h-u)/x,this.w=Math.acos((c+d+_-1)/2),this}setFromMatrixPosition(e){let t=e.elements;return this.x=t[12],this.y=t[13],this.z=t[14],this.w=t[15],this}min(e){return this.x=Math.min(this.x,e.x),this.y=Math.min(this.y,e.y),this.z=Math.min(this.z,e.z),this.w=Math.min(this.w,e.w),this}max(e){return this.x=Math.max(this.x,e.x),this.y=Math.max(this.y,e.y),this.z=Math.max(this.z,e.z),this.w=Math.max(this.w,e.w),this}clamp(e,t){return this.x=Y(this.x,e.x,t.x),this.y=Y(this.y,e.y,t.y),this.z=Y(this.z,e.z,t.z),this.w=Y(this.w,e.w,t.w),this}clampScalar(e,t){return this.x=Y(this.x,e,t),this.y=Y(this.y,e,t),this.z=Y(this.z,e,t),this.w=Y(this.w,e,t),this}clampLength(e,t){let n=this.length();return this.divideScalar(n||1).multiplyScalar(Y(n,e,t))}floor(){return this.x=Math.floor(this.x),this.y=Math.floor(this.y),this.z=Math.floor(this.z),this.w=Math.floor(this.w),this}ceil(){return this.x=Math.ceil(this.x),this.y=Math.ceil(this.y),this.z=Math.ceil(this.z),this.w=Math.ceil(this.w),this}round(){return this.x=Math.round(this.x),this.y=Math.round(this.y),this.z=Math.round(this.z),this.w=Math.round(this.w),this}roundToZero(){return this.x=Math.trunc(this.x),this.y=Math.trunc(this.y),this.z=Math.trunc(this.z),this.w=Math.trunc(this.w),this}negate(){return this.x=-this.x,this.y=-this.y,this.z=-this.z,this.w=-this.w,this}dot(e){return this.x*e.x+this.y*e.y+this.z*e.z+this.w*e.w}lengthSq(){return this.x*this.x+this.y*this.y+this.z*this.z+this.w*this.w}length(){return Math.sqrt(this.x*this.x+this.y*this.y+this.z*this.z+this.w*this.w)}manhattanLength(){return Math.abs(this.x)+Math.abs(this.y)+Math.abs(this.z)+Math.abs(this.w)}normalize(){return this.divideScalar(this.length()||1)}setLength(e){return this.normalize().multiplyScalar(e)}lerp(e,t){return this.x+=(e.x-this.x)*t,this.y+=(e.y-this.y)*t,this.z+=(e.z-this.z)*t,this.w+=(e.w-this.w)*t,this}lerpVectors(e,t,n){return this.x=e.x+(t.x-e.x)*n,this.y=e.y+(t.y-e.y)*n,this.z=e.z+(t.z-e.z)*n,this.w=e.w+(t.w-e.w)*n,this}equals(e){return e.x===this.x&&e.y===this.y&&e.z===this.z&&e.w===this.w}fromArray(e,t=0){return this.x=e[t],this.y=e[t+1],this.z=e[t+2],this.w=e[t+3],this}toArray(e=[],t=0){return e[t]=this.x,e[t+1]=this.y,e[t+2]=this.z,e[t+3]=this.w,e}fromBufferAttribute(e,t){return this.x=e.getX(t),this.y=e.getY(t),this.z=e.getZ(t),this.w=e.getW(t),this}random(){return this.x=Math.random(),this.y=Math.random(),this.z=Math.random(),this.w=Math.random(),this}*[Symbol.iterator](){yield this.x,yield this.y,yield this.z,yield this.w}};var he=class i{static{this.prototype.isMatrix4=!0}constructor(e,t,n,s,r,o,a,l,c,u,f,h,d,p,m,g){this.elements=[1,0,0,0,0,1,0,0,0,0,1,0,0,0,0,1],e!==void 0&&this.set(e,t,n,s,r,o,a,l,c,u,f,h,d,p,m,g)}set(e,t,n,s,r,o,a,l,c,u,f,h,d,p,m,g){let _=this.elements;return _[0]=e,_[4]=t,_[8]=n,_[12]=s,_[1]=r,_[5]=o,_[9]=a,_[13]=l,_[2]=c,_[6]=u,_[10]=f,_[14]=h,_[3]=d,_[7]=p,_[11]=m,_[15]=g,this}identity(){return this.set(1,0,0,0,0,1,0,0,0,0,1,0,0,0,0,1),this}clone(){return new i().fromArray(this.elements)}copy(e){let t=this.elements,n=e.elements;return t[0]=n[0],t[1]=n[1],t[2]=n[2],t[3]=n[3],t[4]=n[4],t[5]=n[5],t[6]=n[6],t[7]=n[7],t[8]=n[8],t[9]=n[9],t[10]=n[10],t[11]=n[11],t[12]=n[12],t[13]=n[13],t[14]=n[14],t[15]=n[15],this}copyPosition(e){let t=this.elements,n=e.elements;return t[12]=n[12],t[13]=n[13],t[14]=n[14],this}setFromMatrix3(e){let t=e.elements;return this.set(t[0],t[3],t[6],0,t[1],t[4],t[7],0,t[2],t[5],t[8],0,0,0,0,1),this}extractBasis(e,t,n){return this.determinantAffine()===0?(e.set(1,0,0),t.set(0,1,0),n.set(0,0,1),this):(e.setFromMatrixColumn(this,0),t.setFromMatrixColumn(this,1),n.setFromMatrixColumn(this,2),this)}makeBasis(e,t,n){return this.set(e.x,t.x,n.x,0,e.y,t.y,n.y,0,e.z,t.z,n.z,0,0,0,0,1),this}extractRotation(e){if(e.determinantAffine()===0)return this.identity();let t=this.elements,n=e.elements,s=1/Kn.setFromMatrixColumn(e,0).length(),r=1/Kn.setFromMatrixColumn(e,1).length(),o=1/Kn.setFromMatrixColumn(e,2).length();return t[0]=n[0]*s,t[1]=n[1]*s,t[2]=n[2]*s,t[3]=0,t[4]=n[4]*r,t[5]=n[5]*r,t[6]=n[6]*r,t[7]=0,t[8]=n[8]*o,t[9]=n[9]*o,t[10]=n[10]*o,t[11]=0,t[12]=0,t[13]=0,t[14]=0,t[15]=1,this}makeRotationFromEuler(e){let t=this.elements,n=e.x,s=e.y,r=e.z,o=Math.cos(n),a=Math.sin(n),l=Math.cos(s),c=Math.sin(s),u=Math.cos(r),f=Math.sin(r);if(e.order==="XYZ"){let h=o*u,d=o*f,p=a*u,m=a*f;t[0]=l*u,t[4]=-l*f,t[8]=c,t[1]=d+p*c,t[5]=h-m*c,t[9]=-a*l,t[2]=m-h*c,t[6]=p+d*c,t[10]=o*l}else if(e.order==="YXZ"){let h=l*u,d=l*f,p=c*u,m=c*f;t[0]=h+m*a,t[4]=p*a-d,t[8]=o*c,t[1]=o*f,t[5]=o*u,t[9]=-a,t[2]=d*a-p,t[6]=m+h*a,t[10]=o*l}else if(e.order==="ZXY"){let h=l*u,d=l*f,p=c*u,m=c*f;t[0]=h-m*a,t[4]=-o*f,t[8]=p+d*a,t[1]=d+p*a,t[5]=o*u,t[9]=m-h*a,t[2]=-o*c,t[6]=a,t[10]=o*l}else if(e.order==="ZYX"){let h=o*u,d=o*f,p=a*u,m=a*f;t[0]=l*u,t[4]=p*c-d,t[8]=h*c+m,t[1]=l*f,t[5]=m*c+h,t[9]=d*c-p,t[2]=-c,t[6]=a*l,t[10]=o*l}else if(e.order==="YZX"){let h=o*l,d=o*c,p=a*l,m=a*c;t[0]=l*u,t[4]=m-h*f,t[8]=p*f+d,t[1]=f,t[5]=o*u,t[9]=-a*u,t[2]=-c*u,t[6]=d*f+p,t[10]=h-m*f}else if(e.order==="XZY"){let h=o*l,d=o*c,p=a*l,m=a*c;t[0]=l*u,t[4]=-f,t[8]=c*u,t[1]=h*f+m,t[5]=o*u,t[9]=d*f-p,t[2]=p*f-d,t[6]=a*u,t[10]=m*f+h}return t[3]=0,t[7]=0,t[11]=0,t[12]=0,t[13]=0,t[14]=0,t[15]=1,this}makeRotationFromQuaternion(e){return this.compose(_p,e,xp)}lookAt(e,t,n){let s=this.elements;return Ze.subVectors(e,t),Ze.lengthSq()===0&&(Ze.z=1),Ze.normalize(),Kt.crossVectors(n,Ze),Kt.lengthSq()===0&&(Math.abs(n.z)===1?Ze.x+=1e-4:Ze.z+=1e-4,Ze.normalize(),Kt.crossVectors(n,Ze)),Kt.normalize(),Ws.crossVectors(Ze,Kt),s[0]=Kt.x,s[4]=Ws.x,s[8]=Ze.x,s[1]=Kt.y,s[5]=Ws.y,s[9]=Ze.y,s[2]=Kt.z,s[6]=Ws.z,s[10]=Ze.z,this}multiply(e){return this.multiplyMatrices(this,e)}premultiply(e){return this.multiplyMatrices(e,this)}multiplyMatrices(e,t){let n=e.elements,s=t.elements,r=this.elements,o=n[0],a=n[4],l=n[8],c=n[12],u=n[1],f=n[5],h=n[9],d=n[13],p=n[2],m=n[6],g=n[10],_=n[14],x=n[3],v=n[7],y=n[11],S=n[15],A=s[0],T=s[4],M=s[8],E=s[12],w=s[1],P=s[5],R=s[9],C=s[13],N=s[2],I=s[6],L=s[10],U=s[14],F=s[3],D=s[7],O=s[11],B=s[15];return r[0]=o*A+a*w+l*N+c*F,r[4]=o*T+a*P+l*I+c*D,r[8]=o*M+a*R+l*L+c*O,r[12]=o*E+a*C+l*U+c*B,r[1]=u*A+f*w+h*N+d*F,r[5]=u*T+f*P+h*I+d*D,r[9]=u*M+f*R+h*L+d*O,r[13]=u*E+f*C+h*U+d*B,r[2]=p*A+m*w+g*N+_*F,r[6]=p*T+m*P+g*I+_*D,r[10]=p*M+m*R+g*L+_*O,r[14]=p*E+m*C+g*U+_*B,r[3]=x*A+v*w+y*N+S*F,r[7]=x*T+v*P+y*I+S*D,r[11]=x*M+v*R+y*L+S*O,r[15]=x*E+v*C+y*U+S*B,this}multiplyScalar(e){let t=this.elements;return t[0]*=e,t[4]*=e,t[8]*=e,t[12]*=e,t[1]*=e,t[5]*=e,t[9]*=e,t[13]*=e,t[2]*=e,t[6]*=e,t[10]*=e,t[14]*=e,t[3]*=e,t[7]*=e,t[11]*=e,t[15]*=e,this}determinant(){let e=this.elements,t=e[0],n=e[4],s=e[8],r=e[12],o=e[1],a=e[5],l=e[9],c=e[13],u=e[2],f=e[6],h=e[10],d=e[14],p=e[3],m=e[7],g=e[11],_=e[15],x=l*d-c*h,v=a*d-c*f,y=a*h-l*f,S=o*d-c*u,A=o*h-l*u,T=o*f-a*u;return t*(m*x-g*v+_*y)-n*(p*x-g*S+_*A)+s*(p*v-m*S+_*T)-r*(p*y-m*A+g*T)}determinantAffine(){let e=this.elements,t=e[0],n=e[4],s=e[8],r=e[1],o=e[5],a=e[9],l=e[2],c=e[6],u=e[10];return t*(o*u-a*c)-n*(r*u-a*l)+s*(r*c-o*l)}transpose(){let e=this.elements,t;return t=e[1],e[1]=e[4],e[4]=t,t=e[2],e[2]=e[8],e[8]=t,t=e[6],e[6]=e[9],e[9]=t,t=e[3],e[3]=e[12],e[12]=t,t=e[7],e[7]=e[13],e[13]=t,t=e[11],e[11]=e[14],e[14]=t,this}setPosition(e,t,n){let s=this.elements;return e.isVector3?(s[12]=e.x,s[13]=e.y,s[14]=e.z):(s[12]=e,s[13]=t,s[14]=n),this}invert(){let e=this.elements,t=e[0],n=e[1],s=e[2],r=e[3],o=e[4],a=e[5],l=e[6],c=e[7],u=e[8],f=e[9],h=e[10],d=e[11],p=e[12],m=e[13],g=e[14],_=e[15],x=t*a-n*o,v=t*l-s*o,y=t*c-r*o,S=n*l-s*a,A=n*c-r*a,T=s*c-r*l,M=u*m-f*p,E=u*g-h*p,w=u*_-d*p,P=f*g-h*m,R=f*_-d*m,C=h*_-d*g,N=x*C-v*R+y*P+S*w-A*E+T*M;if(N===0)return this.set(0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0);let I=1/N;return e[0]=(a*C-l*R+c*P)*I,e[1]=(s*R-n*C-r*P)*I,e[2]=(m*T-g*A+_*S)*I,e[3]=(h*A-f*T-d*S)*I,e[4]=(l*w-o*C-c*E)*I,e[5]=(t*C-s*w+r*E)*I,e[6]=(g*y-p*T-_*v)*I,e[7]=(u*T-h*y+d*v)*I,e[8]=(o*R-a*w+c*M)*I,e[9]=(n*w-t*R-r*M)*I,e[10]=(p*A-m*y+_*x)*I,e[11]=(f*y-u*A-d*x)*I,e[12]=(a*E-o*P-l*M)*I,e[13]=(t*P-n*E+s*M)*I,e[14]=(m*v-p*S-g*x)*I,e[15]=(u*S-f*v+h*x)*I,this}scale(e){let t=this.elements,n=e.x,s=e.y,r=e.z;return t[0]*=n,t[4]*=s,t[8]*=r,t[1]*=n,t[5]*=s,t[9]*=r,t[2]*=n,t[6]*=s,t[10]*=r,t[3]*=n,t[7]*=s,t[11]*=r,this}getMaxScaleOnAxis(){let e=this.elements,t=e[0]*e[0]+e[1]*e[1]+e[2]*e[2],n=e[4]*e[4]+e[5]*e[5]+e[6]*e[6],s=e[8]*e[8]+e[9]*e[9]+e[10]*e[10];return Math.sqrt(Math.max(t,n,s))}makeTranslation(e,t,n){return e.isVector3?this.set(1,0,0,e.x,0,1,0,e.y,0,0,1,e.z,0,0,0,1):this.set(1,0,0,e,0,1,0,t,0,0,1,n,0,0,0,1),this}makeRotationX(e){let t=Math.cos(e),n=Math.sin(e);return this.set(1,0,0,0,0,t,-n,0,0,n,t,0,0,0,0,1),this}makeRotationY(e){let t=Math.cos(e),n=Math.sin(e);return this.set(t,0,n,0,0,1,0,0,-n,0,t,0,0,0,0,1),this}makeRotationZ(e){let t=Math.cos(e),n=Math.sin(e);return this.set(t,-n,0,0,n,t,0,0,0,0,1,0,0,0,0,1),this}makeRotationAxis(e,t){let n=Math.cos(t),s=Math.sin(t),r=1-n,o=e.x,a=e.y,l=e.z,c=r*o,u=r*a;return this.set(c*o+n,c*a-s*l,c*l+s*a,0,c*a+s*l,u*a+n,u*l-s*o,0,c*l-s*a,u*l+s*o,r*l*l+n,0,0,0,0,1),this}makeScale(e,t,n){return this.set(e,0,0,0,0,t,0,0,0,0,n,0,0,0,0,1),this}makeShear(e,t,n,s,r,o){return this.set(1,n,r,0,e,1,o,0,t,s,1,0,0,0,0,1),this}compose(e,t,n){let s=this.elements,r=t._x,o=t._y,a=t._z,l=t._w,c=r+r,u=o+o,f=a+a,h=r*c,d=r*u,p=r*f,m=o*u,g=o*f,_=a*f,x=l*c,v=l*u,y=l*f,S=n.x,A=n.y,T=n.z;return s[0]=(1-(m+_))*S,s[1]=(d+y)*S,s[2]=(p-v)*S,s[3]=0,s[4]=(d-y)*A,s[5]=(1-(h+_))*A,s[6]=(g+x)*A,s[7]=0,s[8]=(p+v)*T,s[9]=(g-x)*T,s[10]=(1-(h+m))*T,s[11]=0,s[12]=e.x,s[13]=e.y,s[14]=e.z,s[15]=1,this}decompose(e,t,n){let s=this.elements;e.x=s[12],e.y=s[13],e.z=s[14];let r=this.determinantAffine();if(r===0)return n.set(1,1,1),t.identity(),this;let o=Kn.set(s[0],s[1],s[2]).length(),a=Kn.set(s[4],s[5],s[6]).length(),l=Kn.set(s[8],s[9],s[10]).length();r<0&&(o=-o),dt.copy(this);let c=1/o,u=1/a,f=1/l;return dt.elements[0]*=c,dt.elements[1]*=c,dt.elements[2]*=c,dt.elements[4]*=u,dt.elements[5]*=u,dt.elements[6]*=u,dt.elements[8]*=f,dt.elements[9]*=f,dt.elements[10]*=f,t.setFromRotationMatrix(dt),n.x=o,n.y=a,n.z=l,this}makePerspective(e,t,n,s,r,o,a=ns,l=!1){let c=this.elements,u=2*r/(t-e),f=2*r/(n-s),h=(t+e)/(t-e),d=(n+s)/(n-s),p,m;if(l)p=r/(o-r),m=o*r/(o-r);else if(a===ns)p=-(o+r)/(o-r),m=-2*o*r/(o-r);else if(a===fa)p=-o/(o-r),m=-o*r/(o-r);else throw new Error("THREE.Matrix4.makePerspective(): Invalid coordinate system: "+a);return c[0]=u,c[4]=0,c[8]=h,c[12]=0,c[1]=0,c[5]=f,c[9]=d,c[13]=0,c[2]=0,c[6]=0,c[10]=p,c[14]=m,c[3]=0,c[7]=0,c[11]=-1,c[15]=0,this}makeOrthographic(e,t,n,s,r,o,a=ns,l=!1){let c=this.elements,u=2/(t-e),f=2/(n-s),h=-(t+e)/(t-e),d=-(n+s)/(n-s),p,m;if(l)p=1/(o-r),m=o/(o-r);else if(a===ns)p=-2/(o-r),m=-(o+r)/(o-r);else if(a===fa)p=-1/(o-r),m=-r/(o-r);else throw new Error("THREE.Matrix4.makeOrthographic(): Invalid coordinate system: "+a);return c[0]=u,c[4]=0,c[8]=0,c[12]=h,c[1]=0,c[5]=f,c[9]=0,c[13]=d,c[2]=0,c[6]=0,c[10]=p,c[14]=m,c[3]=0,c[7]=0,c[11]=0,c[15]=1,this}equals(e){let t=this.elements,n=e.elements;for(let s=0;s<16;s++)if(t[s]!==n[s])return!1;return!0}fromArray(e,t=0){for(let n=0;n<16;n++)this.elements[n]=e[n+t];return this}toArray(e=[],t=0){let n=this.elements;return e[t]=n[0],e[t+1]=n[1],e[t+2]=n[2],e[t+3]=n[3],e[t+4]=n[4],e[t+5]=n[5],e[t+6]=n[6],e[t+7]=n[7],e[t+8]=n[8],e[t+9]=n[9],e[t+10]=n[10],e[t+11]=n[11],e[t+12]=n[12],e[t+13]=n[13],e[t+14]=n[14],e[t+15]=n[15],e}},Kn=new b,dt=new he,_p=new b(0,0,0),xp=new b(1,1,1),Kt=new b,Ws=new b,Ze=new b,Gc=new he,Wc=new Vt,rs=class i{constructor(e=0,t=0,n=0,s=i.DEFAULT_ORDER){this.isEuler=!0,this._x=e,this._y=t,this._z=n,this._order=s}get x(){return this._x}set x(e){this._x=e,this._onChangeCallback()}get y(){return this._y}set y(e){this._y=e,this._onChangeCallback()}get z(){return this._z}set z(e){this._z=e,this._onChangeCallback()}get order(){return this._order}set order(e){this._order=e,this._onChangeCallback()}set(e,t,n,s=this._order){return this._x=e,this._y=t,this._z=n,this._order=s,this._onChangeCallback(),this}clone(){return new this.constructor(this._x,this._y,this._z,this._order)}copy(e){return this._x=e._x,this._y=e._y,this._z=e._z,this._order=e._order,this._onChangeCallback(),this}setFromRotationMatrix(e,t=this._order,n=!0){let s=e.elements,r=s[0],o=s[4],a=s[8],l=s[1],c=s[5],u=s[9],f=s[2],h=s[6],d=s[10];switch(t){case"XYZ":this._y=Math.asin(Y(a,-1,1)),Math.abs(a)<.9999999?(this._x=Math.atan2(-u,d),this._z=Math.atan2(-o,r)):(this._x=Math.atan2(h,c),this._z=0);break;case"YXZ":this._x=Math.asin(-Y(u,-1,1)),Math.abs(u)<.9999999?(this._y=Math.atan2(a,d),this._z=Math.atan2(l,c)):(this._y=Math.atan2(-f,r),this._z=0);break;case"ZXY":this._x=Math.asin(Y(h,-1,1)),Math.abs(h)<.9999999?(this._y=Math.atan2(-f,d),this._z=Math.atan2(-o,c)):(this._y=0,this._z=Math.atan2(l,r));break;case"ZYX":this._y=Math.asin(-Y(f,-1,1)),Math.abs(f)<.9999999?(this._x=Math.atan2(h,d),this._z=Math.atan2(l,r)):(this._x=0,this._z=Math.atan2(-o,c));break;case"YZX":this._z=Math.asin(Y(l,-1,1)),Math.abs(l)<.9999999?(this._x=Math.atan2(-u,c),this._y=Math.atan2(-f,r)):(this._x=0,this._y=Math.atan2(a,d));break;case"XZY":this._z=Math.asin(-Y(o,-1,1)),Math.abs(o)<.9999999?(this._x=Math.atan2(h,c),this._y=Math.atan2(a,r)):(this._x=Math.atan2(-u,d),this._y=0);break;default:Te("Euler: .setFromRotationMatrix() encountered an unknown order: "+t)}return this._order=t,n===!0&&this._onChangeCallback(),this}setFromQuaternion(e,t,n){return Gc.makeRotationFromQuaternion(e),this.setFromRotationMatrix(Gc,t,n)}setFromVector3(e,t=this._order){return this.set(e.x,e.y,e.z,t)}reorder(e){return Wc.setFromEuler(this),this.setFromQuaternion(Wc,e)}equals(e){return e._x===this._x&&e._y===this._y&&e._z===this._z&&e._order===this._order}fromArray(e){return this._x=e[0],this._y=e[1],this._z=e[2],e[3]!==void 0&&(this._order=e[3]),this._onChangeCallback(),this}toArray(e=[],t=0){return e[t]=this._x,e[t+1]=this._y,e[t+2]=this._z,e[t+3]=this._order,e}_onChange(e){return this._onChangeCallback=e,this}_onChangeCallback(){}*[Symbol.iterator](){yield this._x,yield this._y,yield this._z,yield this._order}};rs.DEFAULT_ORDER="XYZ";var lr=class{constructor(){this.mask=1}set(e){this.mask=(1<<e|0)>>>0}enable(e){this.mask|=1<<e|0}enableAll(){this.mask=-1}toggle(e){this.mask^=1<<e|0}disable(e){this.mask&=~(1<<e|0)}disableAll(){this.mask=0}test(e){return(this.mask&e.mask)!==0}isEnabled(e){return(this.mask&(1<<e|0))!==0}},yp=0,Xc=new b,jn=new Vt,Ut=new he,Xs=new b,Ki=new b,vp=new b,Sp=new Vt,qc=new b(1,0,0),Yc=new b(0,1,0),Zc=new b(0,0,1),$c={type:"added"},Mp={type:"removed"},Qn={type:"childadded",child:null},Uo={type:"childremoved",child:null},En=class i extends Tn{constructor(){super(),this.isObject3D=!0,Object.defineProperty(this,"id",{value:yp++}),this.uuid=as(),this.name="",this.type="Object3D",this.parent=null,this.children=[],this.up=i.DEFAULT_UP.clone();let e=new b,t=new rs,n=new Vt,s=new b(1,1,1);function r(){n.setFromEuler(t,!1)}function o(){t.setFromQuaternion(n,void 0,!1)}t._onChange(r),n._onChange(o),Object.defineProperties(this,{position:{configurable:!0,enumerable:!0,value:e},rotation:{configurable:!0,enumerable:!0,value:t},quaternion:{configurable:!0,enumerable:!0,value:n},scale:{configurable:!0,enumerable:!0,value:s},modelViewMatrix:{value:new he},normalMatrix:{value:new q}}),this.matrix=new he,this.matrixWorld=new he,this.matrixAutoUpdate=i.DEFAULT_MATRIX_AUTO_UPDATE,this.matrixWorldAutoUpdate=i.DEFAULT_MATRIX_WORLD_AUTO_UPDATE,this.matrixWorldNeedsUpdate=!1,this.layers=new lr,this.visible=!0,this.castShadow=!1,this.receiveShadow=!1,this.frustumCulled=!0,this.renderOrder=0,this.animations=[],this.customDepthMaterial=void 0,this.customDistanceMaterial=void 0,this.static=!1,this.userData={},this.pivot=null}onBeforeShadow(){}onAfterShadow(){}onBeforeRender(){}onAfterRender(){}applyMatrix4(e){this.matrixAutoUpdate&&this.updateMatrix(),this.matrix.premultiply(e),this.matrix.decompose(this.position,this.quaternion,this.scale),this.pivot!==null&&this.position.copy(this.pivot).applyMatrix4(this.matrix).sub(this.pivot)}applyQuaternion(e){return this.quaternion.premultiply(e),this}setRotationFromAxisAngle(e,t){this.quaternion.setFromAxisAngle(e,t)}setRotationFromEuler(e){this.quaternion.setFromEuler(e,!0)}setRotationFromMatrix(e){this.quaternion.setFromRotationMatrix(e)}setRotationFromQuaternion(e){this.quaternion.copy(e)}rotateOnAxis(e,t){return jn.setFromAxisAngle(e,t),this.quaternion.multiply(jn),this}rotateOnWorldAxis(e,t){return jn.setFromAxisAngle(e,t),this.quaternion.premultiply(jn),this}rotateX(e){return this.rotateOnAxis(qc,e)}rotateY(e){return this.rotateOnAxis(Yc,e)}rotateZ(e){return this.rotateOnAxis(Zc,e)}translateOnAxis(e,t){return Xc.copy(e).applyQuaternion(this.quaternion),this.position.add(Xc.multiplyScalar(t)),this}translateX(e){return this.translateOnAxis(qc,e)}translateY(e){return this.translateOnAxis(Yc,e)}translateZ(e){return this.translateOnAxis(Zc,e)}localToWorld(e){return this.updateWorldMatrix(!0,!1),e.applyMatrix4(this.matrixWorld)}worldToLocal(e){return this.updateWorldMatrix(!0,!1),e.applyMatrix4(Ut.copy(this.matrixWorld).invert())}lookAt(e,t,n){e.isVector3?Xs.copy(e):Xs.set(e,t,n);let s=this.parent;this.updateWorldMatrix(!0,!1),Ki.setFromMatrixPosition(this.matrixWorld),this.isCamera||this.isLight?Ut.lookAt(Ki,Xs,this.up):Ut.lookAt(Xs,Ki,this.up),this.quaternion.setFromRotationMatrix(Ut),s&&(Ut.extractRotation(s.matrixWorld),jn.setFromRotationMatrix(Ut),this.quaternion.premultiply(jn.invert()))}add(e){if(arguments.length>1){for(let t=0;t<arguments.length;t++)this.add(arguments[t]);return this}return e===this?(pe("Object3D.add: object can't be added as a child of itself.",e),this):(e&&e.isObject3D?(e.removeFromParent(),e.parent=this,this.children.push(e),e.dispatchEvent($c),Qn.child=e,this.dispatchEvent(Qn),Qn.child=null):pe("Object3D.add: object not an instance of THREE.Object3D.",e),this)}remove(e){if(arguments.length>1){for(let n=0;n<arguments.length;n++)this.remove(arguments[n]);return this}let t=this.children.indexOf(e);return t!==-1&&(e.parent=null,this.children.splice(t,1),e.dispatchEvent(Mp),Uo.child=e,this.dispatchEvent(Uo),Uo.child=null),this}removeFromParent(){let e=this.parent;return e!==null&&e.remove(this),this}clear(){return this.remove(...this.children)}attach(e){return this.updateWorldMatrix(!0,!1),Ut.copy(this.matrixWorld).invert(),e.parent!==null&&(e.parent.updateWorldMatrix(!0,!1),Ut.multiply(e.parent.matrixWorld)),e.applyMatrix4(Ut),e.removeFromParent(),e.parent=this,this.children.push(e),e.updateWorldMatrix(!1,!0),e.dispatchEvent($c),Qn.child=e,this.dispatchEvent(Qn),Qn.child=null,this}getObjectById(e){return this.getObjectByProperty("id",e)}getObjectByName(e){return this.getObjectByProperty("name",e)}getObjectByProperty(e,t){if(this[e]===t)return this;for(let n=0,s=this.children.length;n<s;n++){let o=this.children[n].getObjectByProperty(e,t);if(o!==void 0)return o}}getObjectsByProperty(e,t,n=[]){this[e]===t&&n.push(this);let s=this.children;for(let r=0,o=s.length;r<o;r++)s[r].getObjectsByProperty(e,t,n);return n}getWorldPosition(e){return this.updateWorldMatrix(!0,!1),e.setFromMatrixPosition(this.matrixWorld)}getWorldQuaternion(e){return this.updateWorldMatrix(!0,!1),this.matrixWorld.decompose(Ki,e,vp),e}getWorldScale(e){return this.updateWorldMatrix(!0,!1),this.matrixWorld.decompose(Ki,Sp,e),e}getWorldDirection(e){this.updateWorldMatrix(!0,!1);let t=this.matrixWorld.elements;return e.set(t[8],t[9],t[10]).normalize()}raycast(){}intersectsFrustum(){return!0}traverse(e){e(this);let t=this.children;for(let n=0,s=t.length;n<s;n++)t[n].traverse(e)}traverseVisible(e){if(this.visible===!1)return;e(this);let t=this.children;for(let n=0,s=t.length;n<s;n++)t[n].traverseVisible(e)}traverseAncestors(e){let t=this.parent;t!==null&&(e(t),t.traverseAncestors(e))}updateMatrix(){this.matrix.compose(this.position,this.quaternion,this.scale);let e=this.pivot;if(e!==null){let t=e.x,n=e.y,s=e.z,r=this.matrix.elements;r[12]+=t-r[0]*t-r[4]*n-r[8]*s,r[13]+=n-r[1]*t-r[5]*n-r[9]*s,r[14]+=s-r[2]*t-r[6]*n-r[10]*s}this.matrixWorldNeedsUpdate=!0}updateMatrixWorld(e){this.matrixAutoUpdate&&this.updateMatrix(),(this.matrixWorldNeedsUpdate||e)&&(this.matrixWorldAutoUpdate===!0&&(this.parent===null?this.matrixWorld.copy(this.matrix):this.matrixWorld.multiplyMatrices(this.parent.matrixWorld,this.matrix)),this.matrixWorldNeedsUpdate=!1,e=!0);let t=this.children;for(let n=0,s=t.length;n<s;n++)t[n].updateMatrixWorld(e)}updateWorldMatrix(e,t,n=!1){let s=this.parent;if(e===!0&&s!==null&&s.updateWorldMatrix(!0,!1),this.matrixAutoUpdate&&this.updateMatrix(),(this.matrixWorldNeedsUpdate||n)&&(this.matrixWorldAutoUpdate===!0&&(this.parent===null?this.matrixWorld.copy(this.matrix):this.matrixWorld.multiplyMatrices(this.parent.matrixWorld,this.matrix)),this.matrixWorldNeedsUpdate=!1,n=!0),t===!0){let r=this.children;for(let o=0,a=r.length;o<a;o++)r[o].updateWorldMatrix(!1,!0,n)}}toJSON(e){let t=e===void 0||typeof e=="string",n={};t&&(e={geometries:{},materials:{},textures:{},images:{},shapes:{},skeletons:{},animations:{},nodes:{}},n.metadata={version:4.7,type:"Object",generator:"Object3D.toJSON"});let s={};s.uuid=this.uuid,s.type=this.type,s.name=this.name,s.castShadow=this.castShadow,s.receiveShadow=this.receiveShadow,s.visible=this.visible,s.frustumCulled=this.frustumCulled,s.renderOrder=this.renderOrder,s.static=this.static,s.matrixAutoUpdate=this.matrixAutoUpdate,Object.keys(this.userData).length>0&&(s.userData=this.userData),s.layers=this.layers.mask,s.matrix=this.matrix.toArray(),s.up=this.up.toArray(),this.pivot!==null&&(s.pivot=this.pivot.toArray()),this.morphTargetDictionary!==void 0&&(s.morphTargetDictionary=Object.assign({},this.morphTargetDictionary)),this.morphTargetInfluences!==void 0&&(s.morphTargetInfluences=this.morphTargetInfluences.slice()),this.isInstancedMesh&&(s.type="InstancedMesh",s.count=this.count,s.instanceMatrix=this.instanceMatrix.toJSON(),this.instanceColor!==null&&(s.instanceColor=this.instanceColor.toJSON())),this.isBatchedMesh&&(s.type="BatchedMesh",s.perObjectFrustumCulled=this.perObjectFrustumCulled,s.sortObjects=this.sortObjects,s.drawRanges=this._drawRanges,s.reservedRanges=this._reservedRanges,s.geometryInfo=this._geometryInfo.map(a=>({...a,boundingBox:a.boundingBox?a.boundingBox.toJSON():void 0,boundingSphere:a.boundingSphere?a.boundingSphere.toJSON():void 0})),s.instanceInfo=this._instanceInfo.map(a=>({...a})),s.availableInstanceIds=this._availableInstanceIds.slice(),s.availableGeometryIds=this._availableGeometryIds.slice(),s.nextIndexStart=this._nextIndexStart,s.nextVertexStart=this._nextVertexStart,s.geometryCount=this._geometryCount,s.maxInstanceCount=this._maxInstanceCount,s.maxVertexCount=this._maxVertexCount,s.maxIndexCount=this._maxIndexCount,s.geometryInitialized=this._geometryInitialized,s.matricesTexture=this._matricesTexture.toJSON(e),s.indirectTexture=this._indirectTexture.toJSON(e),this._colorsTexture!==null&&(s.colorsTexture=this._colorsTexture.toJSON(e)),this.boundingSphere!==null&&(s.boundingSphere=this.boundingSphere.toJSON()),this.boundingBox!==null&&(s.boundingBox=this.boundingBox.toJSON()));function r(a,l){return a[l.uuid]===void 0&&(a[l.uuid]=l.toJSON(e)),l.uuid}if(this.isScene)this.background&&(this.background.isColor?s.background=this.background.toJSON():this.background.isTexture&&(s.background=this.background.toJSON(e).uuid)),this.environment&&this.environment.isTexture&&this.environment.isRenderTargetTexture!==!0&&(s.environment=this.environment.toJSON(e).uuid);else if(this.isMesh||this.isLine||this.isPoints){s.geometry=r(e.geometries,this.geometry);let a=this.geometry.parameters;if(a!==void 0&&a.shapes!==void 0){let l=a.shapes;if(Array.isArray(l))for(let c=0,u=l.length;c<u;c++){let f=l[c];r(e.shapes,f)}else r(e.shapes,l)}}if(this.isSkinnedMesh&&(s.bindMode=this.bindMode,s.bindMatrix=this.bindMatrix.toArray(),this.skeleton!==void 0&&(r(e.skeletons,this.skeleton),s.skeleton=this.skeleton.uuid)),this.material!==void 0)if(Array.isArray(this.material)){let a=[];for(let l=0,c=this.material.length;l<c;l++)a.push(r(e.materials,this.material[l]));s.material=a}else s.material=r(e.materials,this.material);if(this.children.length>0){s.children=[];for(let a=0;a<this.children.length;a++)s.children.push(this.children[a].toJSON(e).object)}if(this.animations.length>0){s.animations=[];for(let a=0;a<this.animations.length;a++){let l=this.animations[a];s.animations.push(r(e.animations,l))}}if(t){let a=o(e.geometries),l=o(e.materials),c=o(e.textures),u=o(e.images),f=o(e.shapes),h=o(e.skeletons),d=o(e.animations),p=o(e.nodes);a.length>0&&(n.geometries=a),l.length>0&&(n.materials=l),c.length>0&&(n.textures=c),u.length>0&&(n.images=u),f.length>0&&(n.shapes=f),h.length>0&&(n.skeletons=h),d.length>0&&(n.animations=d),p.length>0&&(n.nodes=p)}return n.object=s,n;function o(a){let l=[];for(let c in a){let u=a[c];delete u.metadata,l.push(u)}return l}}clone(e){return new this.constructor().copy(this,e)}copy(e,t=!0){if(this.name=e.name,this.up.copy(e.up),this.position.copy(e.position),this.rotation.order=e.rotation.order,this.quaternion.copy(e.quaternion),this.scale.copy(e.scale),this.pivot=e.pivot!==null?e.pivot.clone():null,this.matrix.copy(e.matrix),this.matrixWorld.copy(e.matrixWorld),this.matrixAutoUpdate=e.matrixAutoUpdate,this.matrixWorldAutoUpdate=e.matrixWorldAutoUpdate,this.matrixWorldNeedsUpdate=e.matrixWorldNeedsUpdate,this.layers.mask=e.layers.mask,this.visible=e.visible,this.castShadow=e.castShadow,this.receiveShadow=e.receiveShadow,this.frustumCulled=e.frustumCulled,this.renderOrder=e.renderOrder,this.static=e.static,this.animations=e.animations.slice(),this.userData=JSON.parse(JSON.stringify(e.userData)),t===!0)for(let n=0;n<e.children.length;n++){let s=e.children[n];this.add(s.clone())}return this}dispose(){this.dispatchEvent({type:"dispose"})}};En.DEFAULT_UP=new b(0,1,0);En.DEFAULT_MATRIX_AUTO_UPDATE=!0;En.DEFAULT_MATRIX_WORLD_AUTO_UPDATE=!0;var xu={aliceblue:15792383,antiquewhite:16444375,aqua:65535,aquamarine:8388564,azure:15794175,beige:16119260,bisque:16770244,black:0,blanchedalmond:16772045,blue:255,blueviolet:9055202,brown:10824234,burlywood:14596231,cadetblue:6266528,chartreuse:8388352,chocolate:13789470,coral:16744272,cornflowerblue:6591981,cornsilk:16775388,crimson:14423100,cyan:65535,darkblue:139,darkcyan:35723,darkgoldenrod:12092939,darkgray:11119017,darkgreen:25600,darkgrey:11119017,darkkhaki:12433259,darkmagenta:9109643,darkolivegreen:5597999,darkorange:16747520,darkorchid:10040012,darkred:9109504,darksalmon:15308410,darkseagreen:9419919,darkslateblue:4734347,darkslategray:3100495,darkslategrey:3100495,darkturquoise:52945,darkviolet:9699539,deeppink:16716947,deepskyblue:49151,dimgray:6908265,dimgrey:6908265,dodgerblue:2003199,firebrick:11674146,floralwhite:16775920,forestgreen:2263842,fuchsia:16711935,gainsboro:14474460,ghostwhite:16316671,gold:16766720,goldenrod:14329120,gray:8421504,green:32768,greenyellow:11403055,grey:8421504,honeydew:15794160,hotpink:16738740,indianred:13458524,indigo:4915330,ivory:16777200,khaki:15787660,lavender:15132410,lavenderblush:16773365,lawngreen:8190976,lemonchiffon:16775885,lightblue:11393254,lightcoral:15761536,lightcyan:14745599,lightgoldenrodyellow:16448210,lightgray:13882323,lightgreen:9498256,lightgrey:13882323,lightpink:16758465,lightsalmon:16752762,lightseagreen:2142890,lightskyblue:8900346,lightslategray:7833753,lightslategrey:7833753,lightsteelblue:11584734,lightyellow:16777184,lime:65280,limegreen:3329330,linen:16445670,magenta:16711935,maroon:8388608,mediumaquamarine:6737322,mediumblue:205,mediumorchid:12211667,mediumpurple:9662683,mediumseagreen:3978097,mediumslateblue:8087790,mediumspringgreen:64154,mediumturquoise:4772300,mediumvioletred:13047173,midnightblue:1644912,mintcream:16121850,mistyrose:16770273,moccasin:16770229,navajowhite:16768685,navy:128,oldlace:16643558,olive:8421376,olivedrab:7048739,orange:16753920,orangered:16729344,orchid:14315734,palegoldenrod:15657130,palegreen:10025880,paleturquoise:11529966,palevioletred:14381203,papayawhip:16773077,peachpuff:16767673,peru:13468991,pink:16761035,plum:14524637,powderblue:11591910,purple:8388736,rebeccapurple:6697881,red:16711680,rosybrown:12357519,royalblue:4286945,saddlebrown:9127187,salmon:16416882,sandybrown:16032864,seagreen:3050327,seashell:16774638,sienna:10506797,silver:12632256,skyblue:8900331,slateblue:6970061,slategray:7372944,slategrey:7372944,snow:16775930,springgreen:65407,steelblue:4620980,tan:13808780,teal:32896,thistle:14204888,tomato:16737095,turquoise:4251856,violet:15631086,wheat:16113331,white:16777215,whitesmoke:16119285,yellow:16776960,yellowgreen:10145074},jt={h:0,s:0,l:0},qs={h:0,s:0,l:0};function Oo(i,e,t){return t<0&&(t+=1),t>1&&(t-=1),t<1/6?i+(e-i)*6*t:t<1/2?e:t<2/3?i+(e-i)*6*(2/3-t):i}var Ae=class{constructor(e,t,n){return this.isColor=!0,this.r=1,this.g=1,this.b=1,this.set(e,t,n)}set(e,t,n){if(t===void 0&&n===void 0){let s=e;s&&s.isColor?this.copy(s):typeof s=="number"?this.setHex(s):typeof s=="string"&&this.setStyle(s)}else this.setRGB(e,t,n);return this}setScalar(e){return this.r=e,this.g=e,this.b=e,this}setHex(e,t=rt){return e=Math.floor(e),this.r=(e>>16&255)/255,this.g=(e>>8&255)/255,this.b=(e&255)/255,st.colorSpaceToWorking(this,t),this}setRGB(e,t,n,s=st.workingColorSpace){return this.r=e,this.g=t,this.b=n,st.colorSpaceToWorking(this,s),this}setHSL(e,t,n,s=st.workingColorSpace){if(e=Aa(e,1),t=Y(t,0,1),n=Y(n,0,1),t===0)this.r=this.g=this.b=n;else{let r=n<=.5?n*(1+t):n+t-n*t,o=2*n-r;this.r=Oo(o,r,e+1/3),this.g=Oo(o,r,e),this.b=Oo(o,r,e-1/3)}return st.colorSpaceToWorking(this,s),this}setStyle(e,t=rt){function n(r){r!==void 0&&parseFloat(r)<1&&Te("Color: Alpha component of "+e+" will be ignored.")}let s;if(s=/^(\w+)\(([^\)]*)\)/.exec(e)){let r,o=s[1],a=s[2];switch(o){case"rgb":case"rgba":if(r=/^\s*(\d+)\s*,\s*(\d+)\s*,\s*(\d+)\s*(?:,\s*(\d+(?:\.\d+)?|\.\d+)\s*)?$/.exec(a))return n(r[4]),this.setRGB(Math.min(255,parseInt(r[1],10))/255,Math.min(255,parseInt(r[2],10))/255,Math.min(255,parseInt(r[3],10))/255,t);if(r=/^\s*(\d+(?:\.\d+)?|\.\d+)\%\s*,\s*(\d+(?:\.\d+)?|\.\d+)\%\s*,\s*(\d+(?:\.\d+)?|\.\d+)\%\s*(?:,\s*(\d+(?:\.\d+)?|\.\d+)\s*)?$/.exec(a))return n(r[4]),this.setRGB(Math.min(100,parseFloat(r[1]))/100,Math.min(100,parseFloat(r[2]))/100,Math.min(100,parseFloat(r[3]))/100,t);break;case"hsl":case"hsla":if(r=/^\s*([+-]?(?:\d+(?:\.\d+)?|\.\d+))\s*,\s*(\d+(?:\.\d+)?|\.\d+)\%\s*,\s*(\d+(?:\.\d+)?|\.\d+)\%\s*(?:,\s*(\d+(?:\.\d+)?|\.\d+)\s*)?$/.exec(a))return n(r[4]),this.setHSL(parseFloat(r[1])/360,parseFloat(r[2])/100,parseFloat(r[3])/100,t);break;default:Te("Color: Unknown color model "+e)}}else if(s=/^\#([A-Fa-f\d]+)$/.exec(e)){let r=s[1],o=r.length;if(o===3)return this.setRGB(parseInt(r.charAt(0),16)/15,parseInt(r.charAt(1),16)/15,parseInt(r.charAt(2),16)/15,t);if(o===6)return this.setHex(parseInt(r,16),t);Te("Color: Invalid hex color "+e)}else if(e&&e.length>0)return this.setColorName(e,t);return this}setColorName(e,t=rt){let n=xu[e.toLowerCase()];return n!==void 0?this.setHex(n,t):Te("Color: Unknown color "+e),this}clone(){return new this.constructor(this.r,this.g,this.b)}copy(e){return this.r=e.r,this.g=e.g,this.b=e.b,this}copySRGBToLinear(e){return this.r=zt(e.r),this.g=zt(e.g),this.b=zt(e.b),this}copyLinearToSRGB(e){return this.r=ci(e.r),this.g=ci(e.g),this.b=ci(e.b),this}convertSRGBToLinear(){return this.copySRGBToLinear(this),this}convertLinearToSRGB(){return this.copyLinearToSRGB(this),this}getHex(e=rt){return st.workingToColorSpace(Ue.copy(this),e),Math.round(Y(Ue.r*255,0,255))*65536+Math.round(Y(Ue.g*255,0,255))*256+Math.round(Y(Ue.b*255,0,255))}getHexString(e=rt){return("000000"+this.getHex(e).toString(16)).slice(-6)}getHSL(e,t=st.workingColorSpace){st.workingToColorSpace(Ue.copy(this),t);let n=Ue.r,s=Ue.g,r=Ue.b,o=Math.max(n,s,r),a=Math.min(n,s,r),l,c,u=(a+o)/2;if(a===o)l=0,c=0;else{let f=o-a;switch(c=u<=.5?f/(o+a):f/(2-o-a),o){case n:l=(s-r)/f+(s<r?6:0);break;case s:l=(r-n)/f+2;break;case r:l=(n-s)/f+4;break}l/=6}return e.h=l,e.s=c,e.l=u,e}getRGB(e,t=st.workingColorSpace){return st.workingToColorSpace(Ue.copy(this),t),e.r=Ue.r,e.g=Ue.g,e.b=Ue.b,e}getStyle(e=rt){st.workingToColorSpace(Ue.copy(this),e);let t=Ue.r,n=Ue.g,s=Ue.b;return e!==rt?`color(${e} ${t.toFixed(3)} ${n.toFixed(3)} ${s.toFixed(3)})`:`rgb(${Math.round(t*255)},${Math.round(n*255)},${Math.round(s*255)})`}offsetHSL(e,t,n){return this.getHSL(jt),this.setHSL(jt.h+e,jt.s+t,jt.l+n)}add(e){return this.r+=e.r,this.g+=e.g,this.b+=e.b,this}addColors(e,t){return this.r=e.r+t.r,this.g=e.g+t.g,this.b=e.b+t.b,this}addScalar(e){return this.r+=e,this.g+=e,this.b+=e,this}sub(e){return this.r=Math.max(0,this.r-e.r),this.g=Math.max(0,this.g-e.g),this.b=Math.max(0,this.b-e.b),this}multiply(e){return this.r*=e.r,this.g*=e.g,this.b*=e.b,this}multiplyScalar(e){return this.r*=e,this.g*=e,this.b*=e,this}lerp(e,t){return this.r+=(e.r-this.r)*t,this.g+=(e.g-this.g)*t,this.b+=(e.b-this.b)*t,this}lerpColors(e,t,n){return this.r=e.r+(t.r-e.r)*n,this.g=e.g+(t.g-e.g)*n,this.b=e.b+(t.b-e.b)*n,this}lerpHSL(e,t){this.getHSL(jt),e.getHSL(qs);let n=is(jt.h,qs.h,t),s=is(jt.s,qs.s,t),r=is(jt.l,qs.l,t);return this.setHSL(n,s,r),this}setFromVector3(e){return this.r=e.x,this.g=e.y,this.b=e.z,this}applyMatrix3(e){let t=this.r,n=this.g,s=this.b,r=e.elements;return this.r=r[0]*t+r[3]*n+r[6]*s,this.g=r[1]*t+r[4]*n+r[7]*s,this.b=r[2]*t+r[5]*n+r[8]*s,this}equals(e){return e.r===this.r&&e.g===this.g&&e.b===this.b}fromArray(e,t=0){return this.r=e[t],this.g=e[t+1],this.b=e[t+2],this}toArray(e=[],t=0){return e[t]=this.r,e[t+1]=this.g,e[t+2]=this.b,e}fromBufferAttribute(e,t){return this.r=e.getX(t),this.g=e.getY(t),this.b=e.getZ(t),this}toJSON(){return this.getHex()}*[Symbol.iterator](){yield this.r,yield this.g,yield this.b}},Ue=new Ae;Ae.NAMES=xu;var pt=new b,Ot=new b,Fo=new b,Ft=new b,ei=new b,ti=new b,Jc=new b,Bo=new b,ko=new b,zo=new b,Vo=new hi,Ho=new hi,Go=new hi,gt=class i{constructor(e=new b,t=new b,n=new b){this.a=e,this.b=t,this.c=n}static getNormal(e,t,n,s){s.subVectors(n,t),pt.subVectors(e,t),s.cross(pt);let r=s.lengthSq();return r>0?s.multiplyScalar(1/Math.sqrt(r)):s.set(0,0,0)}static getBarycoord(e,t,n,s,r){pt.subVectors(s,t),Ot.subVectors(n,t),Fo.subVectors(e,t);let o=pt.dot(pt),a=pt.dot(Ot),l=pt.dot(Fo),c=Ot.dot(Ot),u=Ot.dot(Fo),f=o*c-a*a;if(f===0)return r.set(0,0,0),null;let h=1/f,d=(c*l-a*u)*h,p=(o*u-a*l)*h;return r.set(1-d-p,p,d)}static containsPoint(e,t,n,s){return this.getBarycoord(e,t,n,s,Ft)===null?!1:Ft.x>=0&&Ft.y>=0&&Ft.x+Ft.y<=1}static getInterpolation(e,t,n,s,r,o,a,l){return this.getBarycoord(e,t,n,s,Ft)===null?(l.x=0,l.y=0,"z"in l&&(l.z=0),"w"in l&&(l.w=0),null):(l.setScalar(0),l.addScaledVector(r,Ft.x),l.addScaledVector(o,Ft.y),l.addScaledVector(a,Ft.z),l)}static getInterpolatedAttribute(e,t,n,s,r,o){return Vo.setScalar(0),Ho.setScalar(0),Go.setScalar(0),Vo.fromBufferAttribute(e,t),Ho.fromBufferAttribute(e,n),Go.fromBufferAttribute(e,s),o.setScalar(0),o.addScaledVector(Vo,r.x),o.addScaledVector(Ho,r.y),o.addScaledVector(Go,r.z),o}static isFrontFacing(e,t,n,s){return pt.subVectors(n,t),Ot.subVectors(e,t),pt.cross(Ot).dot(s)<0}set(e,t,n){return this.a.copy(e),this.b.copy(t),this.c.copy(n),this}setFromPointsAndIndices(e,t,n,s){return this.a.copy(e[t]),this.b.copy(e[n]),this.c.copy(e[s]),this}setFromAttributeAndIndices(e,t,n,s){return this.a.fromBufferAttribute(e,t),this.b.fromBufferAttribute(e,n),this.c.fromBufferAttribute(e,s),this}clone(){return new this.constructor().copy(this)}copy(e){return this.a.copy(e.a),this.b.copy(e.b),this.c.copy(e.c),this}getArea(){return pt.subVectors(this.c,this.b),Ot.subVectors(this.a,this.b),pt.cross(Ot).length()*.5}getMidpoint(e){return e.addVectors(this.a,this.b).add(this.c).multiplyScalar(1/3)}getNormal(e){return i.getNormal(this.a,this.b,this.c,e)}getPlane(e){return e.setFromCoplanarPoints(this.a,this.b,this.c)}getBarycoord(e,t){return i.getBarycoord(e,this.a,this.b,this.c,t)}getInterpolation(e,t,n,s,r){return i.getInterpolation(e,this.a,this.b,this.c,t,n,s,r)}containsPoint(e){return i.containsPoint(e,this.a,this.b,this.c)}isFrontFacing(e){return i.isFrontFacing(this.a,this.b,this.c,e)}intersectsBox(e){return e.intersectsTriangle(this)}closestPointToPoint(e,t){let n=this.a,s=this.b,r=this.c,o,a;ei.subVectors(s,n),ti.subVectors(r,n),Bo.subVectors(e,n);let l=ei.dot(Bo),c=ti.dot(Bo);if(l<=0&&c<=0)return t.copy(n);ko.subVectors(e,s);let u=ei.dot(ko),f=ti.dot(ko);if(u>=0&&f<=u)return t.copy(s);let h=l*f-u*c;if(h<=0&&l>=0&&u<=0&&l-u>0)return o=l/(l-u),t.copy(n).addScaledVector(ei,o);zo.subVectors(e,r);let d=ei.dot(zo),p=ti.dot(zo);if(p>=0&&d<=p)return t.copy(r);let m=d*c-l*p;if(m<=0&&c>=0&&p<=0)return a=c/(c-p),t.copy(n).addScaledVector(ti,a);let g=u*p-d*f;if(g<=0&&f-u>=0&&d-p>=0)return Jc.subVectors(r,s),a=(f-u)/(f-u+(d-p)),t.copy(s).addScaledVector(Jc,a);let _=1/(g+m+h);return o=m*_,a=h*_,t.copy(n).addScaledVector(ei,o).addScaledVector(ti,a)}equals(e){return e.a.equals(this.a)&&e.b.equals(this.b)&&e.c.equals(this.c)}},K=class{constructor(e=new b(1/0,1/0,1/0),t=new b(-1/0,-1/0,-1/0)){this.isBox3=!0,this.min=e,this.max=t}set(e,t){return this.min.copy(e),this.max.copy(t),this}setFromArray(e){this.makeEmpty();for(let t=0,n=e.length;t<n;t+=3)this.expandByPoint(mt.fromArray(e,t));return this}setFromBufferAttribute(e){this.makeEmpty();for(let t=0,n=e.count;t<n;t++)this.expandByPoint(mt.fromBufferAttribute(e,t));return this}setFromPoints(e){this.makeEmpty();for(let t=0,n=e.length;t<n;t++)this.expandByPoint(e[t]);return this}setFromCenterAndSize(e,t){let n=mt.copy(t).multiplyScalar(.5);return this.min.copy(e).sub(n),this.max.copy(e).add(n),this}setFromObject(e,t=!1){return this.makeEmpty(),this.expandByObject(e,t)}clone(){return new this.constructor().copy(this)}copy(e){return this.min.copy(e.min),this.max.copy(e.max),this}makeEmpty(){return this.min.x=this.min.y=this.min.z=1/0,this.max.x=this.max.y=this.max.z=-1/0,this}isEmpty(){return this.max.x<this.min.x||this.max.y<this.min.y||this.max.z<this.min.z}getCenter(e){return this.isEmpty()?e.set(0,0,0):e.addVectors(this.min,this.max).multiplyScalar(.5)}getSize(e){return this.isEmpty()?e.set(0,0,0):e.subVectors(this.max,this.min)}expandByPoint(e){return this.min.min(e),this.max.max(e),this}expandByVector(e){return this.min.sub(e),this.max.add(e),this}expandByScalar(e){return this.min.addScalar(-e),this.max.addScalar(e),this}expandByObject(e,t=!1){e.updateWorldMatrix(!1,!1);let n=e.geometry;if(n!==void 0){let r=n.getAttribute("position");if(t===!0&&r!==void 0&&e.isInstancedMesh!==!0&&e.isBatchedMesh!==!0)for(let o=0,a=r.count;o<a;o++)e.isMesh===!0?e.getVertexPosition(o,mt):mt.fromBufferAttribute(r,o),mt.applyMatrix4(e.matrixWorld),this.expandByPoint(mt);else e.boundingBox!==void 0?(e.boundingBox===null&&e.computeBoundingBox(),Ys.copy(e.boundingBox)):(n.boundingBox===null&&n.computeBoundingBox(),Ys.copy(n.boundingBox)),Ys.applyMatrix4(e.matrixWorld),this.union(Ys)}let s=e.children;for(let r=0,o=s.length;r<o;r++)this.expandByObject(s[r],t);return this}containsPoint(e){return e.x>=this.min.x&&e.x<=this.max.x&&e.y>=this.min.y&&e.y<=this.max.y&&e.z>=this.min.z&&e.z<=this.max.z}containsBox(e){return this.min.x<=e.min.x&&e.max.x<=this.max.x&&this.min.y<=e.min.y&&e.max.y<=this.max.y&&this.min.z<=e.min.z&&e.max.z<=this.max.z}getParameter(e,t){return t.set((e.x-this.min.x)/(this.max.x-this.min.x),(e.y-this.min.y)/(this.max.y-this.min.y),(e.z-this.min.z)/(this.max.z-this.min.z))}intersectsBox(e){return e.max.x>=this.min.x&&e.min.x<=this.max.x&&e.max.y>=this.min.y&&e.min.y<=this.max.y&&e.max.z>=this.min.z&&e.min.z<=this.max.z}intersectsSphere(e){return this.clampPoint(e.center,mt),mt.distanceToSquared(e.center)<=e.radius*e.radius}intersectsPlane(e){let t,n;return e.normal.x>0?(t=e.normal.x*this.min.x,n=e.normal.x*this.max.x):(t=e.normal.x*this.max.x,n=e.normal.x*this.min.x),e.normal.y>0?(t+=e.normal.y*this.min.y,n+=e.normal.y*this.max.y):(t+=e.normal.y*this.max.y,n+=e.normal.y*this.min.y),e.normal.z>0?(t+=e.normal.z*this.min.z,n+=e.normal.z*this.max.z):(t+=e.normal.z*this.max.z,n+=e.normal.z*this.min.z),t<=-e.constant&&n>=-e.constant}intersectsTriangle(e){if(this.isEmpty())return!1;this.getCenter(ji),Zs.subVectors(this.max,ji),ni.subVectors(e.a,ji),ii.subVectors(e.b,ji),si.subVectors(e.c,ji),Qt.subVectors(ii,ni),en.subVectors(si,ii),Mn.subVectors(ni,si);let t=[0,-Qt.z,Qt.y,0,-en.z,en.y,0,-Mn.z,Mn.y,Qt.z,0,-Qt.x,en.z,0,-en.x,Mn.z,0,-Mn.x,-Qt.y,Qt.x,0,-en.y,en.x,0,-Mn.y,Mn.x,0];return!Wo(t,ni,ii,si,Zs)||(t=[1,0,0,0,1,0,0,0,1],!Wo(t,ni,ii,si,Zs))?!1:($s.crossVectors(Qt,en),t=[$s.x,$s.y,$s.z],Wo(t,ni,ii,si,Zs))}clampPoint(e,t){return t.copy(e).clamp(this.min,this.max)}distanceToPoint(e){return this.clampPoint(e,mt).distanceTo(e)}getBoundingSphere(e){return this.isEmpty()?e.makeEmpty():(this.getCenter(e.center),e.radius=this.getSize(mt).length()*.5),e}intersect(e){return this.min.max(e.min),this.max.min(e.max),this.isEmpty()&&this.makeEmpty(),this}union(e){return this.min.min(e.min),this.max.max(e.max),this}applyMatrix4(e){return this.isEmpty()?this:(Bt[0].set(this.min.x,this.min.y,this.min.z).applyMatrix4(e),Bt[1].set(this.min.x,this.min.y,this.max.z).applyMatrix4(e),Bt[2].set(this.min.x,this.max.y,this.min.z).applyMatrix4(e),Bt[3].set(this.min.x,this.max.y,this.max.z).applyMatrix4(e),Bt[4].set(this.max.x,this.min.y,this.min.z).applyMatrix4(e),Bt[5].set(this.max.x,this.min.y,this.max.z).applyMatrix4(e),Bt[6].set(this.max.x,this.max.y,this.min.z).applyMatrix4(e),Bt[7].set(this.max.x,this.max.y,this.max.z).applyMatrix4(e),this.setFromPoints(Bt),this)}translate(e){return this.min.add(e),this.max.add(e),this}equals(e){return e.min.equals(this.min)&&e.max.equals(this.max)}toJSON(){return{min:this.min.toArray(),max:this.max.toArray()}}fromJSON(e){return this.min.fromArray(e.min),this.max.fromArray(e.max),this}},Bt=[new b,new b,new b,new b,new b,new b,new b,new b],mt=new b,Ys=new K,ni=new b,ii=new b,si=new b,Qt=new b,en=new b,Mn=new b,ji=new b,Zs=new b,$s=new b,bn=new b;function Wo(i,e,t,n,s){for(let r=0,o=i.length-3;r<=o;r+=3){bn.fromArray(i,r);let a=s.x*Math.abs(bn.x)+s.y*Math.abs(bn.y)+s.z*Math.abs(bn.z),l=e.dot(bn),c=t.dot(bn),u=n.dot(bn);if(Math.max(-Math.max(l,c,u),Math.min(l,c,u))>a)return!1}return!0}var be=new b,Js=new oe,bp=0,Pe=class extends Tn{constructor(e,t,n=!1){if(super(),Array.isArray(e))throw new TypeError("THREE.BufferAttribute: array should be a Typed Array.");this.isBufferAttribute=!0,Object.defineProperty(this,"id",{value:bp++}),this.name="",this.array=e,this.itemSize=t,this.count=e!==void 0?e.length/t:0,this.normalized=n,this.usage=fu,this.updateRanges=[],this.gpuType=uu,this.version=0,this._normalizationScale=e!==void 0?Ra(e):void 0}onUploadCallback(){}set needsUpdate(e){e===!0&&this.version++}setUsage(e){return this.usage=e,this}addUpdateRange(e,t){this.updateRanges.push({start:e,count:t})}clearUpdateRanges(){this.updateRanges.length=0}copy(e){return this.name=e.name,this.array=new e.array.constructor(e.array),this.itemSize=e.itemSize,this.count=e.count,this.normalized=e.normalized,this.usage=e.usage,this.gpuType=e.gpuType,this._normalizationScale=e._normalizationScale,this}copyAt(e,t,n){e*=this.itemSize,n*=t.itemSize;for(let s=0,r=this.itemSize;s<r;s++)this.array[e+s]=t.array[n+s];return this}copyArray(e){return this.array.set(e),this}applyMatrix3(e){if(this.itemSize===2)for(let t=0,n=this.count;t<n;t++)Js.fromBufferAttribute(this,t),Js.applyMatrix3(e),this.setXY(t,Js.x,Js.y);else if(this.itemSize===3)for(let t=0,n=this.count;t<n;t++)be.fromBufferAttribute(this,t),be.applyMatrix3(e),this.setXYZ(t,be.x,be.y,be.z);return this}applyMatrix4(e){for(let t=0,n=this.count;t<n;t++)be.fromBufferAttribute(this,t),be.applyMatrix4(e),this.setXYZ(t,be.x,be.y,be.z);return this}applyNormalMatrix(e){for(let t=0,n=this.count;t<n;t++)be.fromBufferAttribute(this,t),be.applyNormalMatrix(e),this.setXYZ(t,be.x,be.y,be.z);return this}transformDirection(e){for(let t=0,n=this.count;t<n;t++)be.fromBufferAttribute(this,t),be.transformDirection(e),this.setXYZ(t,be.x,be.y,be.z);return this}set(e,t=0){return this.array.set(e,t),this}getComponent(e,t){let n=this.array[e*this.itemSize+t];return this.normalized&&(n=this._denormalize(n)),n}setComponent(e,t,n){return this.normalized&&(n=this._normalize(n)),this.array[e*this.itemSize+t]=n,this}getX(e){let t=this.array[e*this.itemSize];return this.normalized&&(t=this._denormalize(t)),t}setX(e,t){return this.normalized&&(t=this._normalize(t)),this.array[e*this.itemSize]=t,this}getY(e){let t=this.array[e*this.itemSize+1];return this.normalized&&(t=this._denormalize(t)),t}setY(e,t){return this.normalized&&(t=this._normalize(t)),this.array[e*this.itemSize+1]=t,this}getZ(e){let t=this.array[e*this.itemSize+2];return this.normalized&&(t=this._denormalize(t)),t}setZ(e,t){return this.normalized&&(t=this._normalize(t)),this.array[e*this.itemSize+2]=t,this}getW(e){let t=this.array[e*this.itemSize+3];return this.normalized&&(t=this._denormalize(t)),t}setW(e,t){return this.normalized&&(t=this._normalize(t)),this.array[e*this.itemSize+3]=t,this}setXY(e,t,n){return e*=this.itemSize,this.normalized&&(t=this._normalize(t),n=this._normalize(n)),this.array[e+0]=t,this.array[e+1]=n,this}setXYZ(e,t,n,s){return e*=this.itemSize,this.normalized&&(t=this._normalize(t),n=this._normalize(n),s=this._normalize(s)),this.array[e+0]=t,this.array[e+1]=n,this.array[e+2]=s,this}setXYZW(e,t,n,s,r){return e*=this.itemSize,this.normalized&&(t=this._normalize(t),n=this._normalize(n),s=this._normalize(s),r=this._normalize(r)),this.array[e+0]=t,this.array[e+1]=n,this.array[e+2]=s,this.array[e+3]=r,this}onUpload(e){return this.onUploadCallback=e,this}clone(){return new this.constructor(this.array,this.itemSize).copy(this)}toJSON(){let e={itemSize:this.itemSize,type:this.array.constructor.name,array:Array.from(this.array),normalized:this.normalized};return e.name=this.name,e.usage=this.usage,e.gpuType=this.gpuType,e}dispose(){this.dispatchEvent({type:"dispose"})}_denormalize(e){let t=this._normalizationScale;return t!==void 0?Math.max(e/t,-1):gu(e,this.array)}_normalize(e){let t=this._normalizationScale;return t!==void 0?Math.round(e*t):_u(e,this.array)}};var cr=class extends Pe{constructor(e,t,n){super(new Uint16Array(e),t,n)}};var ur=class extends Pe{constructor(e,t,n){super(new Uint32Array(e),t,n)}};var tn=class extends Pe{constructor(e,t,n){super(new Float32Array(e),t,n)}},Tp=new K,Qi=new b,Xo=new b,hr=class{constructor(e=new b,t=-1){this.isSphere=!0,this.center=e,this.radius=t}set(e,t){return this.center.copy(e),this.radius=t,this}setFromPoints(e,t){let n=this.center;t!==void 0?n.copy(t):Tp.setFromPoints(e).getCenter(n);let s=0;for(let r=0,o=e.length;r<o;r++)s=Math.max(s,n.distanceToSquared(e[r]));return this.radius=Math.sqrt(s),this}copy(e){return this.center.copy(e.center),this.radius=e.radius,this}isEmpty(){return this.radius<0}makeEmpty(){return this.center.set(0,0,0),this.radius=-1,this}containsPoint(e){return e.distanceToSquared(this.center)<=this.radius*this.radius}distanceToPoint(e){return e.distanceTo(this.center)-this.radius}intersectsSphere(e){let t=this.radius+e.radius;return e.center.distanceToSquared(this.center)<=t*t}intersectsBox(e){return e.intersectsSphere(this)}intersectsPlane(e){return Math.abs(e.distanceToPoint(this.center))<=this.radius}clampPoint(e,t){let n=this.center.distanceToSquared(e);return t.copy(e),n>this.radius*this.radius&&(t.sub(this.center).normalize(),t.multiplyScalar(this.radius).add(this.center)),t}getBoundingBox(e){return this.isEmpty()?(e.makeEmpty(),e):(e.set(this.center,this.center),e.expandByScalar(this.radius),e)}applyMatrix4(e){return this.center.applyMatrix4(e),this.radius=this.radius*e.getMaxScaleOnAxis(),this}translate(e){return this.center.add(e),this}expandByPoint(e){if(this.isEmpty())return this.center.copy(e),this.radius=0,this;Qi.subVectors(e,this.center);let t=Qi.lengthSq();if(t>this.radius*this.radius){let n=Math.sqrt(t),s=(n-this.radius)*.5;this.center.addScaledVector(Qi,s/n),this.radius+=s}return this}union(e){return e.isEmpty()?this:this.isEmpty()?(this.copy(e),this):(this.center.equals(e.center)===!0?this.radius=Math.max(this.radius,e.radius):(Xo.subVectors(e.center,this.center).setLength(e.radius),this.expandByPoint(Qi.copy(e.center).add(Xo)),this.expandByPoint(Qi.copy(e.center).sub(Xo))),this)}equals(e){return e.center.equals(this.center)&&e.radius===this.radius}clone(){return new this.constructor().copy(this)}toJSON(){return{radius:this.radius,center:this.center.toArray()}}fromJSON(e){return this.radius=e.radius,this.center.fromArray(e.center),this}},Ep=0,it=new he,qo=new En,ri=new b,$e=new K,es=new K,we=new b,_t=class i extends Tn{constructor(){super(),this.isBufferGeometry=!0,Object.defineProperty(this,"id",{value:Ep++}),this.uuid=as(),this.name="",this.type="BufferGeometry",this.index=null,this.indirect=null,this.indirectOffset=0,this.attributes={},this.morphAttributes={},this.morphTargetsRelative=!1,this.groups=[],this.boundingBox=null,this.boundingSphere=null,this.drawRange={start:0,count:1/0},this.userData={},this._transformed=!1}getIndex(){return this.index}setIndex(e){return Array.isArray(e)?this.index=new(Jd(e)?ur:cr)(e,1):this.index=e,this}setIndirect(e,t=0){return this.indirect=e,this.indirectOffset=t,this}getIndirect(){return this.indirect}getAttribute(e){return this.attributes[e]}setAttribute(e,t){return this.attributes[e]=t,this}deleteAttribute(e){return delete this.attributes[e],this}hasAttribute(e){return this.attributes[e]!==void 0}addGroup(e,t,n=0){this.groups.push({start:e,count:t,materialIndex:n})}clearGroups(){this.groups=[]}setDrawRange(e,t){this.drawRange.start=e,this.drawRange.count=t}applyMatrix4(e){let t=this.attributes.position;t!==void 0&&(t.applyMatrix4(e),t.needsUpdate=!0);let n=this.attributes.normal;if(n!==void 0){let r=new q().getNormalMatrix(e);n.applyNormalMatrix(r),n.needsUpdate=!0}let s=this.attributes.tangent;return s!==void 0&&(s.transformDirection(e),s.needsUpdate=!0),this.boundingBox!==null&&this.computeBoundingBox(),this.boundingSphere!==null&&this.computeBoundingSphere(),this._transformed=!0,this}applyQuaternion(e){return it.makeRotationFromQuaternion(e),this.applyMatrix4(it),this}rotateX(e){return it.makeRotationX(e),this.applyMatrix4(it),this}rotateY(e){return it.makeRotationY(e),this.applyMatrix4(it),this}rotateZ(e){return it.makeRotationZ(e),this.applyMatrix4(it),this}translate(e,t,n){return it.makeTranslation(e,t,n),this.applyMatrix4(it),this}scale(e,t,n){return it.makeScale(e,t,n),this.applyMatrix4(it),this}lookAt(e){return qo.lookAt(e),qo.updateMatrix(),this.applyMatrix4(qo.matrix),this}center(){return this.computeBoundingBox(),this.boundingBox.getCenter(ri).negate(),this.translate(ri.x,ri.y,ri.z),this}setFromPoints(e){let t=this.getAttribute("position");if(t===void 0){let n=[];for(let s=0,r=e.length;s<r;s++){let o=e[s];n.push(o.x,o.y,o.z||0)}this.setAttribute("position",new tn(n,3))}else{let n=Math.min(e.length,t.count);for(let s=0;s<n;s++){let r=e[s];t.setXYZ(s,r.x,r.y,r.z||0)}e.length>t.count&&Te("BufferGeometry: Buffer size too small for points data. Use .dispose() and create a new geometry."),t.needsUpdate=!0}return this}computeBoundingBox(){this.boundingBox===null&&(this.boundingBox=new K);let e=this.attributes.position,t=this.morphAttributes.position;if(e&&e.isGLBufferAttribute){pe("BufferGeometry.computeBoundingBox(): GLBufferAttribute requires a manual bounding box.",this),this.boundingBox.set(new b(-1/0,-1/0,-1/0),new b(1/0,1/0,1/0));return}if(e!==void 0){if(this.boundingBox.setFromBufferAttribute(e),t)for(let n=0,s=t.length;n<s;n++){let r=t[n];$e.setFromBufferAttribute(r),this.morphTargetsRelative?(we.addVectors(this.boundingBox.min,$e.min),this.boundingBox.expandByPoint(we),we.addVectors(this.boundingBox.max,$e.max),this.boundingBox.expandByPoint(we)):(this.boundingBox.expandByPoint($e.min),this.boundingBox.expandByPoint($e.max))}}else this.boundingBox.makeEmpty();(isNaN(this.boundingBox.min.x)||isNaN(this.boundingBox.min.y)||isNaN(this.boundingBox.min.z))&&pe('BufferGeometry.computeBoundingBox(): Computed min/max have NaN values. The "position" attribute is likely to have NaN values.',this)}computeBoundingSphere(){this.boundingSphere===null&&(this.boundingSphere=new hr);let e=this.attributes.position,t=this.morphAttributes.position;if(e&&e.isGLBufferAttribute){pe("BufferGeometry.computeBoundingSphere(): GLBufferAttribute requires a manual bounding sphere.",this),this.boundingSphere.set(new b,1/0);return}if(e){let n=this.boundingSphere.center;if($e.setFromBufferAttribute(e),t)for(let r=0,o=t.length;r<o;r++){let a=t[r];es.setFromBufferAttribute(a),this.morphTargetsRelative?(we.addVectors($e.min,es.min),$e.expandByPoint(we),we.addVectors($e.max,es.max),$e.expandByPoint(we)):($e.expandByPoint(es.min),$e.expandByPoint(es.max))}$e.getCenter(n);let s=0;for(let r=0,o=e.count;r<o;r++)we.fromBufferAttribute(e,r),s=Math.max(s,n.distanceToSquared(we));if(t)for(let r=0,o=t.length;r<o;r++){let a=t[r],l=this.morphTargetsRelative;for(let c=0,u=a.count;c<u;c++)we.fromBufferAttribute(a,c),l&&(ri.fromBufferAttribute(e,c),we.add(ri)),s=Math.max(s,n.distanceToSquared(we))}this.boundingSphere.radius=Math.sqrt(s),isNaN(this.boundingSphere.radius)&&pe('BufferGeometry.computeBoundingSphere(): Computed radius is NaN. The "position" attribute is likely to have NaN values.',this)}}computeTangents(){let e=this.index,t=this.attributes;if(e===null||t.position===void 0||t.normal===void 0||t.uv===void 0){pe("BufferGeometry: .computeTangents() failed. Missing required attributes (index, position, normal or uv)");return}let n=t.position,s=t.normal,r=t.uv,o=this.getAttribute("tangent");(o===void 0||o.count!==n.count)&&(o=new Pe(new Float32Array(4*n.count),4),this.setAttribute("tangent",o));let a=[],l=[],c=new Uint8Array(n.count);for(let E=0;E<n.count;E++)a[E]=new b,l[E]=new b;let u=new b,f=new b,h=new b,d=new oe,p=new oe,m=new oe,g=new b,_=new b;function x(E,w,P){c[E]=c[w]=c[P]=1,u.fromBufferAttribute(n,E),f.fromBufferAttribute(n,w),h.fromBufferAttribute(n,P),d.fromBufferAttribute(r,E),p.fromBufferAttribute(r,w),m.fromBufferAttribute(r,P),f.sub(u),h.sub(u),p.sub(d),m.sub(d);let R=1/(p.x*m.y-m.x*p.y);isFinite(R)&&(g.copy(f).multiplyScalar(m.y).addScaledVector(h,-p.y).multiplyScalar(R),_.copy(h).multiplyScalar(p.x).addScaledVector(f,-m.x).multiplyScalar(R),a[E].add(g),a[w].add(g),a[P].add(g),l[E].add(_),l[w].add(_),l[P].add(_))}let v=this.groups;v.length===0&&(v=[{start:0,count:e.count}]);for(let E=0,w=v.length;E<w;++E){let P=v[E],R=P.start,C=P.count;for(let N=R,I=R+C;N<I;N+=3)x(e.getX(N+0),e.getX(N+1),e.getX(N+2))}let y=new b,S=new b,A=new b,T=new b;function M(E){A.fromBufferAttribute(s,E),T.copy(A);let w=a[E];y.copy(w),y.sub(A.multiplyScalar(A.dot(w))).normalize(),S.crossVectors(T,w);let R=S.dot(l[E])<0?-1:1;o.setXYZW(E,y.x,y.y,y.z,R)}for(let E=0,w=n.count;E<w;++E)c[E]&&M(E);this._transformed=!0}computeVertexNormals(){let e=this.index,t=this.getAttribute("position");if(t!==void 0){let n=this.getAttribute("normal");if(n===void 0||n.count!==t.count)n=new Pe(new Float32Array(t.count*3),3),this.setAttribute("normal",n);else for(let h=0,d=n.count;h<d;h++)n.setXYZ(h,0,0,0);let s=new b,r=new b,o=new b,a=new b,l=new b,c=new b,u=new b,f=new b;if(e)for(let h=0,d=e.count;h<d;h+=3){let p=e.getX(h+0),m=e.getX(h+1),g=e.getX(h+2);s.fromBufferAttribute(t,p),r.fromBufferAttribute(t,m),o.fromBufferAttribute(t,g),u.subVectors(o,r),f.subVectors(s,r),u.cross(f),a.fromBufferAttribute(n,p),l.fromBufferAttribute(n,m),c.fromBufferAttribute(n,g),a.add(u),l.add(u),c.add(u),n.setXYZ(p,a.x,a.y,a.z),n.setXYZ(m,l.x,l.y,l.z),n.setXYZ(g,c.x,c.y,c.z)}else for(let h=0,d=t.count;h<d;h+=3)s.fromBufferAttribute(t,h+0),r.fromBufferAttribute(t,h+1),o.fromBufferAttribute(t,h+2),u.subVectors(o,r),f.subVectors(s,r),u.cross(f),n.setXYZ(h+0,u.x,u.y,u.z),n.setXYZ(h+1,u.x,u.y,u.z),n.setXYZ(h+2,u.x,u.y,u.z);this.normalizeNormals(),n.needsUpdate=!0}}normalizeNormals(){let e=this.attributes.normal;for(let t=0,n=e.count;t<n;t++)we.fromBufferAttribute(e,t),we.normalize(),e.setXYZ(t,we.x,we.y,we.z)}toNonIndexed(){function e(a,l){let c=a.array,u=a.itemSize,f=a.normalized,h=new c.constructor(l.length*u),d=0,p=0;for(let m=0,g=l.length;m<g;m++){a.isInterleavedBufferAttribute?d=l[m]*a.data.stride+a.offset:d=l[m]*u;for(let _=0;_<u;_++)h[p++]=c[d++]}return new Pe(h,u,f)}if(this.index===null)return Te("BufferGeometry.toNonIndexed(): BufferGeometry is already non-indexed."),this;let t=new i,n=this.index.array,s=this.attributes;for(let a in s){let l=s[a],c=e(l,n);t.setAttribute(a,c)}let r=this.morphAttributes;for(let a in r){let l=[],c=r[a];for(let u=0,f=c.length;u<f;u++){let h=c[u],d=e(h,n);l.push(d)}t.morphAttributes[a]=l}t.morphTargetsRelative=this.morphTargetsRelative;let o=this.groups;for(let a=0,l=o.length;a<l;a++){let c=o[a];t.addGroup(c.start,c.count,c.materialIndex)}return t}toJSON(){let e={metadata:{version:4.7,type:"BufferGeometry",generator:"BufferGeometry.toJSON"}};if(e.uuid=this.uuid,e.type=this.parameters!==void 0&&this._transformed===!0?"BufferGeometry":this.type,e.name=this.name,Object.keys(this.userData).length>0&&(e.userData=this.userData),this.parameters!==void 0&&this._transformed!==!0){let l=this.parameters;for(let c in l)l[c]!==void 0&&(e[c]=l[c]);return e}e.data={attributes:{}};let t=this.index;t!==null&&(e.data.index={type:t.array.constructor.name,array:Array.prototype.slice.call(t.array)});let n=this.attributes;for(let l in n){let c=n[l];e.data.attributes[l]=c.toJSON(e.data)}let s={},r=!1;for(let l in this.morphAttributes){let c=this.morphAttributes[l],u=[];for(let f=0,h=c.length;f<h;f++){let d=c[f];u.push(d.toJSON(e.data))}u.length>0&&(s[l]=u,r=!0)}r&&(e.data.morphAttributes=s,e.data.morphTargetsRelative=this.morphTargetsRelative);let o=this.groups;o.length>0&&(e.data.groups=JSON.parse(JSON.stringify(o)));let a=this.boundingSphere;return a!==null&&(e.data.boundingSphere=a.toJSON()),e}clone(){return new this.constructor().copy(this)}copy(e){this.index=null,this.attributes={},this.morphAttributes={},this.groups=[],this.boundingBox=null,this.boundingSphere=null;let t={};this.name=e.name;let n=e.index;n!==null&&this.setIndex(n.clone());let s=e.attributes;for(let c in s){let u=s[c];this.setAttribute(c,u.clone(t))}let r=e.morphAttributes;for(let c in r){let u=[],f=r[c];for(let h=0,d=f.length;h<d;h++)u.push(f[h].clone(t));this.morphAttributes[c]=u}this.morphTargetsRelative=e.morphTargetsRelative;let o=e.groups;for(let c=0,u=o.length;c<u;c++){let f=o[c];this.addGroup(f.start,f.count,f.materialIndex)}let a=e.boundingBox;a!==null&&(this.boundingBox=a.clone());let l=e.boundingSphere;return l!==null&&(this.boundingSphere=l.clone()),this.drawRange.start=e.drawRange.start,this.drawRange.count=e.drawRange.count,this.userData=e.userData,this._transformed=e._transformed,this}dispose(){this.dispatchEvent({type:"dispose"})}};var Yo=new b,wp=new b,Ap=new q,wn=class{constructor(e=new b(1,0,0),t=0){this.isPlane=!0,this.normal=e,this.constant=t}set(e,t){return this.normal.copy(e),this.constant=t,this}setComponents(e,t,n,s){return this.normal.set(e,t,n),this.constant=s,this}setFromNormalAndCoplanarPoint(e,t){return this.normal.copy(e),this.constant=-t.dot(this.normal),this}setFromCoplanarPoints(e,t,n){let s=Yo.subVectors(n,t).cross(wp.subVectors(e,t)).normalize();return this.setFromNormalAndCoplanarPoint(s,e),this}copy(e){return this.normal.copy(e.normal),this.constant=e.constant,this}normalize(){let e=1/this.normal.length();return this.normal.multiplyScalar(e),this.constant*=e,this}negate(){return this.constant*=-1,this.normal.negate(),this}distanceToPoint(e){return this.normal.dot(e)+this.constant}distanceToSphere(e){return this.distanceToPoint(e.center)-e.radius}projectPoint(e,t){return t.copy(e).addScaledVector(this.normal,-this.distanceToPoint(e))}intersectLine(e,t,n=!0){let s=e.delta(Yo),r=this.normal.dot(s);if(r===0)return this.distanceToPoint(e.start)===0?t.copy(e.start):null;let o=-(e.start.dot(this.normal)+this.constant)/r;return n===!0&&(o<0||o>1)?null:t.copy(e.start).addScaledVector(s,o)}intersectsLine(e){let t=this.distanceToPoint(e.start),n=this.distanceToPoint(e.end);return t<0&&n>0||n<0&&t>0}intersectsBox(e){return e.intersectsPlane(this)}intersectsSphere(e){return e.intersectsPlane(this)}coplanarPoint(e){return e.copy(this.normal).multiplyScalar(-this.constant)}applyMatrix4(e,t){let n=t||Ap.getNormalMatrix(e),s=this.coplanarPoint(Yo).applyMatrix4(e),r=this.normal.applyMatrix3(n).normalize();return this.constant=-s.dot(r),this}translate(e){return this.constant-=e.dot(this.normal),this}equals(e){return e.normal.equals(this.normal)&&e.constant===this.constant}clone(){return new this.constructor().copy(this)}toJSON(){return{normal:this.normal.toArray(),constant:this.constant}}fromJSON(e){return this.normal.fromArray(e.normal),this.constant=e.constant,this}};var kt=new b,Zo=new b,Ks=new b,js=new b,ot=class{constructor(e=new b,t=new b(0,0,-1)){this.origin=e,this.direction=t}set(e,t){return this.origin.copy(e),this.direction.copy(t),this}copy(e){return this.origin.copy(e.origin),this.direction.copy(e.direction),this}at(e,t){return t.copy(this.origin).addScaledVector(this.direction,e)}lookAt(e){return this.direction.copy(e).sub(this.origin).normalize(),this}recast(e){return this.origin.copy(this.at(e,kt)),this}closestPointToPoint(e,t){t.subVectors(e,this.origin);let n=t.dot(this.direction);return n<0?t.copy(this.origin):t.copy(this.origin).addScaledVector(this.direction,n)}distanceToPoint(e){return Math.sqrt(this.distanceSqToPoint(e))}distanceSqToPoint(e){let t=kt.subVectors(e,this.origin).dot(this.direction);return t<0?this.origin.distanceToSquared(e):(kt.copy(this.origin).addScaledVector(this.direction,t),kt.distanceToSquared(e))}distanceSqToSegment(e,t,n,s){Zo.copy(e).add(t).multiplyScalar(.5),Ks.copy(t).sub(e).normalize(),js.copy(this.origin).sub(Zo);let r=e.distanceTo(t)*.5,o=-this.direction.dot(Ks),a=js.dot(this.direction),l=-js.dot(Ks),c=js.lengthSq(),u=Math.abs(1-o*o),f,h,d,p;if(u>0)if(f=o*l-a,h=o*a-l,p=r*u,f>=0)if(h>=-p)if(h<=p){let m=1/u;f*=m,h*=m,d=f*(f+o*h+2*a)+h*(o*f+h+2*l)+c}else h=r,f=Math.max(0,-(o*h+a)),d=-f*f+h*(h+2*l)+c;else h=-r,f=Math.max(0,-(o*h+a)),d=-f*f+h*(h+2*l)+c;else h<=-p?(f=Math.max(0,-(-o*r+a)),h=f>0?-r:Math.min(Math.max(-r,-l),r),d=-f*f+h*(h+2*l)+c):h<=p?(f=0,h=Math.min(Math.max(-r,-l),r),d=h*(h+2*l)+c):(f=Math.max(0,-(o*r+a)),h=f>0?r:Math.min(Math.max(-r,-l),r),d=-f*f+h*(h+2*l)+c);else h=o>0?-r:r,f=Math.max(0,-(o*h+a)),d=-f*f+h*(h+2*l)+c;return n&&n.copy(this.origin).addScaledVector(this.direction,f),s&&s.copy(Zo).addScaledVector(Ks,h),d}intersectSphere(e,t){if(e.radius<0)return null;kt.subVectors(e.center,this.origin);let n=kt.dot(this.direction),s=kt.dot(kt)-n*n,r=e.radius*e.radius;if(s>r)return null;let o=Math.sqrt(r-s),a=n-o,l=n+o;return l<0?null:a<0?this.at(l,t):this.at(a,t)}intersectsSphere(e){return e.radius<0?!1:this.distanceSqToPoint(e.center)<=e.radius*e.radius}distanceToPlane(e){let t=e.normal.dot(this.direction);if(t===0)return e.distanceToPoint(this.origin)===0?0:null;let n=-(this.origin.dot(e.normal)+e.constant)/t;return n>=0?n:null}intersectPlane(e,t){let n=this.distanceToPlane(e);return n===null?null:this.at(n,t)}intersectsPlane(e){let t=e.distanceToPoint(this.origin);return t===0||e.normal.dot(this.direction)*t<0}intersectBox(e,t){let n,s,r,o,a,l,c=1/this.direction.x,u=1/this.direction.y,f=1/this.direction.z,h=this.origin;return c>=0?(n=(e.min.x-h.x)*c,s=(e.max.x-h.x)*c):(n=(e.max.x-h.x)*c,s=(e.min.x-h.x)*c),u>=0?(r=(e.min.y-h.y)*u,o=(e.max.y-h.y)*u):(r=(e.max.y-h.y)*u,o=(e.min.y-h.y)*u),n>o||r>s||((r>n||isNaN(n))&&(n=r),(o<s||isNaN(s))&&(s=o),f>=0?(a=(e.min.z-h.z)*f,l=(e.max.z-h.z)*f):(a=(e.max.z-h.z)*f,l=(e.min.z-h.z)*f),n>l||a>s)||((a>n||n!==n)&&(n=a),(l<s||s!==s)&&(s=l),s<0)?null:this.at(n>=0?n:s,t)}intersectsBox(e){return this.intersectBox(e,kt)!==null}intersectTriangle(e,t,n,s,r){let o=this.origin,a=this.direction,l=a.x,c=a.y,u=a.z,f=e.x-o.x,h=e.y-o.y,d=e.z-o.z,p=t.x-o.x,m=t.y-o.y,g=t.z-o.z,_=n.x-o.x,x=n.y-o.y,v=n.z-o.z,y=Math.abs(l),S=Math.abs(c),A=Math.abs(u),T,M,E,w,P,R,C,N,I,L,U,F;if(y>=S&&y>=A?(E=l,R=f,I=p,F=_,l>=0?(T=c,M=u,w=h,P=d,C=m,N=g,L=x,U=v):(T=u,M=c,w=d,P=h,C=g,N=m,L=v,U=x)):S>=A?(E=c,R=h,I=m,F=x,c>=0?(T=u,M=l,w=d,P=f,C=g,N=p,L=v,U=_):(T=l,M=u,w=f,P=d,C=p,N=g,L=_,U=v)):(E=u,R=d,I=g,F=v,u>=0?(T=l,M=c,w=f,P=h,C=p,N=m,L=_,U=x):(T=c,M=l,w=h,P=f,C=m,N=p,L=x,U=_)),E===0)return null;let D=T/E,O=M/E,B=1/E,z=w-D*R,W=P-O*R,le=C-D*I,te=N-O*I,Be=L-D*F,ht=U-O*F,Ce=Be*te-ht*le,bt=z*ht-W*Be,Tt=le*W-te*z;if(s){if(Ce<0||bt<0||Tt<0)return null}else if((Ce<0||bt<0||Tt<0)&&(Ce>0||bt>0||Tt>0))return null;let Fi=Ce+bt+Tt;if(Fi===0)return null;let gn=B*(Ce*R+bt*I+Tt*F);return(Fi>0?gn<0:gn>0)?null:this.at(gn/Fi,r)}applyMatrix4(e){return this.origin.applyMatrix4(e),this.direction.transformDirection(e),this}equals(e){return e.origin.equals(this.origin)&&e.direction.equals(this.direction)}clone(){return new this.constructor().copy(this)}};var nn=class i extends _t{constructor(e=1,t=1,n=1,s=1,r=1,o=1){super(),this.type="BoxGeometry",this.parameters={width:e,height:t,depth:n,widthSegments:s,heightSegments:r,depthSegments:o};let a=this;s=Math.floor(s),r=Math.floor(r),o=Math.floor(o);let l=[],c=[],u=[],f=[],h=0,d=0;p("z","y","x",-1,-1,n,t,e,o,r,0),p("z","y","x",1,-1,n,t,-e,o,r,1),p("x","z","y",1,1,e,n,t,s,o,2),p("x","z","y",1,-1,e,n,-t,s,o,3),p("x","y","z",1,-1,e,t,n,s,r,4),p("x","y","z",-1,-1,e,t,-n,s,r,5),this.setIndex(l),this.setAttribute("position",new tn(c,3)),this.setAttribute("normal",new tn(u,3)),this.setAttribute("uv",new tn(f,2));function p(m,g,_,x,v,y,S,A,T,M,E){let w=y/T,P=S/M,R=y/2,C=S/2,N=A/2,I=T+1,L=M+1,U=0,F=0,D=new b;for(let O=0;O<L;O++){let B=O*P-C;for(let z=0;z<I;z++){let W=z*w-R;D[m]=W*x,D[g]=B*v,D[_]=N,c.push(D.x,D.y,D.z),D[m]=0,D[g]=0,D[_]=A>0?1:-1,u.push(D.x,D.y,D.z),f.push(z/T),f.push(1-O/M),U+=1}}for(let O=0;O<M;O++)for(let B=0;B<T;B++){let z=h+B+I*O,W=h+B+I*(O+1),le=h+(B+1)+I*(O+1),te=h+(B+1)+I*O;l.push(z,W,te),l.push(W,le,te),F+=6}a.addGroup(d,F,E),d+=F,h+=U}}copy(e){return super.copy(e),this.parameters=Object.assign({},e.parameters),this}static fromJSON(e){return new i(e.width,e.height,e.depth,e.widthSegments,e.heightSegments,e.depthSegments)}};function yu(i){let e={};for(let t in i){e[t]={};for(let n in i[t]){let s=i[t][n];if(Kc(s))s.isRenderTargetTexture?(Te("UniformsUtils: Textures of render targets cannot be cloned via cloneUniforms() or mergeUniforms()."),e[t][n]=null):e[t][n]=s.clone();else if(Array.isArray(s))if(Kc(s[0])){let r=[];for(let o=0,a=s.length;o<a;o++)r[o]=s[o].clone();e[t][n]=r}else e[t][n]=s.slice();else e[t][n]=s}}return e}function ze(i){let e={};for(let t=0;t<i.length;t++){let n=yu(i[t]);for(let s in n)e[s]=n[s]}return e}function Kc(i){return i&&(i.isColor||i.isMatrix3||i.isMatrix4||i.isVector2||i.isVector3||i.isVector4||i.isTexture||i.isQuaternion)}function oi(i,e){return!i||i.constructor===e?i:typeof e.BYTES_PER_ELEMENT=="number"?new e(i):Array.prototype.slice.call(i)}function Qs(i){return i!==void 0&&i.inTangents!==void 0&&i.outTangents!==void 0}var sn=class{constructor(e,t,n,s){this.parameterPositions=e,this._cachedIndex=0,this.resultBuffer=s!==void 0?s:new t.constructor(n),this.sampleValues=t,this.valueSize=n,this.settings=null,this.DefaultSettings_={}}evaluate(e){let t=this.parameterPositions,n=this._cachedIndex,s=t[n],r=t[n-1];n:{e:{let o;t:{i:if(!(e<s)){for(let a=n+2;;){if(s===void 0){if(e<r)break i;return n=t.length,this._cachedIndex=n,this.copySampleValue_(n-1)}if(n===a)break;if(r=s,s=t[++n],e<s)break e}o=t.length;break t}if(!(e>=r)){let a=t[1];e<a&&(n=2,r=a);for(let l=n-2;;){if(r===void 0)return this._cachedIndex=0,this.copySampleValue_(0);if(n===l)break;if(s=r,r=t[--n-1],e>=r)break e}o=n,n=0;break t}break n}for(;n<o;){let a=n+o>>>1;e<t[a]?o=a:n=a+1}if(s=t[n],r=t[n-1],r===void 0)return this._cachedIndex=0,this.copySampleValue_(0);if(s===void 0)return n=t.length,this._cachedIndex=n,this.copySampleValue_(n-1)}this._cachedIndex=n,this.intervalChanged_(n,r,s)}return this.interpolate_(n,r,e,s)}getSettings_(){return this.settings||this.DefaultSettings_}copySampleValue_(e){let t=this.resultBuffer,n=this.sampleValues,s=this.valueSize,r=e*s;for(let o=0;o!==s;++o)t[o]=n[r+o];return t}interpolate_(){throw new Error("THREE.Interpolant: Call to abstract method.")}intervalChanged_(){}},fr=class extends sn{constructor(e,t,n,s){super(e,t,n,s),this._weightPrev=-0,this._offsetPrev=-0,this._weightNext=-0,this._offsetNext=-0,this.DefaultSettings_={endingStart:aa,endingEnd:aa}}intervalChanged_(e,t,n){let s=this.parameterPositions,r=e-2,o=e+1,a=s[r],l=s[o];if(a===void 0)switch(this.getSettings_().endingStart){case la:r=e,a=2*t-n;break;case ca:r=s.length-2,a=t+s[r]-s[r+1];break;default:r=e,a=n}if(l===void 0)switch(this.getSettings_().endingEnd){case la:o=e,l=2*n-t;break;case ca:o=1,l=n+s[1]-s[0];break;default:o=e-1,l=t}let c=(n-t)*.5,u=this.valueSize;this._weightPrev=c/(t-a),this._weightNext=c/(l-n),this._offsetPrev=r*u,this._offsetNext=o*u}interpolate_(e,t,n,s){let r=this.resultBuffer,o=this.sampleValues,a=this.valueSize,l=e*a,c=l-a,u=this._offsetPrev,f=this._offsetNext,h=this._weightPrev,d=this._weightNext,p=(n-t)/(s-t),m=p*p,g=m*p,_=-h*g+2*h*m-h*p,x=(1+h)*g+(-1.5-2*h)*m+(-.5+h)*p+1,v=(-1-d)*g+(1.5+d)*m+.5*p,y=d*g-d*m;for(let S=0;S!==a;++S)r[S]=_*o[u+S]+x*o[c+S]+v*o[l+S]+y*o[f+S];return r}},dr=class extends sn{constructor(e,t,n,s){super(e,t,n,s)}interpolate_(e,t,n,s){let r=this.resultBuffer,o=this.sampleValues,a=this.valueSize,l=e*a,c=l-a,u=(n-t)/(s-t),f=1-u;for(let h=0;h!==a;++h)r[h]=o[c+h]*f+o[l+h]*u;return r}},pr=class extends sn{constructor(e,t,n,s){super(e,t,n,s)}interpolate_(e){return this.copySampleValue_(e-1)}},mr=class extends sn{interpolate_(e,t,n,s){let r=this.resultBuffer,o=this.sampleValues,a=this.valueSize,l=e*a,c=l-a,u=this.inTangents,f=this.outTangents;if(!u||!f){let p=(n-t)/(s-t),m=1-p;for(let g=0;g!==a;++g)r[g]=o[c+g]*m+o[l+g]*p;return r}let h=a*2,d=e-1;for(let p=0;p!==a;++p){let m=o[c+p],g=o[l+p],_=d*h+p*2,x=f[_],v=f[_+1],y=e*h+p*2,S=u[y],A=u[y+1],T=Cp(n,t,x,S,s);r[p]=vu(T,m,v,A,g)}return r}};function vu(i,e,t,n,s){let r=1-i;return r*r*r*e+3*r*r*i*t+3*r*i*i*n+i*i*i*s}function Rp(i,e,t,n,s){let r=1-i;return 3*r*r*(t-e)+6*r*i*(n-t)+3*i*i*(s-n)}function Cp(i,e,t,n,s){let r=(i-e)/(s-e);for(let o=0;o<8;o++){let a=vu(r,e,t,n,s)-i;if(Math.abs(a)<1e-10)break;let l=Rp(r,e,t,n,s);if(Math.abs(l)<1e-10)break;r=Math.max(0,Math.min(1,r-a/l))}return r}var Je=class{constructor(e,t,n,s){if(e===void 0)throw new Error("THREE.KeyframeTrack: track name is undefined");if(t===void 0||t.length===0)throw new Error("THREE.KeyframeTrack: no keyframes in track named "+e);this.name=e,this.times=oi(t,this.TimeBufferType),this.values=oi(n,this.ValueBufferType),this.setInterpolation(s||this.DefaultInterpolation)}static toJSON(e){let t=e.constructor,n;if(t.toJSON!==this.toJSON)n=t.toJSON(e);else{n={name:e.name,times:oi(e.times,Array),values:oi(e.values,Array)};let s=e.getInterpolation();s!==e.DefaultInterpolation&&(n.interpolation=s),Qs(e.settings)&&(n.settings={inTangents:oi(e.settings.inTangents,Array),outTangents:oi(e.settings.outTangents,Array)})}return n.type=e.ValueTypeName,n}InterpolantFactoryMethodDiscrete(e){return new pr(this.times,this.values,this.getValueSize(),e)}InterpolantFactoryMethodLinear(e){return new dr(this.times,this.values,this.getValueSize(),e)}InterpolantFactoryMethodSmooth(e){return new fr(this.times,this.values,this.getValueSize(),e)}InterpolantFactoryMethodBezier(e){let t=new mr(this.times,this.values,this.getValueSize(),e);return this.settings&&(t.inTangents=this.settings.inTangents,t.outTangents=this.settings.outTangents),t}setInterpolation(e){let t;switch(e){case ss:t=this.InterpolantFactoryMethodDiscrete;break;case sr:t=this.InterpolantFactoryMethodLinear;break;case tr:t=this.InterpolantFactoryMethodSmooth;break;case oa:t=this.InterpolantFactoryMethodBezier;break}if(t===void 0){let n="unsupported interpolation for "+this.ValueTypeName+" keyframe track named "+this.name;if(this.createInterpolant===void 0)if(e!==this.DefaultInterpolation)this.setInterpolation(this.DefaultInterpolation);else throw new Error(n);return Te("KeyframeTrack:",n),this}return this.createInterpolant=t,this}getInterpolation(){switch(this.createInterpolant){case this.InterpolantFactoryMethodDiscrete:return ss;case this.InterpolantFactoryMethodLinear:return sr;case this.InterpolantFactoryMethodSmooth:return tr;case this.InterpolantFactoryMethodBezier:return oa}}getValueSize(){return this.values.length/this.times.length}shift(e){if(e!==0){let t=this.times;for(let n=0,s=t.length;n!==s;++n)t[n]+=e;Qs(this.settings)&&(jc(this.settings.inTangents,e),jc(this.settings.outTangents,e))}return this}scale(e){if(e!==1){let t=this.times;for(let n=0,s=t.length;n!==s;++n)t[n]*=e;Qs(this.settings)&&(Qc(this.settings.inTangents,e),Qc(this.settings.outTangents,e))}return this}trim(e,t){let n=this.times,s=n.length,r=0,o=s-1;for(;r!==s&&n[r]<e;)++r;for(;o!==-1&&n[o]>t;)--o;if(++o,r!==0||o!==s){r>=o&&(o=Math.max(o,1),r=o-1);let a=this.getValueSize();this.times=n.slice(r,o),this.values=this.values.slice(r*a,o*a)}return this}validate(){let e=!0,t=this.getValueSize();t-Math.floor(t)!==0&&(pe("KeyframeTrack: Invalid value size in track.",this),e=!1);let n=this.times,s=this.values,r=n.length;r===0&&(pe("KeyframeTrack: Track is empty.",this),e=!1);let o=null;for(let a=0;a!==r;a++){let l=n[a];if(typeof l=="number"&&isNaN(l)){pe("KeyframeTrack: Time is not a valid number.",this,a,l),e=!1;break}if(o!==null&&o>l){pe("KeyframeTrack: Out of order keys.",this,a,l,o),e=!1;break}o=l}if(s!==void 0&&Kd(s))for(let a=0,l=s.length;a!==l;++a){let c=s[a];if(isNaN(c)){pe("KeyframeTrack: Value is not a valid number.",this,a,c),e=!1;break}}return e}optimize(){let e=this.times.slice(),t=this.values.slice(),n=this.getValueSize(),s=this.getInterpolation()===tr,r=e.length-1,o=1;for(let a=1;a<r;++a){let l=!1,c=e[a],u=e[a+1];if(c!==u&&(a!==1||c!==e[0]))if(s)l=!0;else{let f=a*n,h=f-n,d=f+n;for(let p=0;p!==n;++p){let m=t[f+p];if(m!==t[h+p]||m!==t[d+p]){l=!0;break}}}if(l){if(a!==o){e[o]=e[a];let f=a*n,h=o*n;for(let d=0;d!==n;++d)t[h+d]=t[f+d]}++o}}if(r>0){e[o]=e[r];for(let a=r*n,l=o*n,c=0;c!==n;++c)t[l+c]=t[a+c];++o}return o!==e.length?(this.times=e.slice(0,o),this.values=t.slice(0,o*n)):(this.times=e,this.values=t),this}clone(){let e=this.times.slice(),t=this.values.slice(),n=this.constructor,s=new n(this.name,e,t);return s.createInterpolant=this.createInterpolant,Qs(this.settings)&&(s.settings={inTangents:this.settings.inTangents.slice(),outTangents:this.settings.outTangents.slice()}),s}};function jc(i,e){for(let t=0,n=i.length;t!==n;t+=2)i[t]+=e}function Qc(i,e){for(let t=0,n=i.length;t!==n;t+=2)i[t]*=e}Je.prototype.ValueTypeName="";Je.prototype.TimeBufferType=Float32Array;Je.prototype.ValueBufferType=Float32Array;Je.prototype.DefaultInterpolation=sr;var rn=class extends Je{constructor(e,t,n){super(e,t,n)}};rn.prototype.ValueTypeName="bool";rn.prototype.ValueBufferType=Array;rn.prototype.DefaultInterpolation=ss;rn.prototype.InterpolantFactoryMethodLinear=void 0;rn.prototype.InterpolantFactoryMethodSmooth=void 0;var gr=class extends Je{constructor(e,t,n,s){super(e,t,n,s)}};gr.prototype.ValueTypeName="color";var _r=class extends Je{constructor(e,t,n,s){super(e,t,n,s)}};_r.prototype.ValueTypeName="number";var xr=class extends sn{constructor(e,t,n,s){super(e,t,n,s)}interpolate_(e,t,n,s){let r=this.resultBuffer,o=this.sampleValues,a=this.valueSize,l=(n-t)/(s-t),c=e*a;for(let u=c+a;c!==u;c+=4)Vt.slerpFlat(r,0,o,c-a,o,c,l);return r}},os=class extends Je{constructor(e,t,n,s){super(e,t,n,s)}InterpolantFactoryMethodLinear(e){return new xr(this.times,this.values,this.getValueSize(),e)}};os.prototype.ValueTypeName="quaternion";os.prototype.InterpolantFactoryMethodSmooth=void 0;var on=class extends Je{constructor(e,t,n){super(e,t,n)}};on.prototype.ValueTypeName="string";on.prototype.ValueBufferType=Array;on.prototype.DefaultInterpolation=ss;on.prototype.InterpolantFactoryMethodLinear=void 0;on.prototype.InterpolantFactoryMethodSmooth=void 0;var yr=class extends Je{constructor(e,t,n,s){super(e,t,n,s)}};yr.prototype.ValueTypeName="vector";var vr=class{constructor(e,t,n){let s=this,r=!1,o=0,a=0,l,c=[];this.onStart=void 0,this.onLoad=e,this.onProgress=t,this.onError=n,this._abortController=null,this.itemStart=function(u){a++,r===!1&&s.onStart!==void 0&&s.onStart(u,o,a),r=!0},this.itemEnd=function(u){o++,s.onProgress!==void 0&&s.onProgress(u,o,a),o===a&&(r=!1,s.onLoad!==void 0&&s.onLoad())},this.itemError=function(u){s.onError!==void 0&&s.onError(u)},this.resolveURL=function(u){return u=u.normalize("NFC"),l?l(u):u},this.setURLModifier=function(u){return l=u,this},this.addHandler=function(u,f){return c.push(u,f),this},this.removeHandler=function(u){let f=c.indexOf(u);return f!==-1&&c.splice(f,2),this},this.getHandler=function(u){for(let f=0,h=c.length;f<h;f+=2){let d=c[f],p=c[f+1];if(d.global&&(d.lastIndex=0),d.test(u))return p}return null},this.abort=function(){return this.abortController.abort(),this._abortController=null,this}}get abortController(){return this._abortController||(this._abortController=new AbortController),this._abortController}},Su=new vr,Sr=class{constructor(e){this.manager=e!==void 0?e:Su,this.crossOrigin="anonymous",this.withCredentials=!1,this.path="",this.resourcePath="",this.requestHeader={},this.priority="auto",this.cache="default",typeof __THREE_DEVTOOLS__<"u"&&__THREE_DEVTOOLS__.dispatchEvent(new CustomEvent("observe",{detail:this}))}load(){}loadAsync(e,t){let n=this;return new Promise(function(s,r){n.load(e,s,t,r)})}parse(){}setCrossOrigin(e){return this.crossOrigin=e,this}setWithCredentials(e){return this.withCredentials=e,this}setPath(e){return this.path=e,this}setResourcePath(e){return this.resourcePath=e,this}setRequestHeader(e){return this.requestHeader=e,this}setPriority(e){return this.priority=e,this}setCache(e){return this.cache=e,this}abort(){return this}};Sr.DEFAULT_MATERIAL_NAME="__DEFAULT";var Ca="\\[\\]\\.:\\/",Pp=new RegExp("["+Ca+"]","g"),Pa="[^"+Ca+"]",Ip="[^"+Ca.replace("\\.","")+"]",Np=/((?:WC+[\/:])*)/.source.replace("WC",Pa),Lp=/(WCOD+)?/.source.replace("WCOD",Ip),Dp=/(?:\.(WC+)(?:\[(.+)\])?)?/.source.replace("WC",Pa),Up=/\.(WC+)(?:\[(.+)\])?/.source.replace("WC",Pa),Op=new RegExp("^"+Np+Lp+Dp+Up+"$"),Fp=["material","materials","bones","map"],pa=class{constructor(e,t,n){let s=n||ue.parseTrackName(t);this._targetGroup=e,this._bindings=e.subscribe_(t,s)}getValue(e,t){this.bind();let n=this._targetGroup.nCachedObjects_,s=this._bindings[n];s!==void 0&&s.getValue(e,t)}setValue(e,t){let n=this._bindings;for(let s=this._targetGroup.nCachedObjects_,r=n.length;s!==r;++s)n[s].setValue(e,t)}bind(){let e=this._bindings;for(let t=this._targetGroup.nCachedObjects_,n=e.length;t!==n;++t)e[t].bind()}unbind(){let e=this._bindings;for(let t=this._targetGroup.nCachedObjects_,n=e.length;t!==n;++t)e[t].unbind()}},ue=class i{constructor(e,t,n){this.path=t,this.parsedPath=n||i.parseTrackName(t),this.node=i.findNode(e,this.parsedPath.nodeName),this.rootNode=e,this.getValue=this._getValue_unbound,this.setValue=this._setValue_unbound}static create(e,t,n){return e&&e.isAnimationObjectGroup?new i.Composite(e,t,n):new i(e,t,n)}static sanitizeNodeName(e){return e.replace(/\s/g,"_").replace(Pp,"")}static parseTrackName(e){let t=Op.exec(e);if(t===null)throw new Error("THREE.PropertyBinding: Cannot parse trackName: "+e);let n={nodeName:t[2],objectName:t[3],objectIndex:t[4],propertyName:t[5],propertyIndex:t[6]},s=n.nodeName&&n.nodeName.lastIndexOf(".");if(s!==void 0&&s!==-1){let r=n.nodeName.substring(s+1);Fp.indexOf(r)!==-1&&(n.nodeName=n.nodeName.substring(0,s),n.objectName=r)}if(n.propertyName===null||n.propertyName.length===0)throw new Error("THREE.PropertyBinding: can not parse propertyName from trackName: "+e);return n}static findNode(e,t){if(t===void 0||t===""||t==="."||t===-1||t===e.name||t===e.uuid)return e;if(e.skeleton){let n=e.skeleton.getBoneByName(t);if(n!==void 0)return n}if(e.children){let n=function(r){for(let o=0;o<r.length;o++){let a=r[o];if(a.name===t||a.uuid===t)return a;let l=n(a.children);if(l)return l}return null},s=n(e.children);if(s)return s}return null}_getValue_unavailable(){}_setValue_unavailable(){}_getValue_direct(e,t){e[t]=this.targetObject[this.propertyName]}_getValue_array(e,t){let n=this.resolvedProperty;for(let s=0,r=n.length;s!==r;++s)e[t++]=n[s]}_getValue_arrayElement(e,t){e[t]=this.resolvedProperty[this.propertyIndex]}_getValue_toArray(e,t){this.resolvedProperty.toArray(e,t)}_setValue_direct(e,t){this.targetObject[this.propertyName]=e[t]}_setValue_direct_setNeedsUpdate(e,t){this.targetObject[this.propertyName]=e[t],this.targetObject.needsUpdate=!0}_setValue_direct_setMatrixWorldNeedsUpdate(e,t){this.targetObject[this.propertyName]=e[t],this.targetObject.matrixWorldNeedsUpdate=!0}_setValue_array(e,t){let n=this.resolvedProperty;for(let s=0,r=n.length;s!==r;++s)n[s]=e[t++]}_setValue_array_setNeedsUpdate(e,t){let n=this.resolvedProperty;for(let s=0,r=n.length;s!==r;++s)n[s]=e[t++];this.targetObject.needsUpdate=!0}_setValue_array_setMatrixWorldNeedsUpdate(e,t){let n=this.resolvedProperty;for(let s=0,r=n.length;s!==r;++s)n[s]=e[t++];this.targetObject.matrixWorldNeedsUpdate=!0}_setValue_arrayElement(e,t){this.resolvedProperty[this.propertyIndex]=e[t]}_setValue_arrayElement_setNeedsUpdate(e,t){this.resolvedProperty[this.propertyIndex]=e[t],this.targetObject.needsUpdate=!0}_setValue_arrayElement_setMatrixWorldNeedsUpdate(e,t){this.resolvedProperty[this.propertyIndex]=e[t],this.targetObject.matrixWorldNeedsUpdate=!0}_setValue_fromArray(e,t){this.resolvedProperty.fromArray(e,t)}_setValue_fromArray_setNeedsUpdate(e,t){this.resolvedProperty.fromArray(e,t),this.targetObject.needsUpdate=!0}_setValue_fromArray_setMatrixWorldNeedsUpdate(e,t){this.resolvedProperty.fromArray(e,t),this.targetObject.matrixWorldNeedsUpdate=!0}_getValue_unbound(e,t){this.bind(),this.getValue(e,t)}_setValue_unbound(e,t){this.bind(),this.setValue(e,t)}bind(){let e=this.node,t=this.parsedPath,n=t.objectName,s=t.propertyName,r=t.propertyIndex;if(e||(e=i.findNode(this.rootNode,t.nodeName),this.node=e),this.getValue=this._getValue_unavailable,this.setValue=this._setValue_unavailable,!e){Te("PropertyBinding: No target node found for track: "+this.path+".");return}if(n){let c=t.objectIndex;switch(n){case"materials":if(!e.material){pe("PropertyBinding: Can not bind to material as node does not have a material.",this);return}if(!e.material.materials){pe("PropertyBinding: Can not bind to material.materials as node.material does not have a materials array.",this);return}e=e.material.materials;break;case"bones":if(!e.skeleton){pe("PropertyBinding: Can not bind to bones as node does not have a skeleton.",this);return}e=e.skeleton.bones;for(let u=0;u<e.length;u++)if(e[u].name===c){c=u;break}break;case"map":if("map"in e){e=e.map;break}if(!e.material){pe("PropertyBinding: Can not bind to material as node does not have a material.",this);return}if(!e.material.map){pe("PropertyBinding: Can not bind to material.map as node.material does not have a map.",this);return}e=e.material.map;break;default:if(e[n]===void 0){pe("PropertyBinding: Can not bind to objectName of node undefined.",this);return}e=e[n]}if(c!==void 0){if(e[c]===void 0){pe("PropertyBinding: Trying to bind to objectIndex of objectName, but is undefined.",this,e);return}e=e[c]}}let o=e[s];if(o===void 0){let c=t.nodeName;pe("PropertyBinding: Trying to update property for track: "+c+"."+s+" but it wasn't found.",e);return}let a=this.Versioning.None;this.targetObject=e,e.isMaterial===!0?a=this.Versioning.NeedsUpdate:e.isObject3D===!0&&(a=this.Versioning.MatrixWorldNeedsUpdate);let l=this.BindingType.Direct;if(r!==void 0){if(s==="morphTargetInfluences"){if(!e.geometry){pe("PropertyBinding: Can not bind to morphTargetInfluences because node does not have a geometry.",this);return}if(!e.geometry.morphAttributes){pe("PropertyBinding: Can not bind to morphTargetInfluences because node does not have a geometry.morphAttributes.",this);return}e.morphTargetDictionary[r]!==void 0&&(r=e.morphTargetDictionary[r])}l=this.BindingType.ArrayElement,this.resolvedProperty=o,this.propertyIndex=r}else o.fromArray!==void 0&&o.toArray!==void 0?(l=this.BindingType.HasFromToArray,this.resolvedProperty=o):Array.isArray(o)?(l=this.BindingType.EntireArray,this.resolvedProperty=o):this.propertyName=s;this.getValue=this.GetterByBindingType[l],this.setValue=this.SetterByBindingTypeAndVersioning[l][a]}unbind(){this.node=null,this.getValue=this._getValue_unbound,this.setValue=this._setValue_unbound}};ue.Composite=pa;ue.prototype.BindingType={Direct:0,EntireArray:1,ArrayElement:2,HasFromToArray:3};ue.prototype.Versioning={None:0,NeedsUpdate:1,MatrixWorldNeedsUpdate:2};ue.prototype.GetterByBindingType=[ue.prototype._getValue_direct,ue.prototype._getValue_array,ue.prototype._getValue_arrayElement,ue.prototype._getValue_toArray];ue.prototype.SetterByBindingTypeAndVersioning=[[ue.prototype._setValue_direct,ue.prototype._setValue_direct_setNeedsUpdate,ue.prototype._setValue_direct_setMatrixWorldNeedsUpdate],[ue.prototype._setValue_array,ue.prototype._setValue_array_setNeedsUpdate,ue.prototype._setValue_array_setMatrixWorldNeedsUpdate],[ue.prototype._setValue_arrayElement,ue.prototype._setValue_arrayElement_setNeedsUpdate,ue.prototype._setValue_arrayElement_setMatrixWorldNeedsUpdate],[ue.prototype._setValue_fromArray,ue.prototype._setValue_fromArray_setNeedsUpdate,ue.prototype._setValue_fromArray_setMatrixWorldNeedsUpdate]];var Ox=new Float32Array(1);var ma=class{static{this.prototype.isMatrix2=!0}constructor(e,t,n,s){this.elements=[1,0,0,1],e!==void 0&&this.set(e,t,n,s)}identity(){return this.set(1,0,0,1),this}fromArray(e,t=0){for(let n=0;n<4;n++)this.elements[n]=e[n+t];return this}set(e,t,n,s){let r=this.elements;return r[0]=e,r[2]=t,r[1]=n,r[3]=s,this}};var eu=new b,er=new b,ai=new b,li=new b,$o=new b,Bp=new b,kp=new b,Ie=class{constructor(e=new b,t=new b){this.start=e,this.end=t}set(e,t){return this.start.copy(e),this.end.copy(t),this}copy(e){return this.start.copy(e.start),this.end.copy(e.end),this}getCenter(e){return e.addVectors(this.start,this.end).multiplyScalar(.5)}delta(e){return e.subVectors(this.end,this.start)}distanceSq(){return this.start.distanceToSquared(this.end)}distance(){return this.start.distanceTo(this.end)}at(e,t){return this.delta(t).multiplyScalar(e).add(this.start)}closestPointToPointParameter(e,t){eu.subVectors(e,this.start),er.subVectors(this.end,this.start);let n=er.dot(er);if(n===0)return 0;let r=er.dot(eu)/n;return t&&(r=Y(r,0,1)),r}closestPointToPoint(e,t,n){let s=this.closestPointToPointParameter(e,t);return this.delta(n).multiplyScalar(s).add(this.start)}distanceSqToLine3(e,t=Bp,n=kp){let s=10000000000000001e-32,r,o,a=this.start,l=e.start,c=this.end,u=e.end;ai.subVectors(c,a),li.subVectors(u,l),$o.subVectors(a,l);let f=ai.dot(ai),h=li.dot(li),d=li.dot($o);if(f<=s&&h<=s)return t.copy(a),n.copy(l),t.distanceToSquared(n);if(f<=s)r=0,o=d/h,o=Y(o,0,1);else{let p=ai.dot($o);if(h<=s)o=0,r=Y(-p/f,0,1);else{let m=ai.dot(li),g=f*h-m*m;g!==0?r=Y((m*d-p*h)/g,0,1):r=0,o=(m*r+d)/h,o<0?(o=0,r=Y(-p/f,0,1)):o>1&&(o=1,r=Y((m-p)/f,0,1))}}return t.copy(a).addScaledVector(ai,r),n.copy(l).addScaledVector(li,o),t.distanceToSquared(n)}applyMatrix4(e){return this.start.applyMatrix4(e),this.end.applyMatrix4(e),this}equals(e){return e.start.equals(this.start)&&e.end.equals(this.end)}clone(){return new this.constructor().copy(this)}};typeof __THREE_DEVTOOLS__<"u"&&__THREE_DEVTOOLS__.dispatchEvent(new CustomEvent("register",{detail:{revision:"187"}}));typeof window<"u"&&(window.__THREE__?Te("WARNING: Multiple instances of Three.js being imported."):window.__THREE__="187");var qp=`#ifdef USE_ALPHAHASH
	if ( diffuseColor.a < getAlphaHashThreshold( vPosition ) ) discard;
#endif`,Yp=`#ifdef USE_ALPHAHASH
	const float ALPHA_HASH_SCALE = 0.05;
	float hash2D( vec2 value ) {
		return fract( 1.0e4 * sin( 17.0 * value.x + 0.1 * value.y ) * ( 0.1 + abs( sin( 13.0 * value.y + value.x ) ) ) );
	}
	float hash3D( vec3 value ) {
		return hash2D( vec2( hash2D( value.xy ), value.z ) );
	}
	float getAlphaHashThreshold( vec3 position ) {
		float maxDeriv = max(
			length( dFdx( position.xyz ) ),
			length( dFdy( position.xyz ) )
		);
		float pixScale = 1.0 / ( ALPHA_HASH_SCALE * maxDeriv );
		vec2 pixScales = vec2(
			exp2( floor( log2( pixScale ) ) ),
			exp2( ceil( log2( pixScale ) ) )
		);
		vec2 alpha = vec2(
			hash3D( floor( pixScales.x * position.xyz ) ),
			hash3D( floor( pixScales.y * position.xyz ) )
		);
		float lerpFactor = fract( log2( pixScale ) );
		float x = ( 1.0 - lerpFactor ) * alpha.x + lerpFactor * alpha.y;
		float a = min( lerpFactor, 1.0 - lerpFactor );
		vec3 cases = vec3(
			x * x / ( 2.0 * a * ( 1.0 - a ) ),
			( x - 0.5 * a ) / ( 1.0 - a ),
			1.0 - ( ( 1.0 - x ) * ( 1.0 - x ) / ( 2.0 * a * ( 1.0 - a ) ) )
		);
		float threshold = ( x < ( 1.0 - a ) )
			? ( ( x < a ) ? cases.x : cases.y )
			: cases.z;
		return clamp( threshold , 1.0e-6, 1.0 );
	}
#endif`,Zp=`#ifdef USE_ALPHAMAP
	diffuseColor.a *= texture2D( alphaMap, vAlphaMapUv ).g;
#endif`,$p=`#ifdef USE_ALPHAMAP
	uniform sampler2D alphaMap;
#endif`,Jp=`#ifdef USE_ALPHATEST
	#ifdef ALPHA_TO_COVERAGE
	diffuseColor.a = smoothstep( alphaTest, alphaTest + fwidth( diffuseColor.a ), diffuseColor.a );
	if ( diffuseColor.a == 0.0 ) discard;
	#else
	if ( diffuseColor.a < alphaTest ) discard;
	#endif
#endif`,Kp=`#ifdef USE_ALPHATEST
	uniform float alphaTest;
#endif`,jp=`#ifdef USE_AOMAP
	float ambientOcclusion = ( texture2D( aoMap, vAoMapUv ).r - 1.0 ) * aoMapIntensity + 1.0;
	reflectedLight.indirectDiffuse *= ambientOcclusion;
	#if defined( USE_CLEARCOAT ) 
		clearcoatSpecularIndirect *= ambientOcclusion;
	#endif
	#if defined( USE_SHEEN ) 
		sheenSpecularIndirect *= ambientOcclusion;
	#endif
	#if defined( USE_ENVMAP ) && defined( STANDARD )
		float dotNV = saturate( dot( geometryNormal, geometryViewDir ) );
		reflectedLight.indirectSpecular *= computeSpecularOcclusion( dotNV, ambientOcclusion, material.roughness );
	#endif
#endif`,Qp=`#ifdef USE_AOMAP
	uniform sampler2D aoMap;
	uniform float aoMapIntensity;
#endif`,em=`#ifdef USE_BATCHING
	#if ! defined( GL_ANGLE_multi_draw )
	#define gl_DrawID _gl_DrawID
	uniform int _gl_DrawID;
	#endif
	uniform highp sampler2D batchingTexture;
	uniform highp usampler2D batchingIdTexture;
	mat4 getBatchingMatrix( const in float i ) {
		int size = textureSize( batchingTexture, 0 ).x;
		int j = int( i ) * 4;
		int x = j % size;
		int y = j / size;
		vec4 v1 = texelFetch( batchingTexture, ivec2( x, y ), 0 );
		vec4 v2 = texelFetch( batchingTexture, ivec2( x + 1, y ), 0 );
		vec4 v3 = texelFetch( batchingTexture, ivec2( x + 2, y ), 0 );
		vec4 v4 = texelFetch( batchingTexture, ivec2( x + 3, y ), 0 );
		return mat4( v1, v2, v3, v4 );
	}
	float getIndirectIndex( const in int i ) {
		int size = textureSize( batchingIdTexture, 0 ).x;
		int x = i % size;
		int y = i / size;
		return float( texelFetch( batchingIdTexture, ivec2( x, y ), 0 ).r );
	}
#endif
#ifdef USE_BATCHING_COLOR
	uniform sampler2D batchingColorTexture;
	vec4 getBatchingColor( const in float i ) {
		int size = textureSize( batchingColorTexture, 0 ).x;
		int j = int( i );
		int x = j % size;
		int y = j / size;
		return texelFetch( batchingColorTexture, ivec2( x, y ), 0 );
	}
#endif`,tm=`#ifdef USE_BATCHING
	mat4 batchingMatrix = getBatchingMatrix( getIndirectIndex( gl_DrawID ) );
#endif`,nm=`vec3 transformed = vec3( position );
#ifdef USE_ALPHAHASH
	vPosition = vec3( position );
#endif`,im=`vec3 objectNormal = vec3( normal );
#ifdef USE_TANGENT
	vec3 objectTangent = vec3( tangent.xyz );
#endif`,sm=`float G_BlinnPhong_Implicit( ) {
	return 0.25;
}
float D_BlinnPhong( const in float shininess, const in float dotNH ) {
	return RECIPROCAL_PI * ( shininess * 0.5 + 1.0 ) * pow( dotNH, shininess );
}
vec3 BRDF_BlinnPhong( const in vec3 lightDir, const in vec3 viewDir, const in vec3 normal, const in vec3 specularColor, const in float shininess ) {
	vec3 halfDir = normalize( lightDir + viewDir );
	float dotNH = saturate( dot( normal, halfDir ) );
	float dotVH = saturate( dot( viewDir, halfDir ) );
	vec3 F = F_Schlick( specularColor, 1.0, dotVH );
	float G = G_BlinnPhong_Implicit( );
	float D = D_BlinnPhong( shininess, dotNH );
	return F * ( G * D );
} // validated`,rm=`#ifdef USE_IRIDESCENCE
	const mat3 XYZ_TO_REC709 = mat3(
		 3.2404542, -0.9692660,  0.0556434,
		-1.5371385,  1.8760108, -0.2040259,
		-0.4985314,  0.0415560,  1.0572252
	);
	vec3 Fresnel0ToIor( vec3 fresnel0 ) {
		vec3 sqrtF0 = sqrt( fresnel0 );
		return ( vec3( 1.0 ) + sqrtF0 ) / ( vec3( 1.0 ) - sqrtF0 );
	}
	vec3 IorToFresnel0( vec3 transmittedIor, float incidentIor ) {
		return pow2( ( transmittedIor - vec3( incidentIor ) ) / ( transmittedIor + vec3( incidentIor ) ) );
	}
	float IorToFresnel0( float transmittedIor, float incidentIor ) {
		return pow2( ( transmittedIor - incidentIor ) / ( transmittedIor + incidentIor ));
	}
	vec3 evalSensitivity( float OPD, vec3 shift ) {
		float phase = 2.0 * PI * OPD * 1.0e-9;
		vec3 val = vec3( 5.4856e-13, 4.4201e-13, 5.2481e-13 );
		vec3 pos = vec3( 1.6810e+06, 1.7953e+06, 2.2084e+06 );
		vec3 var = vec3( 4.3278e+09, 9.3046e+09, 6.6121e+09 );
		vec3 xyz = val * sqrt( 2.0 * PI * var ) * cos( pos * phase + shift ) * exp( - pow2( phase ) * var );
		xyz.x += 9.7470e-14 * sqrt( 2.0 * PI * 4.5282e+09 ) * cos( 2.2399e+06 * phase + shift[ 0 ] ) * exp( - 4.5282e+09 * pow2( phase ) );
		xyz /= 1.0685e-7;
		vec3 rgb = XYZ_TO_REC709 * xyz;
		return rgb;
	}
	vec3 evalIridescence( float outsideIOR, float eta2, float cosTheta1, float thinFilmThickness, vec3 baseF0 ) {
		vec3 I;
		float iridescenceIOR = mix( outsideIOR, eta2, smoothstep( 0.0, 0.03, thinFilmThickness ) );
		float sinTheta2Sq = pow2( outsideIOR / iridescenceIOR ) * ( 1.0 - pow2( cosTheta1 ) );
		float cosTheta2Sq = 1.0 - sinTheta2Sq;
		if ( cosTheta2Sq < 0.0 ) {
			return vec3( 1.0 );
		}
		float cosTheta2 = sqrt( cosTheta2Sq );
		float R0 = IorToFresnel0( iridescenceIOR, outsideIOR );
		float R12 = F_Schlick( R0, 1.0, cosTheta1 );
		float T121 = 1.0 - R12;
		float phi12 = 0.0;
		if ( iridescenceIOR < outsideIOR ) phi12 = PI;
		float phi21 = PI - phi12;
		vec3 baseIOR = Fresnel0ToIor( clamp( baseF0, 0.0, 0.9999 ) );		vec3 R1 = IorToFresnel0( baseIOR, iridescenceIOR );
		vec3 R23 = F_Schlick( R1, 1.0, cosTheta2 );
		vec3 phi23 = vec3( 0.0 );
		if ( baseIOR[ 0 ] < iridescenceIOR ) phi23[ 0 ] = PI;
		if ( baseIOR[ 1 ] < iridescenceIOR ) phi23[ 1 ] = PI;
		if ( baseIOR[ 2 ] < iridescenceIOR ) phi23[ 2 ] = PI;
		float OPD = 2.0 * iridescenceIOR * thinFilmThickness * cosTheta2;
		vec3 phi = vec3( phi21 ) + phi23;
		vec3 R123 = clamp( R12 * R23, 1e-5, 0.9999 );
		vec3 r123 = sqrt( R123 );
		vec3 Rs = pow2( T121 ) * R23 / ( vec3( 1.0 ) - R123 );
		vec3 C0 = R12 + Rs;
		I = C0;
		vec3 Cm = Rs - T121;
		for ( int m = 1; m <= 2; ++ m ) {
			Cm *= r123;
			vec3 Sm = 2.0 * evalSensitivity( float( m ) * OPD, float( m ) * phi );
			I += Cm * Sm;
		}
		return max( I, vec3( 0.0 ) );
	}
#endif`,om=`#ifdef USE_BUMPMAP
	uniform sampler2D bumpMap;
	uniform float bumpScale;
	vec2 dHdxy_fwd() {
		vec2 dSTdx = dFdx( vBumpMapUv );
		vec2 dSTdy = dFdy( vBumpMapUv );
		float Hll = bumpScale * texture2D( bumpMap, vBumpMapUv ).x;
		float dBx = bumpScale * texture2D( bumpMap, vBumpMapUv + dSTdx ).x - Hll;
		float dBy = bumpScale * texture2D( bumpMap, vBumpMapUv + dSTdy ).x - Hll;
		return vec2( dBx, dBy );
	}
	vec3 perturbNormalArb( vec3 surf_pos, vec3 surf_norm, vec2 dHdxy, float faceDirection ) {
		vec3 vSigmaX = normalize( dFdx( surf_pos.xyz ) );
		vec3 vSigmaY = normalize( dFdy( surf_pos.xyz ) );
		vec3 vN = surf_norm;
		vec3 R1 = cross( vSigmaY, vN );
		vec3 R2 = cross( vN, vSigmaX );
		float fDet = dot( vSigmaX, R1 ) * faceDirection;
		vec3 vGrad = sign( fDet ) * ( dHdxy.x * R1 + dHdxy.y * R2 );
		return normalize( abs( fDet ) * surf_norm - vGrad );
	}
#endif`,am=`#if NUM_CLIPPING_PLANES > 0
	vec4 plane;
	#ifdef ALPHA_TO_COVERAGE
		float distanceToPlane, distanceGradient;
		float clipOpacity = 1.0;
		#pragma unroll_loop_start
		for ( int i = 0; i < UNION_CLIPPING_PLANES; i ++ ) {
			plane = clippingPlanes[ i ];
			distanceToPlane = - dot( vClipPosition, plane.xyz ) + plane.w;
			distanceGradient = fwidth( distanceToPlane ) / 2.0;
			clipOpacity *= smoothstep( - distanceGradient, distanceGradient, distanceToPlane );
			if ( clipOpacity == 0.0 ) discard;
		}
		#pragma unroll_loop_end
		#if UNION_CLIPPING_PLANES < NUM_CLIPPING_PLANES
			float unionClipOpacity = 1.0;
			#pragma unroll_loop_start
			for ( int i = UNION_CLIPPING_PLANES; i < NUM_CLIPPING_PLANES; i ++ ) {
				plane = clippingPlanes[ i ];
				distanceToPlane = - dot( vClipPosition, plane.xyz ) + plane.w;
				distanceGradient = fwidth( distanceToPlane ) / 2.0;
				unionClipOpacity *= 1.0 - smoothstep( - distanceGradient, distanceGradient, distanceToPlane );
			}
			#pragma unroll_loop_end
			clipOpacity *= 1.0 - unionClipOpacity;
		#endif
		diffuseColor.a *= clipOpacity;
		if ( diffuseColor.a == 0.0 ) discard;
	#else
		#pragma unroll_loop_start
		for ( int i = 0; i < UNION_CLIPPING_PLANES; i ++ ) {
			plane = clippingPlanes[ i ];
			if ( dot( vClipPosition, plane.xyz ) > plane.w ) discard;
		}
		#pragma unroll_loop_end
		#if UNION_CLIPPING_PLANES < NUM_CLIPPING_PLANES
			bool clipped = true;
			#pragma unroll_loop_start
			for ( int i = UNION_CLIPPING_PLANES; i < NUM_CLIPPING_PLANES; i ++ ) {
				plane = clippingPlanes[ i ];
				clipped = ( dot( vClipPosition, plane.xyz ) > plane.w ) && clipped;
			}
			#pragma unroll_loop_end
			if ( clipped ) discard;
		#endif
	#endif
#endif`,lm=`#if NUM_CLIPPING_PLANES > 0
	varying vec3 vClipPosition;
	uniform vec4 clippingPlanes[ NUM_CLIPPING_PLANES ];
#endif`,cm=`#if NUM_CLIPPING_PLANES > 0
	varying vec3 vClipPosition;
#endif`,um=`#if NUM_CLIPPING_PLANES > 0
	vClipPosition = - mvPosition.xyz;
#endif`,hm=`#if defined( USE_COLOR ) || defined( USE_COLOR_ALPHA )
	diffuseColor *= vColor;
#endif`,fm=`#if defined( USE_COLOR ) || defined( USE_COLOR_ALPHA )
	varying vec4 vColor;
#endif`,dm=`#if defined( USE_COLOR ) || defined( USE_COLOR_ALPHA ) || defined( USE_INSTANCING_COLOR ) || defined( USE_BATCHING_COLOR )
	varying vec4 vColor;
#endif`,pm=`#if defined( USE_COLOR ) || defined( USE_COLOR_ALPHA ) || defined( USE_INSTANCING_COLOR ) || defined( USE_BATCHING_COLOR )
	vColor = vec4( 1.0 );
#endif
#ifdef USE_COLOR_ALPHA
	vColor *= color;
#elif defined( USE_COLOR )
	vColor.rgb *= color;
#endif
#ifdef USE_INSTANCING_COLOR
	vColor.rgb *= instanceColor.rgb;
#endif
#ifdef USE_BATCHING_COLOR
	vColor *= getBatchingColor( getIndirectIndex( gl_DrawID ) );
#endif`,mm=`#define PI 3.141592653589793
#define PI2 6.283185307179586
#define PI_HALF 1.5707963267948966
#define RECIPROCAL_PI 0.3183098861837907
#define RECIPROCAL_PI2 0.15915494309189535
#define EPSILON 1e-6
#ifndef saturate
#define saturate( a ) clamp( a, 0.0, 1.0 )
#endif
#define whiteComplement( a ) ( 1.0 - saturate( a ) )
float pow2( const in float x ) { return x*x; }
vec3 pow2( const in vec3 x ) { return x*x; }
float pow3( const in float x ) { return x*x*x; }
float pow4( const in float x ) { float x2 = x*x; return x2*x2; }
float max3( const in vec3 v ) { return max( max( v.x, v.y ), v.z ); }
float average( const in vec3 v ) { return dot( v, vec3( 0.3333333 ) ); }
highp float rand( const in vec2 uv ) {
	const highp float a = 12.9898, b = 78.233, c = 43758.5453;
	highp float dt = dot( uv.xy, vec2( a,b ) ), sn = mod( dt, PI );
	return fract( sin( sn ) * c );
}
#ifdef HIGH_PRECISION
	float precisionSafeLength( vec3 v ) { return length( v ); }
#else
	float precisionSafeLength( vec3 v ) {
		float maxComponent = max3( abs( v ) );
		return length( v / maxComponent ) * maxComponent;
	}
#endif
struct IncidentLight {
	vec3 color;
	vec3 direction;
	bool visible;
};
struct ReflectedLight {
	vec3 directDiffuse;
	vec3 directSpecular;
	vec3 indirectDiffuse;
	vec3 indirectSpecular;
};
#ifdef USE_ALPHAHASH
	varying vec3 vPosition;
#endif
vec3 transformDirection( in vec3 dir, in mat4 matrix ) {
	return normalize( ( matrix * vec4( dir, 0.0 ) ).xyz );
}
#define inverseTransformDirection transformDirectionByInverseViewMatrix
vec3 transformNormalByInverseViewMatrix( in vec3 normal, in mat4 viewMatrix ) {
	return normalize( ( vec4( normal, 0.0 ) * viewMatrix ).xyz );
}
vec3 transformDirectionByInverseViewMatrix( in vec3 dir, in mat4 viewMatrix ) {
	return normalize( ( vec4( dir, 0.0 ) * viewMatrix ).xyz );
}
bool isPerspectiveMatrix( mat4 m ) {
	return m[ 2 ][ 3 ] == - 1.0;
}
vec2 equirectUv( in vec3 dir ) {
	float u = atan( dir.z, dir.x ) * RECIPROCAL_PI2 + 0.5;
	float v = asin( clamp( dir.y, - 1.0, 1.0 ) ) * RECIPROCAL_PI + 0.5;
	return vec2( u, v );
}
vec3 BRDF_Lambert( const in vec3 diffuseColor ) {
	return RECIPROCAL_PI * diffuseColor;
}
vec3 F_Schlick( const in vec3 f0, const in float f90, const in float dotVH ) {
	float fresnel = exp2( ( - 5.55473 * dotVH - 6.98316 ) * dotVH );
	return f0 * ( 1.0 - fresnel ) + ( f90 * fresnel );
}
float F_Schlick( const in float f0, const in float f90, const in float dotVH ) {
	float fresnel = exp2( ( - 5.55473 * dotVH - 6.98316 ) * dotVH );
	return f0 * ( 1.0 - fresnel ) + ( f90 * fresnel );
} // validated`,gm=`vec3 transformedNormal = objectNormal;
#ifdef USE_TANGENT
	vec3 transformedTangent = objectTangent;
#endif
#ifdef USE_BATCHING
	mat3 bm = mat3( batchingMatrix );
	transformedNormal /= vec3( dot( bm[ 0 ], bm[ 0 ] ), dot( bm[ 1 ], bm[ 1 ] ), dot( bm[ 2 ], bm[ 2 ] ) );
	transformedNormal = bm * transformedNormal;
	#ifdef USE_TANGENT
		transformedTangent = bm * transformedTangent;
	#endif
#endif
#ifdef USE_INSTANCING
	mat3 im = mat3( instanceMatrix );
	transformedNormal /= vec3( dot( im[ 0 ], im[ 0 ] ), dot( im[ 1 ], im[ 1 ] ), dot( im[ 2 ], im[ 2 ] ) );
	transformedNormal = im * transformedNormal;
	#ifdef USE_TANGENT
		transformedTangent = im * transformedTangent;
	#endif
#endif
transformedNormal = normalMatrix * transformedNormal;
#ifdef FLIP_SIDED
	transformedNormal = - transformedNormal;
#endif
#ifdef USE_TANGENT
	transformedTangent = ( modelViewMatrix * vec4( transformedTangent, 0.0 ) ).xyz;
#endif`,_m=`#ifdef USE_DISPLACEMENTMAP
	uniform sampler2D displacementMap;
	uniform float displacementScale;
	uniform float displacementBias;
#endif`,xm=`#ifdef USE_DISPLACEMENTMAP
	transformed += normalize( objectNormal ) * ( texture2D( displacementMap, vDisplacementMapUv ).x * displacementScale + displacementBias );
#endif`,ym=`#ifdef USE_EMISSIVEMAP
	vec4 emissiveColor = texture2D( emissiveMap, vEmissiveMapUv );
	#ifdef DECODE_VIDEO_TEXTURE_EMISSIVE
		emissiveColor = sRGBTransferEOTF( emissiveColor );
	#endif
	totalEmissiveRadiance *= emissiveColor.rgb;
#endif`,vm=`#ifdef USE_EMISSIVEMAP
	uniform sampler2D emissiveMap;
#endif`,Sm="gl_FragColor = linearToOutputTexel( gl_FragColor );",Mm=`vec4 LinearTransferOETF( in vec4 value ) {
	return value;
}
vec4 sRGBTransferEOTF( in vec4 value ) {
	return vec4( mix( pow( value.rgb * 0.9478672986 + vec3( 0.0521327014 ), vec3( 2.4 ) ), value.rgb * 0.0773993808, vec3( lessThanEqual( value.rgb, vec3( 0.04045 ) ) ) ), value.a );
}
vec4 sRGBTransferOETF( in vec4 value ) {
	return vec4( mix( pow( value.rgb, vec3( 0.41666 ) ) * 1.055 - vec3( 0.055 ), value.rgb * 12.92, vec3( lessThanEqual( value.rgb, vec3( 0.0031308 ) ) ) ), value.a );
}`,bm=`#ifdef USE_ENVMAP
	#ifdef ENV_WORLDPOS
		vec3 cameraToFrag;
		if ( isOrthographic ) {
			cameraToFrag = normalize( vec3( - viewMatrix[ 0 ][ 2 ], - viewMatrix[ 1 ][ 2 ], - viewMatrix[ 2 ][ 2 ] ) );
		} else {
			cameraToFrag = normalize( vWorldPosition - cameraPosition );
		}
		vec3 worldNormal = transformNormalByInverseViewMatrix( normal, viewMatrix );
		#ifdef ENVMAP_MODE_REFLECTION
			vec3 reflectVec = reflect( cameraToFrag, worldNormal );
		#else
			vec3 reflectVec = refract( cameraToFrag, worldNormal, refractionRatio );
		#endif
	#else
		vec3 reflectVec = vReflect;
	#endif
	#ifdef ENVMAP_TYPE_CUBE
		vec4 envColor = textureCube( envMap, envMapRotation * reflectVec );
		#ifdef ENVMAP_BLENDING_MULTIPLY
			outgoingLight = mix( outgoingLight, outgoingLight * envColor.xyz, specularStrength * reflectivity );
		#elif defined( ENVMAP_BLENDING_MIX )
			outgoingLight = mix( outgoingLight, envColor.xyz, specularStrength * reflectivity );
		#elif defined( ENVMAP_BLENDING_ADD )
			outgoingLight += envColor.xyz * specularStrength * reflectivity;
		#endif
	#endif
#endif`,Tm=`#ifdef USE_ENVMAP
	uniform float envMapIntensity;
	uniform mat3 envMapRotation;
	uniform samplerCube envMap;
	#ifdef ENVMAP_TYPE_PMREM
		float roughnessToMip( const in float roughness ) {
			float r = clamp( roughness, 0.0, 1.0 );
			return ENVMAP_MAX_LOD * r * ( 2.0 - r );
		}
	#endif
#endif`,Em=`#ifdef USE_ENVMAP
	uniform float reflectivity;
	#if defined( USE_BUMPMAP ) || defined( USE_NORMALMAP ) || defined( PHONG ) || defined( LAMBERT )
		#define ENV_WORLDPOS
	#endif
	#ifdef ENV_WORLDPOS
		varying vec3 vWorldPosition;
		uniform float refractionRatio;
	#else
		varying vec3 vReflect;
	#endif
#endif`,wm=`#ifdef USE_ENVMAP
	#if defined( USE_BUMPMAP ) || defined( USE_NORMALMAP ) || defined( PHONG ) || defined( LAMBERT )
		#define ENV_WORLDPOS
	#endif
	#ifdef ENV_WORLDPOS
		
		varying vec3 vWorldPosition;
	#else
		varying vec3 vReflect;
		uniform float refractionRatio;
	#endif
#endif`,Am=`#ifdef USE_ENVMAP
	#ifdef ENV_WORLDPOS
		vWorldPosition = worldPosition.xyz;
	#else
		vec3 cameraToVertex;
		if ( isOrthographic ) {
			cameraToVertex = normalize( vec3( - viewMatrix[ 0 ][ 2 ], - viewMatrix[ 1 ][ 2 ], - viewMatrix[ 2 ][ 2 ] ) );
		} else {
			cameraToVertex = normalize( worldPosition.xyz - cameraPosition );
		}
		vec3 worldNormal = transformNormalByInverseViewMatrix( transformedNormal, viewMatrix );
		#ifdef ENVMAP_MODE_REFLECTION
			vReflect = reflect( cameraToVertex, worldNormal );
		#else
			vReflect = refract( cameraToVertex, worldNormal, refractionRatio );
		#endif
	#endif
#endif`,Rm=`#ifdef USE_FOG
	vFogDepth = - mvPosition.z;
#endif`,Cm=`#ifdef USE_FOG
	varying float vFogDepth;
#endif`,Pm=`#ifdef USE_FOG
	#ifdef FOG_EXP2
		float fogFactor = 1.0 - exp( - fogDensity * fogDensity * vFogDepth * vFogDepth );
	#else
		float fogFactor = smoothstep( fogNear, fogFar, vFogDepth );
	#endif
	gl_FragColor.rgb = mix( gl_FragColor.rgb, fogColor, fogFactor );
#endif`,Im=`#ifdef USE_FOG
	uniform vec3 fogColor;
	varying float vFogDepth;
	#ifdef FOG_EXP2
		uniform float fogDensity;
	#else
		uniform float fogNear;
		uniform float fogFar;
	#endif
#endif`,Nm=`#ifdef USE_GRADIENTMAP
	uniform sampler2D gradientMap;
#endif
vec3 getGradientIrradiance( vec3 normal, vec3 lightDirection ) {
	float dotNL = dot( normal, lightDirection );
	vec2 coord = vec2( dotNL * 0.5 + 0.5, 0.0 );
	#ifdef USE_GRADIENTMAP
		return vec3( texture2D( gradientMap, coord ).r );
	#else
		vec2 fw = fwidth( coord ) * 0.5;
		return mix( vec3( 0.7 ), vec3( 1.0 ), smoothstep( 0.7 - fw.x, 0.7 + fw.x, coord.x ) );
	#endif
}`,Lm=`#ifdef USE_LIGHTMAP
	uniform sampler2D lightMap;
	uniform float lightMapIntensity;
#endif`,Dm=`LambertMaterial material;
material.diffuseColor = diffuseColor.rgb;
material.specularStrength = specularStrength;`,Um=`varying vec3 vViewPosition;
struct LambertMaterial {
	vec3 diffuseColor;
	float specularStrength;
};
void RE_Direct_Lambert( const in IncidentLight directLight, const in vec3 geometryPosition, const in vec3 geometryNormal, const in vec3 geometryViewDir, const in vec3 geometryClearcoatNormal, const in LambertMaterial material, inout ReflectedLight reflectedLight ) {
	float dotNL = saturate( dot( geometryNormal, directLight.direction ) );
	vec3 irradiance = dotNL * directLight.color;
	reflectedLight.directDiffuse += irradiance * BRDF_Lambert( material.diffuseColor );
}
void RE_IndirectDiffuse_Lambert( const in vec3 irradiance, const in vec3 geometryPosition, const in vec3 geometryNormal, const in vec3 geometryViewDir, const in vec3 geometryClearcoatNormal, const in LambertMaterial material, inout ReflectedLight reflectedLight ) {
	reflectedLight.indirectDiffuse += irradiance * BRDF_Lambert( material.diffuseColor );
}
#define RE_Direct				RE_Direct_Lambert
#define RE_IndirectDiffuse		RE_IndirectDiffuse_Lambert`,Om=`uniform bool receiveShadow;
uniform vec3 ambientLightColor;
#if defined( USE_LIGHT_PROBES )
	uniform vec3 lightProbe[ 9 ];
#endif
vec3 shGetIrradianceAt( in vec3 normal, in vec3 shCoefficients[ 9 ] ) {
	float x = normal.x, y = normal.y, z = normal.z;
	vec3 result = shCoefficients[ 0 ] * 0.886227;
	result += shCoefficients[ 1 ] * 2.0 * 0.511664 * y;
	result += shCoefficients[ 2 ] * 2.0 * 0.511664 * z;
	result += shCoefficients[ 3 ] * 2.0 * 0.511664 * x;
	result += shCoefficients[ 4 ] * 2.0 * 0.429043 * x * y;
	result += shCoefficients[ 5 ] * 2.0 * 0.429043 * y * z;
	result += shCoefficients[ 6 ] * ( 0.743125 * z * z - 0.247708 );
	result += shCoefficients[ 7 ] * 2.0 * 0.429043 * x * z;
	result += shCoefficients[ 8 ] * 0.429043 * ( x * x - y * y );
	return result;
}
vec3 getLightProbeIrradiance( const in vec3 lightProbe[ 9 ], const in vec3 normal ) {
	vec3 worldNormal = transformNormalByInverseViewMatrix( normal, viewMatrix );
	vec3 irradiance = shGetIrradianceAt( worldNormal, lightProbe );
	return irradiance;
}
vec3 getAmbientLightIrradiance( const in vec3 ambientLightColor ) {
	vec3 irradiance = ambientLightColor;
	return irradiance;
}
float getDistanceAttenuation( const in float lightDistance, const in float cutoffDistance, const in float decayExponent ) {
	float distanceFalloff = 1.0 / max( pow( lightDistance, decayExponent ), 0.01 );
	if ( cutoffDistance > 0.0 ) {
		distanceFalloff *= pow2( saturate( 1.0 - pow4( lightDistance / cutoffDistance ) ) );
	}
	return distanceFalloff;
}
float getSpotAttenuation( const in float coneCosine, const in float penumbraCosine, const in float angleCosine ) {
	return smoothstep( coneCosine, penumbraCosine, angleCosine );
}
#if NUM_SUN_LIGHTS > 0
	struct SunLight {
		vec3 direction;
		vec3 color;
	};
	uniform SunLight sunLights[ NUM_SUN_LIGHTS ];
	void getSunLightInfo( const in SunLight sunLight, out IncidentLight light ) {
		light.color = sunLight.color;
		light.direction = sunLight.direction;
		light.visible = true;
	}
#endif
#if NUM_DIR_LIGHTS > 0
	struct DirectionalLight {
		vec3 direction;
		vec3 color;
	};
	uniform DirectionalLight directionalLights[ NUM_DIR_LIGHTS ];
	void getDirectionalLightInfo( const in DirectionalLight directionalLight, out IncidentLight light ) {
		light.color = directionalLight.color;
		light.direction = directionalLight.direction;
		light.visible = true;
	}
#endif
#if NUM_POINT_LIGHTS > 0
	struct PointLight {
		vec3 position;
		vec3 color;
		float distance;
		float decay;
	};
	uniform PointLight pointLights[ NUM_POINT_LIGHTS ];
	void getPointLightInfo( const in PointLight pointLight, const in vec3 geometryPosition, out IncidentLight light ) {
		vec3 lVector = pointLight.position - geometryPosition;
		light.direction = normalize( lVector );
		float lightDistance = length( lVector );
		light.color = pointLight.color;
		light.color *= getDistanceAttenuation( lightDistance, pointLight.distance, pointLight.decay );
		light.visible = ( light.color != vec3( 0.0 ) );
	}
#endif
#if NUM_SPOT_LIGHTS > 0
	struct SpotLight {
		vec3 position;
		vec3 direction;
		vec3 color;
		float distance;
		float decay;
		float coneCos;
		float penumbraCos;
	};
	uniform SpotLight spotLights[ NUM_SPOT_LIGHTS ];
	void getSpotLightInfo( const in SpotLight spotLight, const in vec3 geometryPosition, out IncidentLight light ) {
		vec3 lVector = spotLight.position - geometryPosition;
		light.direction = normalize( lVector );
		float angleCos = dot( light.direction, spotLight.direction );
		float spotAttenuation = getSpotAttenuation( spotLight.coneCos, spotLight.penumbraCos, angleCos );
		if ( spotAttenuation > 0.0 ) {
			float lightDistance = length( lVector );
			light.color = spotLight.color * spotAttenuation;
			light.color *= getDistanceAttenuation( lightDistance, spotLight.distance, spotLight.decay );
			light.visible = ( light.color != vec3( 0.0 ) );
		} else {
			light.color = vec3( 0.0 );
			light.visible = false;
		}
	}
#endif
#if NUM_RECT_AREA_LIGHTS > 0
	struct RectAreaLight {
		vec3 color;
		vec3 position;
		vec3 halfWidth;
		vec3 halfHeight;
	};
	uniform sampler2D ltc_1;	uniform sampler2D ltc_2;
	uniform RectAreaLight rectAreaLights[ NUM_RECT_AREA_LIGHTS ];
#endif
#if NUM_HEMI_LIGHTS > 0
	struct HemisphereLight {
		vec3 direction;
		vec3 skyColor;
		vec3 groundColor;
	};
	uniform HemisphereLight hemisphereLights[ NUM_HEMI_LIGHTS ];
	vec3 getHemisphereLightIrradiance( const in HemisphereLight hemiLight, const in vec3 normal ) {
		float dotNL = dot( normal, hemiLight.direction );
		float hemiDiffuseWeight = 0.5 * dotNL + 0.5;
		vec3 irradiance = mix( hemiLight.groundColor, hemiLight.skyColor, hemiDiffuseWeight );
		return irradiance;
	}
#endif
#include <lightprobes_pars_fragment>`,Fm=`#ifdef USE_ENVMAP
	vec3 getIBLIrradiance( const in vec3 normal ) {
		#ifdef ENVMAP_TYPE_PMREM
			vec3 worldNormal = transformNormalByInverseViewMatrix( normal, viewMatrix );
			vec4 envMapColor = textureLod( envMap, envMapRotation * worldNormal, ENVMAP_MAX_LOD );
			return PI * envMapColor.rgb * envMapIntensity;
		#else
			return vec3( 0.0 );
		#endif
	}
	vec3 getIBLRadiance( const in vec3 viewDir, const in vec3 normal, const in float roughness ) {
		#ifdef ENVMAP_TYPE_PMREM
			vec3 reflectVec = reflect( - viewDir, normal );
			reflectVec = normalize( mix( reflectVec, normal, pow4( roughness ) ) );
			reflectVec = transformDirectionByInverseViewMatrix( reflectVec, viewMatrix );
			vec4 envMapColor = textureLod( envMap, envMapRotation * reflectVec, roughnessToMip( roughness ) );
			return envMapColor.rgb * envMapIntensity;
		#else
			return vec3( 0.0 );
		#endif
	}
	#ifdef USE_RETROREFLECTION
		vec3 getIBLRetroRadiance( const in vec3 viewDir, const in vec3 normal, const in float roughness ) {
			#ifdef ENVMAP_TYPE_PMREM
				vec3 retroVec = normalize( mix( viewDir, normal, pow4( roughness ) ) );
				retroVec = transformDirectionByInverseViewMatrix( retroVec, viewMatrix );
				vec4 envMapColor = textureLod( envMap, envMapRotation * retroVec, roughnessToMip( roughness ) );
				return envMapColor.rgb * envMapIntensity;
			#else
				return vec3( 0.0 );
			#endif
		}
	#endif
	#ifdef USE_ANISOTROPY
		vec3 getIBLAnisotropyRadiance( const in vec3 viewDir, const in vec3 normal, const in float roughness, const in vec3 bitangent, const in float anisotropy ) {
			#ifdef ENVMAP_TYPE_PMREM
				vec3 bentNormal = cross( bitangent, viewDir );
				bentNormal = normalize( cross( bentNormal, bitangent ) );
				bentNormal = normalize( mix( bentNormal, normal, pow2( pow2( 1.0 - anisotropy * ( 1.0 - roughness ) ) ) ) );
				return getIBLRadiance( viewDir, bentNormal, roughness );
			#else
				return vec3( 0.0 );
			#endif
		}
		#ifdef USE_RETROREFLECTION
			vec3 getIBLAnisotropyRetroRadiance( const in vec3 viewDir, const in vec3 normal, const in float roughness, const in vec3 bitangent, const in float anisotropy ) {
				#ifdef ENVMAP_TYPE_PMREM
					vec3 bentNormal = cross( bitangent, viewDir );
					bentNormal = normalize( cross( bentNormal, bitangent ) );
					bentNormal = normalize( mix( bentNormal, normal, pow2( pow2( 1.0 - anisotropy * ( 1.0 - roughness ) ) ) ) );
					return getIBLRetroRadiance( viewDir, bentNormal, roughness );
				#else
					return vec3( 0.0 );
				#endif
			}
		#endif
	#endif
#endif`,Bm=`ToonMaterial material;
material.diffuseColor = diffuseColor.rgb;`,km=`varying vec3 vViewPosition;
struct ToonMaterial {
	vec3 diffuseColor;
};
void RE_Direct_Toon( const in IncidentLight directLight, const in vec3 geometryPosition, const in vec3 geometryNormal, const in vec3 geometryViewDir, const in vec3 geometryClearcoatNormal, const in ToonMaterial material, inout ReflectedLight reflectedLight ) {
	vec3 irradiance = getGradientIrradiance( geometryNormal, directLight.direction ) * directLight.color;
	reflectedLight.directDiffuse += irradiance * BRDF_Lambert( material.diffuseColor );
}
void RE_IndirectDiffuse_Toon( const in vec3 irradiance, const in vec3 geometryPosition, const in vec3 geometryNormal, const in vec3 geometryViewDir, const in vec3 geometryClearcoatNormal, const in ToonMaterial material, inout ReflectedLight reflectedLight ) {
	reflectedLight.indirectDiffuse += irradiance * BRDF_Lambert( material.diffuseColor );
}
#define RE_Direct				RE_Direct_Toon
#define RE_IndirectDiffuse		RE_IndirectDiffuse_Toon`,zm=`BlinnPhongMaterial material;
material.diffuseColor = diffuseColor.rgb;
material.specularColor = specular;
material.specularShininess = shininess;
material.specularStrength = specularStrength;`,Vm=`varying vec3 vViewPosition;
struct BlinnPhongMaterial {
	vec3 diffuseColor;
	vec3 specularColor;
	float specularShininess;
	float specularStrength;
};
void RE_Direct_BlinnPhong( const in IncidentLight directLight, const in vec3 geometryPosition, const in vec3 geometryNormal, const in vec3 geometryViewDir, const in vec3 geometryClearcoatNormal, const in BlinnPhongMaterial material, inout ReflectedLight reflectedLight ) {
	float dotNL = saturate( dot( geometryNormal, directLight.direction ) );
	vec3 irradiance = dotNL * directLight.color;
	reflectedLight.directDiffuse += irradiance * BRDF_Lambert( material.diffuseColor );
	reflectedLight.directSpecular += irradiance * BRDF_BlinnPhong( directLight.direction, geometryViewDir, geometryNormal, material.specularColor, material.specularShininess ) * material.specularStrength;
}
void RE_IndirectDiffuse_BlinnPhong( const in vec3 irradiance, const in vec3 geometryPosition, const in vec3 geometryNormal, const in vec3 geometryViewDir, const in vec3 geometryClearcoatNormal, const in BlinnPhongMaterial material, inout ReflectedLight reflectedLight ) {
	reflectedLight.indirectDiffuse += irradiance * BRDF_Lambert( material.diffuseColor );
}
#define RE_Direct				RE_Direct_BlinnPhong
#define RE_IndirectDiffuse		RE_IndirectDiffuse_BlinnPhong`,Hm=`PhysicalMaterial material;
material.diffuseColor = diffuseColor.rgb;
material.diffuseContribution = diffuseColor.rgb * ( 1.0 - metalnessFactor );
material.metalness = metalnessFactor;
vec3 dxy = max( abs( dFdx( nonPerturbedNormal ) ), abs( dFdy( nonPerturbedNormal ) ) );
float geometryRoughness = max( max( dxy.x, dxy.y ), dxy.z );
material.roughness = max( roughnessFactor, 0.045 );
material.roughness += geometryRoughness;
material.roughness = min( material.roughness, 1.0 );
#ifdef USE_DIFFUSE_ROUGHNESS
	float diffuseRoughnessFactor = diffuseRoughness;
	#ifdef USE_DIFFUSE_ROUGHNESSMAP
		diffuseRoughnessFactor *= texture2D( diffuseRoughnessMap, vDiffuseRoughnessMapUv ).r;
	#endif
	material.diffuseRoughness = saturate( diffuseRoughnessFactor );
#endif
#ifdef IOR
	material.ior = ior;
	#ifdef USE_SPECULAR
		float specularIntensityFactor = specularIntensity;
		vec3 specularColorFactor = specularColor;
		#ifdef USE_SPECULAR_COLORMAP
			specularColorFactor *= texture2D( specularColorMap, vSpecularColorMapUv ).rgb;
		#endif
		#ifdef USE_SPECULAR_INTENSITYMAP
			specularIntensityFactor *= texture2D( specularIntensityMap, vSpecularIntensityMapUv ).a;
		#endif
		material.specularF90 = mix( specularIntensityFactor, 1.0, metalnessFactor );
	#else
		float specularIntensityFactor = 1.0;
		vec3 specularColorFactor = vec3( 1.0 );
		material.specularF90 = 1.0;
	#endif
	material.specularColor = min( pow2( ( material.ior - 1.0 ) / ( material.ior + 1.0 ) ) * specularColorFactor, vec3( 1.0 ) ) * specularIntensityFactor;
	material.specularColorBlended = mix( material.specularColor, diffuseColor.rgb, metalnessFactor );
#else
	material.specularColor = vec3( 0.04 );
	material.specularColorBlended = mix( material.specularColor, diffuseColor.rgb, metalnessFactor );
	material.specularF90 = 1.0;
#endif
#ifdef USE_CLEARCOAT
	material.clearcoat = clearcoat;
	material.clearcoatRoughness = clearcoatRoughness;
	material.clearcoatF0 = vec3( 0.04 );
	material.clearcoatF90 = 1.0;
	#ifdef USE_CLEARCOATMAP
		material.clearcoat *= texture2D( clearcoatMap, vClearcoatMapUv ).x;
	#endif
	#ifdef USE_CLEARCOAT_ROUGHNESSMAP
		material.clearcoatRoughness *= texture2D( clearcoatRoughnessMap, vClearcoatRoughnessMapUv ).y;
	#endif
	material.clearcoat = saturate( material.clearcoat );	material.clearcoatRoughness = max( material.clearcoatRoughness, 0.045 );
	material.clearcoatRoughness += geometryRoughness;
	material.clearcoatRoughness = min( material.clearcoatRoughness, 1.0 );
#endif
#ifdef USE_DISPERSION
	material.dispersion = dispersion;
#endif
#ifdef USE_RETROREFLECTION
	material.retroreflectivity = retroreflectivity;
#endif
#ifdef USE_IRIDESCENCE
	material.iridescence = iridescence;
	material.iridescenceIOR = iridescenceIOR;
	#ifdef USE_IRIDESCENCEMAP
		material.iridescence *= texture2D( iridescenceMap, vIridescenceMapUv ).r;
	#endif
	#ifdef USE_IRIDESCENCE_THICKNESSMAP
		material.iridescenceThickness = (iridescenceThicknessMaximum - iridescenceThicknessMinimum) * texture2D( iridescenceThicknessMap, vIridescenceThicknessMapUv ).g + iridescenceThicknessMinimum;
	#else
		material.iridescenceThickness = iridescenceThicknessMaximum;
	#endif
#endif
#ifdef USE_SHEEN
	material.sheenColor = sheenColor;
	#ifdef USE_SHEEN_COLORMAP
		material.sheenColor *= texture2D( sheenColorMap, vSheenColorMapUv ).rgb;
	#endif
	material.sheenRoughness = clamp( sheenRoughness, 0.0001, 1.0 );
	#ifdef USE_SHEEN_ROUGHNESSMAP
		material.sheenRoughness *= texture2D( sheenRoughnessMap, vSheenRoughnessMapUv ).a;
	#endif
#endif
#ifdef USE_ANISOTROPY
	#ifdef USE_ANISOTROPYMAP
		mat2 anisotropyMat = mat2( anisotropyVector.x, anisotropyVector.y, - anisotropyVector.y, anisotropyVector.x );
		vec3 anisotropyPolar = texture2D( anisotropyMap, vAnisotropyMapUv ).rgb;
		vec2 anisotropyV = anisotropyMat * normalize( 2.0 * anisotropyPolar.rg - vec2( 1.0 ) ) * anisotropyPolar.b;
	#else
		vec2 anisotropyV = anisotropyVector;
	#endif
	material.anisotropy = length( anisotropyV );
	if( material.anisotropy == 0.0 ) {
		anisotropyV = vec2( 1.0, 0.0 );
	} else {
		anisotropyV /= material.anisotropy;
		material.anisotropy = saturate( material.anisotropy );
	}
	material.alphaT = mix( pow2( material.roughness ), 1.0, pow2( material.anisotropy ) );
	material.anisotropyT = tbn[ 0 ] * anisotropyV.x + tbn[ 1 ] * anisotropyV.y;
	material.anisotropyB = tbn[ 1 ] * anisotropyV.x - tbn[ 0 ] * anisotropyV.y;
#endif`,Gm=`uniform sampler2D dfgLUT;
struct PhysicalMaterial {
	vec3 diffuseColor;
	vec3 diffuseContribution;
	vec3 specularColor;
	vec3 specularColorBlended;
	float roughness;
	float metalness;
	float specularF90;
	float dispersion;
	vec2 dfg;
	vec3 multiScatteringCompensation;
	#ifdef USE_DIFFUSE_ROUGHNESS
		float diffuseRoughness;
	#endif
	#ifdef USE_RETROREFLECTION
		float retroreflectivity;
	#endif
	#ifdef USE_CLEARCOAT
		float clearcoat;
		float clearcoatRoughness;
		vec3 clearcoatF0;
		float clearcoatF90;
	#endif
	#ifdef USE_IRIDESCENCE
		float iridescence;
		float iridescenceIOR;
		float iridescenceThickness;
		vec3 iridescenceFresnel;
		vec3 iridescenceF0Dielectric;
		vec3 iridescenceF0Metallic;
	#endif
	#ifdef USE_SHEEN
		vec3 sheenColor;
		float sheenRoughness;
	#endif
	#ifdef IOR
		float ior;
	#endif
	#ifdef USE_TRANSMISSION
		float transmission;
		float transmissionAlpha;
		float thickness;
		float attenuationDistance;
		vec3 attenuationColor;
	#endif
	#ifdef USE_ANISOTROPY
		float anisotropy;
		float alphaT;
		vec3 anisotropyT;
		vec3 anisotropyB;
	#endif
};
vec3 clearcoatSpecularDirect = vec3( 0.0 );
vec3 clearcoatSpecularIndirect = vec3( 0.0 );
vec3 sheenSpecularDirect = vec3( 0.0 );
vec3 sheenSpecularIndirect = vec3(0.0 );
vec3 Schlick_to_F0( const in vec3 f, const in float f90, const in float dotVH ) {
    float x = clamp( 1.0 - dotVH, 0.0, 1.0 );
    float x2 = x * x;
    float x5 = clamp( x * x2 * x2, 0.0, 0.9999 );
    return ( f - vec3( f90 ) * x5 ) / ( 1.0 - x5 );
}
#ifdef USE_DIFFUSE_ROUGHNESS
	const float EON_EPSILON = 1e-7;
	float FON_DirectionalAlbedo( const in float mu, const in float roughness, const in float A ) {
		float muComp = 1.0 - mu;
		float gOverPi = muComp * ( 0.0571085289 + muComp * ( 0.491881867 + muComp * ( - 0.332181442 + muComp * 0.0714429953 ) ) );
		return A * ( 1.0 + roughness * gOverPi );
	}
	vec3 BRDF_EON( const in vec3 lightDir, const in vec3 viewDir, const in vec3 normal, const in vec3 diffuseColor, const in float roughness ) {
		vec3 rho = saturate( diffuseColor );
		if ( roughness <= EON_EPSILON ) return BRDF_Lambert( rho );
		float dotNL = saturate( dot( normal, lightDir ) );
		float dotNV = saturate( dot( normal, viewDir ) );
		float s = dot( lightDir, viewDir ) - dotNL * dotNV;
		float sOverT = ( s > 0.0 ) ? s / max( max( dotNL, dotNV ), EON_EPSILON ) : s;
		float A = 1.0 / ( 1.0 + ( 0.5 - 2.0 / ( 3.0 * PI ) ) * roughness );
		vec3 singleScatter = rho * RECIPROCAL_PI * A * ( 1.0 + roughness * sOverT );
		float averageAlbedo = A * ( 1.0 + ( 2.0 / 3.0 - 28.0 / ( 15.0 * PI ) ) * roughness );
		float albedoV = FON_DirectionalAlbedo( dotNV, roughness, A );
		float albedoL = FON_DirectionalAlbedo( dotNL, roughness, A );
		vec3 rhoMultiScatter = rho * rho * averageAlbedo / max( vec3( EON_EPSILON ), vec3( 1.0 ) - rho * ( 1.0 - averageAlbedo ) );
		vec3 multiScatter = rhoMultiScatter * RECIPROCAL_PI
			* max( EON_EPSILON, 1.0 - albedoV )
			* max( EON_EPSILON, 1.0 - albedoL )
			/ max( EON_EPSILON, 1.0 - averageAlbedo );
		return singleScatter + multiScatter;
	}
	vec3 EON_DirectionalAlbedo( const in vec3 diffuseColor, const in float roughness, const in float dotNV ) {
		vec3 rho = saturate( diffuseColor );
		if ( roughness <= EON_EPSILON ) return rho;
		float A = 1.0 / ( 1.0 + ( 0.5 - 2.0 / ( 3.0 * PI ) ) * roughness );
		float directionalAlbedo = FON_DirectionalAlbedo( dotNV, roughness, A );
		float averageAlbedo = A * ( 1.0 + ( 2.0 / 3.0 - 28.0 / ( 15.0 * PI ) ) * roughness );
		vec3 rhoMultiScatter = rho * rho * averageAlbedo / max( vec3( EON_EPSILON ), vec3( 1.0 ) - rho * ( 1.0 - averageAlbedo ) );
		return rho * directionalAlbedo + rhoMultiScatter * ( 1.0 - directionalAlbedo );
	}
#endif
float V_GGX_SmithCorrelated( const in float alpha, const in float dotNL, const in float dotNV ) {
	float a2 = pow2( alpha );
	float gv = dotNL * sqrt( a2 + ( 1.0 - a2 ) * pow2( dotNV ) );
	float gl = dotNV * sqrt( a2 + ( 1.0 - a2 ) * pow2( dotNL ) );
	return 0.5 / max( gv + gl, EPSILON );
}
float D_GGX( const in float alpha, const in float dotNH ) {
	float a2 = pow2( alpha );
	float denom = pow2( dotNH ) * ( a2 - 1.0 ) + 1.0;
	return RECIPROCAL_PI * a2 / pow2( denom );
}
#ifdef USE_ANISOTROPY
	float V_GGX_SmithCorrelated_Anisotropic( const in float alphaT, const in float alphaB, const in float dotTV, const in float dotBV, const in float dotTL, const in float dotBL, const in float dotNV, const in float dotNL ) {
		float gv = dotNL * length( vec3( alphaT * dotTV, alphaB * dotBV, dotNV ) );
		float gl = dotNV * length( vec3( alphaT * dotTL, alphaB * dotBL, dotNL ) );
		return 0.5 / max( gv + gl, EPSILON );
	}
	float D_GGX_Anisotropic( const in float alphaT, const in float alphaB, const in float dotNH, const in float dotTH, const in float dotBH ) {
		float a2 = alphaT * alphaB;
		highp vec3 v = vec3( alphaB * dotTH, alphaT * dotBH, a2 * dotNH );
		highp float v2 = dot( v, v );
		float w2 = a2 / v2;
		return RECIPROCAL_PI * a2 * pow2 ( w2 );
	}
#endif
#ifdef USE_CLEARCOAT
	vec3 BRDF_GGX_Clearcoat( const in vec3 lightDir, const in vec3 viewDir, const in vec3 normal, const in PhysicalMaterial material) {
		vec3 f0 = material.clearcoatF0;
		float f90 = material.clearcoatF90;
		float roughness = max( material.clearcoatRoughness, 0.045 );
		float alpha = pow2( roughness );
		vec3 halfDir = normalize( lightDir + viewDir );
		float dotNL = saturate( dot( normal, lightDir ) );
		float dotNV = saturate( dot( normal, viewDir ) );
		float dotNH = saturate( dot( normal, halfDir ) );
		float dotVH = saturate( dot( viewDir, halfDir ) );
		vec3 F = F_Schlick( f0, f90, dotVH );
		float V = V_GGX_SmithCorrelated( alpha, dotNL, dotNV );
		float D = D_GGX( alpha, dotNH );
		return F * ( V * D );
	}
#endif
vec3 BRDF_GGX( const in vec3 lightDir, const in vec3 viewDir, const in vec3 normal, const in PhysicalMaterial material ) {
	vec3 f0 = material.specularColorBlended;
	float f90 = material.specularF90;
	float roughness = max( material.roughness, 0.045 );
	float alpha = pow2( roughness );
	vec3 halfDir = normalize( lightDir + viewDir );
	float dotNL = saturate( dot( normal, lightDir ) );
	float dotNV = saturate( dot( normal, viewDir ) );
	float dotNH = saturate( dot( normal, halfDir ) );
	float dotVH = saturate( dot( viewDir, halfDir ) );
	vec3 F = F_Schlick( f0, f90, dotVH );
	#ifdef USE_IRIDESCENCE
		F = mix( F, material.iridescenceFresnel, material.iridescence );
	#endif
	#ifdef USE_ANISOTROPY
		float dotTL = dot( material.anisotropyT, lightDir );
		float dotTV = dot( material.anisotropyT, viewDir );
		float dotTH = dot( material.anisotropyT, halfDir );
		float dotBL = dot( material.anisotropyB, lightDir );
		float dotBV = dot( material.anisotropyB, viewDir );
		float dotBH = dot( material.anisotropyB, halfDir );
		float alphaT = max( material.alphaT, alpha );
		float V = V_GGX_SmithCorrelated_Anisotropic( alphaT, alpha, dotTV, dotBV, dotTL, dotBL, dotNV, dotNL );
		float D = D_GGX_Anisotropic( alphaT, alpha, dotNH, dotTH, dotBH );
	#else
		float V = V_GGX_SmithCorrelated( alpha, dotNL, dotNV );
		float D = D_GGX( alpha, dotNH );
	#endif
	return F * ( V * D );
}
vec2 LTC_Uv( const in vec3 N, const in vec3 V, const in float roughness ) {
	const float LUT_SIZE = 64.0;
	const float LUT_SCALE = ( LUT_SIZE - 1.0 ) / LUT_SIZE;
	const float LUT_BIAS = 0.5 / LUT_SIZE;
	float dotNV = saturate( dot( N, V ) );
	vec2 uv = vec2( roughness, sqrt( 1.0 - dotNV ) );
	uv = uv * LUT_SCALE + LUT_BIAS;
	return uv;
}
float LTC_ClippedSphereFormFactor( const in vec3 f ) {
	float l = length( f );
	return max( ( l * l + f.z ) / ( l + 1.0 ), 0.0 );
}
vec3 LTC_EdgeVectorFormFactor( const in vec3 v1, const in vec3 v2 ) {
	float x = dot( v1, v2 );
	float y = abs( x );
	float a = 0.8543985 + ( 0.4965155 + 0.0145206 * y ) * y;
	float b = 3.4175940 + ( 4.1616724 + y ) * y;
	float v = a / b;
	float theta_sintheta = ( x > 0.0 ) ? v : 0.5 * inversesqrt( max( 1.0 - x * x, 1e-7 ) ) - v;
	return cross( v1, v2 ) * theta_sintheta;
}
vec3 LTC_Evaluate( const in vec3 N, const in vec3 V, const in vec3 P, const in mat3 mInv, const in vec3 rectCoords[ 4 ] ) {
	vec3 v1 = rectCoords[ 1 ] - rectCoords[ 0 ];
	vec3 v2 = rectCoords[ 3 ] - rectCoords[ 0 ];
	vec3 lightNormal = cross( v1, v2 );
	if( dot( lightNormal, P - rectCoords[ 0 ] ) < 0.0 ) return vec3( 0.0 );
	vec3 T1, T2;
	T1 = normalize( V - N * dot( V, N ) );
	T2 = - cross( N, T1 );
	mat3 mat = mInv * transpose( mat3( T1, T2, N ) );
	vec3 coords[ 4 ];
	coords[ 0 ] = mat * ( rectCoords[ 0 ] - P );
	coords[ 1 ] = mat * ( rectCoords[ 1 ] - P );
	coords[ 2 ] = mat * ( rectCoords[ 2 ] - P );
	coords[ 3 ] = mat * ( rectCoords[ 3 ] - P );
	coords[ 0 ] = normalize( coords[ 0 ] );
	coords[ 1 ] = normalize( coords[ 1 ] );
	coords[ 2 ] = normalize( coords[ 2 ] );
	coords[ 3 ] = normalize( coords[ 3 ] );
	vec3 vectorFormFactor = vec3( 0.0 );
	vectorFormFactor += LTC_EdgeVectorFormFactor( coords[ 0 ], coords[ 1 ] );
	vectorFormFactor += LTC_EdgeVectorFormFactor( coords[ 1 ], coords[ 2 ] );
	vectorFormFactor += LTC_EdgeVectorFormFactor( coords[ 2 ], coords[ 3 ] );
	vectorFormFactor += LTC_EdgeVectorFormFactor( coords[ 3 ], coords[ 0 ] );
	float result = LTC_ClippedSphereFormFactor( vectorFormFactor );
	return vec3( result );
}
#if defined( USE_SHEEN )
float D_Charlie( float roughness, float dotNH ) {
	float alpha = pow2( roughness );
	float invAlpha = 1.0 / alpha;
	float cos2h = dotNH * dotNH;
	float sin2h = max( 1.0 - cos2h, 0.0078125 );
	return ( 2.0 + invAlpha ) * pow( sin2h, invAlpha * 0.5 ) / ( 2.0 * PI );
}
float V_Neubelt( float dotNV, float dotNL ) {
	return saturate( 1.0 / ( 4.0 * ( dotNL + dotNV - dotNL * dotNV ) ) );
}
vec3 BRDF_Sheen( const in vec3 lightDir, const in vec3 viewDir, const in vec3 normal, vec3 sheenColor, const in float sheenRoughness ) {
	vec3 halfDir = normalize( lightDir + viewDir );
	float dotNL = saturate( dot( normal, lightDir ) );
	float dotNV = saturate( dot( normal, viewDir ) );
	float dotNH = saturate( dot( normal, halfDir ) );
	float D = D_Charlie( sheenRoughness, dotNH );
	float V = V_Neubelt( dotNV, dotNL );
	return sheenColor * ( D * V );
}
#endif
float IBLSheenBRDF( const in vec3 normal, const in vec3 viewDir, const in float roughness ) {
	float dotNV = saturate( dot( normal, viewDir ) );
	float r2 = roughness * roughness;
	float rInv = 1.0 / ( roughness + 0.1 );
	float a = -1.9362 + 1.0678 * roughness + 0.4573 * r2 - 0.8469 * rInv;
	float b = -0.6014 + 0.5538 * roughness - 0.4670 * r2 - 0.1255 * rInv;
	float DG = exp( a * dotNV + b );
	return saturate( DG );
}
vec3 EnvironmentBRDF( const in vec3 normal, const in vec3 viewDir, const in vec3 specularColor, const in float specularF90, const in float roughness ) {
	float dotNV = saturate( dot( normal, viewDir ) );
	vec2 fab = texture2D( dfgLUT, vec2( roughness, dotNV ) ).rg;
	return specularColor * fab.x + specularF90 * fab.y;
}
#ifdef USE_IRIDESCENCE
void computeMultiscatteringIridescence( const in vec2 fab, const in vec3 specularColor, const in float specularF90, const in float iridescence, const in vec3 iridescenceF0, inout vec3 singleScatter, inout vec3 multiScatter ) {
#else
void computeMultiscattering( const in vec2 fab, const in vec3 specularColor, const in float specularF90, inout vec3 singleScatter, inout vec3 multiScatter ) {
#endif
	#ifdef USE_IRIDESCENCE
		vec3 Fr = mix( specularColor, iridescenceF0, iridescence );
	#else
		vec3 Fr = specularColor;
	#endif
	vec3 FssEss = Fr * fab.x + specularF90 * fab.y;
	float Ess = fab.x + fab.y;
	float Ems = 1.0 - Ess;
	vec3 Favg = Fr + ( 1.0 - Fr ) * 0.047619;	vec3 Fms = FssEss * Favg / ( 1.0 - Ems * Favg );
	singleScatter += FssEss;
	multiScatter += Fms * Ems;
}
#if NUM_RECT_AREA_LIGHTS > 0
	void RE_Direct_RectArea_Physical( const in RectAreaLight rectAreaLight, const in vec3 geometryPosition, const in vec3 geometryNormal, const in vec3 geometryViewDir, const in vec3 geometryClearcoatNormal, const in PhysicalMaterial material, inout ReflectedLight reflectedLight ) {
		vec3 normal = geometryNormal;
		vec3 viewDir = geometryViewDir;
		vec3 position = geometryPosition;
		vec3 lightPos = rectAreaLight.position;
		vec3 halfWidth = rectAreaLight.halfWidth;
		vec3 halfHeight = rectAreaLight.halfHeight;
		vec3 lightColor = rectAreaLight.color;
		float roughness = material.roughness;
		vec3 rectCoords[ 4 ];
		rectCoords[ 0 ] = lightPos + halfWidth - halfHeight;		rectCoords[ 1 ] = lightPos - halfWidth - halfHeight;
		rectCoords[ 2 ] = lightPos - halfWidth + halfHeight;
		rectCoords[ 3 ] = lightPos + halfWidth + halfHeight;
		vec2 uv = LTC_Uv( normal, viewDir, roughness );
		vec4 t1 = texture2D( ltc_1, uv );
		vec4 t2 = texture2D( ltc_2, uv );
		mat3 mInv = mat3(
			vec3( t1.x, 0, t1.y ),
			vec3(    0, 1,    0 ),
			vec3( t1.z, 0, t1.w )
		);
		vec3 fresnel = ( material.specularColorBlended * t2.x + ( material.specularF90 - material.specularColorBlended ) * t2.y );
		reflectedLight.directSpecular += lightColor * fresnel * LTC_Evaluate( normal, viewDir, position, mInv, rectCoords );
		reflectedLight.directDiffuse += lightColor * material.diffuseContribution * LTC_Evaluate( normal, viewDir, position, mat3( 1.0 ), rectCoords );
		#ifdef USE_CLEARCOAT
			vec3 Ncc = geometryClearcoatNormal;
			vec2 uvClearcoat = LTC_Uv( Ncc, viewDir, material.clearcoatRoughness );
			vec4 t1Clearcoat = texture2D( ltc_1, uvClearcoat );
			vec4 t2Clearcoat = texture2D( ltc_2, uvClearcoat );
			mat3 mInvClearcoat = mat3(
				vec3( t1Clearcoat.x, 0, t1Clearcoat.y ),
				vec3(             0, 1,             0 ),
				vec3( t1Clearcoat.z, 0, t1Clearcoat.w )
			);
			vec3 fresnelClearcoat = material.clearcoatF0 * t2Clearcoat.x + ( material.clearcoatF90 - material.clearcoatF0 ) * t2Clearcoat.y;
			clearcoatSpecularDirect += lightColor * fresnelClearcoat * LTC_Evaluate( Ncc, viewDir, position, mInvClearcoat, rectCoords );
		#endif
	}
#endif
void RE_Direct_Physical( const in IncidentLight directLight, const in vec3 geometryPosition, const in vec3 geometryNormal, const in vec3 geometryViewDir, const in vec3 geometryClearcoatNormal, const in PhysicalMaterial material, inout ReflectedLight reflectedLight ) {
	float dotNL = saturate( dot( geometryNormal, directLight.direction ) );
	vec3 irradiance = dotNL * directLight.color;
	#ifdef USE_CLEARCOAT
		float dotNLcc = saturate( dot( geometryClearcoatNormal, directLight.direction ) );
		vec3 ccIrradiance = dotNLcc * directLight.color;
		clearcoatSpecularDirect += ccIrradiance * BRDF_GGX_Clearcoat( directLight.direction, geometryViewDir, geometryClearcoatNormal, material );
	#endif
	#ifdef USE_SHEEN
 
 		sheenSpecularDirect += irradiance * BRDF_Sheen( directLight.direction, geometryViewDir, geometryNormal, material.sheenColor, material.sheenRoughness );
 
 		float sheenAlbedoV = IBLSheenBRDF( geometryNormal, geometryViewDir, material.sheenRoughness );
 		float sheenAlbedoL = IBLSheenBRDF( geometryNormal, directLight.direction, material.sheenRoughness );
 
 		float sheenEnergyComp = 1.0 - max3( material.sheenColor ) * max( sheenAlbedoV, sheenAlbedoL );
 
 		irradiance *= sheenEnergyComp;
 
 	#endif
	vec3 specularBRDF = BRDF_GGX( directLight.direction, geometryViewDir, geometryNormal, material );
	#ifdef USE_RETROREFLECTION
		vec3 retroViewDir = reflect( - geometryViewDir, geometryNormal );
		vec3 retroSpecularBRDF = BRDF_GGX( directLight.direction, retroViewDir, geometryNormal, material );
		specularBRDF = mix( specularBRDF, retroSpecularBRDF, saturate( material.retroreflectivity ) );
	#endif
	reflectedLight.directSpecular += irradiance * specularBRDF * material.multiScatteringCompensation;
	vec3 halfDir = normalize( directLight.direction + geometryViewDir );
	float dotVH = saturate( dot( geometryViewDir, halfDir ) );
	vec3 F = F_Schlick( material.specularColor, material.specularF90, dotVH );
	#ifdef USE_RETROREFLECTION
		vec3 retroHalfDir = normalize( directLight.direction + retroViewDir );
		float dotRetroVH = saturate( dot( retroViewDir, retroHalfDir ) );
		vec3 retroF = F_Schlick( material.specularColor, material.specularF90, dotRetroVH );
		F = mix( F, retroF, saturate( material.retroreflectivity ) );
	#endif
	#ifdef USE_DIFFUSE_ROUGHNESS
		vec3 diffuseBRDF = BRDF_EON( directLight.direction, geometryViewDir, geometryNormal, material.diffuseColor, material.diffuseRoughness ) * ( 1.0 - material.metalness );
	#else
		vec3 diffuseBRDF = BRDF_Lambert( material.diffuseContribution );
	#endif
	reflectedLight.directDiffuse += irradiance * diffuseBRDF * ( 1.0 - F );
}
void RE_IndirectDiffuse_Physical( const in vec3 irradiance, const in vec3 geometryPosition, const in vec3 geometryNormal, const in vec3 geometryViewDir, const in vec3 geometryClearcoatNormal, const in PhysicalMaterial material, inout ReflectedLight reflectedLight ) {
	vec3 singleScattering = vec3( 0.0 );
	vec3 multiScattering = vec3( 0.0 );
	#ifdef USE_IRIDESCENCE
		computeMultiscatteringIridescence( material.dfg, material.specularColor, material.specularF90, material.iridescence, material.iridescenceF0Dielectric, singleScattering, multiScattering );
	#else
		computeMultiscattering( material.dfg, material.specularColor, material.specularF90, singleScattering, multiScattering );
	#endif
	#ifdef USE_DIFFUSE_ROUGHNESS
		float dotNV = saturate( dot( geometryNormal, geometryViewDir ) );
		vec3 diffuseAlbedo = EON_DirectionalAlbedo( material.diffuseColor, material.diffuseRoughness, dotNV ) * ( 1.0 - material.metalness );
		vec3 diffuse = irradiance * RECIPROCAL_PI * diffuseAlbedo * ( 1.0 - singleScattering - multiScattering );
	#else
		vec3 diffuse = irradiance * BRDF_Lambert( material.diffuseContribution ) * ( 1.0 - singleScattering - multiScattering );
	#endif
	#ifdef USE_SHEEN
		float sheenAlbedo = IBLSheenBRDF( geometryNormal, geometryViewDir, material.sheenRoughness );
		sheenSpecularIndirect += irradiance * material.sheenColor * sheenAlbedo * RECIPROCAL_PI;
		float sheenEnergyComp = 1.0 - max3( material.sheenColor ) * sheenAlbedo;
		diffuse *= sheenEnergyComp;
	#endif
	reflectedLight.indirectDiffuse += diffuse;
}
void RE_IndirectSpecular_Physical( const in vec3 radiance, const in vec3 irradiance, const in vec3 clearcoatRadiance, const in vec3 geometryPosition, const in vec3 geometryNormal, const in vec3 geometryViewDir, const in vec3 geometryClearcoatNormal, const in PhysicalMaterial material, inout ReflectedLight reflectedLight) {
	#ifdef USE_CLEARCOAT
		clearcoatSpecularIndirect += clearcoatRadiance * EnvironmentBRDF( geometryClearcoatNormal, geometryViewDir, material.clearcoatF0, material.clearcoatF90, material.clearcoatRoughness );
	#endif
	#ifdef USE_SHEEN
		sheenSpecularIndirect += irradiance * material.sheenColor * IBLSheenBRDF( geometryNormal, geometryViewDir, material.sheenRoughness ) * RECIPROCAL_PI;
 	#endif
	vec3 singleScatteringDielectric = vec3( 0.0 );
	vec3 multiScatteringDielectric = vec3( 0.0 );
	vec3 singleScatteringMetallic = vec3( 0.0 );
	vec3 multiScatteringMetallic = vec3( 0.0 );
	#ifdef USE_IRIDESCENCE
		computeMultiscatteringIridescence( material.dfg, material.specularColor, material.specularF90, material.iridescence, material.iridescenceF0Dielectric, singleScatteringDielectric, multiScatteringDielectric );
		computeMultiscatteringIridescence( material.dfg, material.diffuseColor, material.specularF90, material.iridescence, material.iridescenceF0Metallic, singleScatteringMetallic, multiScatteringMetallic );
	#else
		computeMultiscattering( material.dfg, material.specularColor, material.specularF90, singleScatteringDielectric, multiScatteringDielectric );
		computeMultiscattering( material.dfg, material.diffuseColor, material.specularF90, singleScatteringMetallic, multiScatteringMetallic );
	#endif
	vec3 singleScattering = mix( singleScatteringDielectric, singleScatteringMetallic, material.metalness );
	vec3 multiScattering = mix( multiScatteringDielectric, multiScatteringMetallic, material.metalness );
	vec3 totalScatteringDielectric = singleScatteringDielectric + multiScatteringDielectric;
	#ifdef USE_DIFFUSE_ROUGHNESS
		float dotNV = saturate( dot( geometryNormal, geometryViewDir ) );
		vec3 diffuse = EON_DirectionalAlbedo( material.diffuseColor, material.diffuseRoughness, dotNV ) * ( 1.0 - material.metalness ) * ( 1.0 - totalScatteringDielectric );
	#else
		vec3 diffuse = material.diffuseContribution * ( 1.0 - totalScatteringDielectric );
	#endif
	vec3 cosineWeightedIrradiance = irradiance * RECIPROCAL_PI;
	vec3 indirectSpecular = radiance * singleScattering;
	indirectSpecular += multiScattering * cosineWeightedIrradiance;
	vec3 indirectDiffuse = diffuse * cosineWeightedIrradiance;
	#ifdef USE_SHEEN
		float sheenAlbedo = IBLSheenBRDF( geometryNormal, geometryViewDir, material.sheenRoughness );
		float sheenEnergyComp = 1.0 - max3( material.sheenColor ) * sheenAlbedo;
		indirectSpecular *= sheenEnergyComp;
		indirectDiffuse *= sheenEnergyComp;
	#endif
	reflectedLight.indirectSpecular += indirectSpecular;
	reflectedLight.indirectDiffuse += indirectDiffuse;
}
#define RE_Direct				RE_Direct_Physical
#define RE_Direct_RectArea		RE_Direct_RectArea_Physical
#define RE_IndirectDiffuse		RE_IndirectDiffuse_Physical
#define RE_IndirectSpecular		RE_IndirectSpecular_Physical
float computeSpecularOcclusion( const in float dotNV, const in float ambientOcclusion, const in float roughness ) {
	return saturate( pow( dotNV + ambientOcclusion, exp2( - 16.0 * roughness - 1.0 ) ) - 1.0 + ambientOcclusion );
}`,Wm=`
vec3 geometryPosition = - vViewPosition;
vec3 geometryNormal = normal;
vec3 geometryViewDir = ( isOrthographic ) ? vec3( 0, 0, 1 ) : normalize( vViewPosition );
vec3 geometryClearcoatNormal = vec3( 0.0 );
#ifdef USE_CLEARCOAT
	geometryClearcoatNormal = clearcoatNormal;
#endif
#ifdef USE_IRIDESCENCE
	float dotNVi = saturate( dot( normal, geometryViewDir ) );
	if ( material.iridescenceThickness == 0.0 ) {
		material.iridescence = 0.0;
	} else {
		material.iridescence = saturate( material.iridescence );
	}
	if ( material.iridescence > 0.0 ) {
		vec3 iridescenceFresnelDielectric = evalIridescence( 1.0, material.iridescenceIOR, dotNVi, material.iridescenceThickness, material.specularColor );
		vec3 iridescenceFresnelMetallic = evalIridescence( 1.0, material.iridescenceIOR, dotNVi, material.iridescenceThickness, material.diffuseColor );
		material.iridescenceFresnel = mix( iridescenceFresnelDielectric, iridescenceFresnelMetallic, material.metalness );
		material.iridescenceF0Dielectric = Schlick_to_F0( iridescenceFresnelDielectric, 1.0, dotNVi );
		material.iridescenceF0Metallic = Schlick_to_F0( iridescenceFresnelMetallic, 1.0, dotNVi );
	}
#endif
#ifdef STANDARD
	float dotNVms = saturate( dot( geometryNormal, geometryViewDir ) );
	material.dfg = texture2D( dfgLUT, vec2( material.roughness, dotNVms ) ).rg;
	#if ( NUM_SUN_LIGHTS > 0 || NUM_DIR_LIGHTS > 0 || NUM_POINT_LIGHTS > 0 || NUM_SPOT_LIGHTS > 0 )
		float EssMs = material.dfg.x + material.dfg.y;
		material.multiScatteringCompensation = 1.0 + material.specularColorBlended * ( 1.0 / EssMs - 1.0 );
	#endif
#endif
IncidentLight directLight;
#if ( NUM_POINT_LIGHTS > 0 ) && defined( RE_Direct )
	PointLight pointLight;
	#if defined( USE_SHADOWMAP ) && NUM_POINT_LIGHT_SHADOWS > 0
	PointLightShadow pointLightShadow;
	#endif
	#pragma unroll_loop_start
	for ( int i = 0; i < NUM_POINT_LIGHTS; i ++ ) {
		pointLight = pointLights[ i ];
		getPointLightInfo( pointLight, geometryPosition, directLight );
		#if defined( USE_SHADOWMAP ) && ( UNROLLED_LOOP_INDEX < NUM_POINT_LIGHT_SHADOWS ) && ( defined( SHADOWMAP_TYPE_PCF ) || defined( SHADOWMAP_TYPE_BASIC ) )
		pointLightShadow = pointLightShadows[ i ];
		directLight.color *= ( directLight.visible && receiveShadow ) ? getPointShadow( pointShadowMap[ i ], pointLightShadow.shadowMapSize, pointLightShadow.shadowIntensity, pointLightShadow.shadowBias, pointLightShadow.shadowRadius, vPointShadowCoord[ i ], pointLightShadow.shadowCameraNear, pointLightShadow.shadowCameraFar ) : 1.0;
		#endif
		RE_Direct( directLight, geometryPosition, geometryNormal, geometryViewDir, geometryClearcoatNormal, material, reflectedLight );
	}
	#pragma unroll_loop_end
#endif
#if ( NUM_SPOT_LIGHTS > 0 ) && defined( RE_Direct )
	SpotLight spotLight;
	vec4 spotColor;
	vec3 spotLightCoord;
	bool inSpotLightMap;
	#if defined( USE_SHADOWMAP ) && NUM_SPOT_LIGHT_SHADOWS > 0
	SpotLightShadow spotLightShadow;
	#endif
	#pragma unroll_loop_start
	for ( int i = 0; i < NUM_SPOT_LIGHTS; i ++ ) {
		spotLight = spotLights[ i ];
		getSpotLightInfo( spotLight, geometryPosition, directLight );
		#if ( UNROLLED_LOOP_INDEX < NUM_SPOT_LIGHT_SHADOWS_WITH_MAPS )
		#define SPOT_LIGHT_MAP_INDEX UNROLLED_LOOP_INDEX
		#elif ( UNROLLED_LOOP_INDEX < NUM_SPOT_LIGHT_SHADOWS )
		#define SPOT_LIGHT_MAP_INDEX NUM_SPOT_LIGHT_MAPS
		#else
		#define SPOT_LIGHT_MAP_INDEX ( UNROLLED_LOOP_INDEX - NUM_SPOT_LIGHT_SHADOWS + NUM_SPOT_LIGHT_SHADOWS_WITH_MAPS )
		#endif
		#if ( SPOT_LIGHT_MAP_INDEX < NUM_SPOT_LIGHT_MAPS )
			spotLightCoord = vSpotLightCoord[ i ].xyz / vSpotLightCoord[ i ].w;
			inSpotLightMap = all( lessThan( abs( spotLightCoord * 2. - 1. ), vec3( 1.0 ) ) );
			spotColor = texture2D( spotLightMap[ SPOT_LIGHT_MAP_INDEX ], spotLightCoord.xy );
			directLight.color = inSpotLightMap ? directLight.color * spotColor.rgb : directLight.color;
		#endif
		#undef SPOT_LIGHT_MAP_INDEX
		#if defined( USE_SHADOWMAP ) && ( UNROLLED_LOOP_INDEX < NUM_SPOT_LIGHT_SHADOWS )
		spotLightShadow = spotLightShadows[ i ];
		directLight.color *= ( directLight.visible && receiveShadow ) ? getShadow( spotShadowMap[ i ], spotLightShadow.shadowMapSize, spotLightShadow.shadowIntensity, spotLightShadow.shadowBias, spotLightShadow.shadowRadius, vSpotLightCoord[ i ] ) : 1.0;
		#endif
		RE_Direct( directLight, geometryPosition, geometryNormal, geometryViewDir, geometryClearcoatNormal, material, reflectedLight );
	}
	#pragma unroll_loop_end
#endif
#if ( NUM_SUN_LIGHTS > 0 ) && defined( RE_Direct )
	SunLight sunLight;
	#if defined( USE_SHADOWMAP ) && NUM_SUN_LIGHT_SHADOWS > 0
	SunLightShadow sunLightShadow;
	#endif
	#pragma unroll_loop_start
	for ( int i = 0; i < NUM_SUN_LIGHTS; i ++ ) {
		sunLight = sunLights[ i ];
		getSunLightInfo( sunLight, directLight );
		#if defined( USE_SHADOWMAP ) && ( UNROLLED_LOOP_INDEX < NUM_SUN_LIGHT_SHADOWS )
		sunLightShadow = sunLightShadows[ i ];
		directLight.color *= ( directLight.visible && receiveShadow ) ? getSunShadow( sunShadowMap[ i ], sunLightShadow, UNROLLED_LOOP_INDEX ) : 1.0;
		#endif
		RE_Direct( directLight, geometryPosition, geometryNormal, geometryViewDir, geometryClearcoatNormal, material, reflectedLight );
	}
	#pragma unroll_loop_end
#endif
#if ( NUM_DIR_LIGHTS > 0 ) && defined( RE_Direct )
	DirectionalLight directionalLight;
	#if defined( USE_SHADOWMAP ) && NUM_DIR_LIGHT_SHADOWS > 0
	DirectionalLightShadow directionalLightShadow;
	#endif
	#pragma unroll_loop_start
	for ( int i = 0; i < NUM_DIR_LIGHTS; i ++ ) {
		directionalLight = directionalLights[ i ];
		getDirectionalLightInfo( directionalLight, directLight );
		#if defined( USE_SHADOWMAP ) && ( UNROLLED_LOOP_INDEX < NUM_DIR_LIGHT_SHADOWS )
		directionalLightShadow = directionalLightShadows[ i ];
		directLight.color *= ( directLight.visible && receiveShadow ) ? getShadow( directionalShadowMap[ i ], directionalLightShadow.shadowMapSize, directionalLightShadow.shadowIntensity, directionalLightShadow.shadowBias, directionalLightShadow.shadowRadius, vDirectionalShadowCoord[ i ] ) : 1.0;
		#endif
		RE_Direct( directLight, geometryPosition, geometryNormal, geometryViewDir, geometryClearcoatNormal, material, reflectedLight );
	}
	#pragma unroll_loop_end
#endif
#if ( NUM_RECT_AREA_LIGHTS > 0 ) && defined( RE_Direct_RectArea )
	RectAreaLight rectAreaLight;
	#pragma unroll_loop_start
	for ( int i = 0; i < NUM_RECT_AREA_LIGHTS; i ++ ) {
		rectAreaLight = rectAreaLights[ i ];
		RE_Direct_RectArea( rectAreaLight, geometryPosition, geometryNormal, geometryViewDir, geometryClearcoatNormal, material, reflectedLight );
	}
	#pragma unroll_loop_end
#endif
#if defined( RE_IndirectDiffuse )
	vec3 iblIrradiance = vec3( 0.0 );
	vec3 irradiance = getAmbientLightIrradiance( ambientLightColor );
	#if defined( USE_LIGHT_PROBES )
		irradiance += getLightProbeIrradiance( lightProbe, geometryNormal );
	#endif
	#if ( NUM_HEMI_LIGHTS > 0 )
		#pragma unroll_loop_start
		for ( int i = 0; i < NUM_HEMI_LIGHTS; i ++ ) {
			irradiance += getHemisphereLightIrradiance( hemisphereLights[ i ], geometryNormal );
		}
		#pragma unroll_loop_end
	#endif
	#if NUM_LIGHT_PROBE_GRIDS > 0
		vec3 probeWorldPos = ( ( vec4( geometryPosition, 1.0 ) - viewMatrix[ 3 ] ) * viewMatrix ).xyz;
		vec3 probeWorldNormal = transformNormalByInverseViewMatrix( geometryNormal, viewMatrix );
		int probeGrid = - 1;
		#pragma unroll_loop_start
		for ( int i = 0; i < NUM_LIGHT_PROBE_GRIDS; i ++ ) {
			if ( isInsideLightProbeGrid( probeWorldPos, probeWorldNormal, probesMin[ i ], probesMax[ i ], probesResolution[ i ] ) ) probeGrid = UNROLLED_LOOP_INDEX;
		}
		#pragma unroll_loop_end
		#pragma unroll_loop_start
		for ( int i = 0; i < NUM_LIGHT_PROBE_GRIDS; i ++ ) {
			if ( probeGrid == UNROLLED_LOOP_INDEX ) irradiance += getLightProbeGridIrradiance( probesSH[ i ], probesMin[ i ], probesMax[ i ], probesResolution[ i ], probeWorldPos, probeWorldNormal );
		}
		#pragma unroll_loop_end
	#endif
#endif
#if defined( RE_IndirectSpecular )
	vec3 radiance = vec3( 0.0 );
	vec3 clearcoatRadiance = vec3( 0.0 );
#endif`,Xm=`#if defined( RE_IndirectDiffuse )
	#ifdef USE_LIGHTMAP
		vec4 lightMapTexel = texture2D( lightMap, vLightMapUv );
		vec3 lightMapIrradiance = lightMapTexel.rgb * lightMapIntensity;
		irradiance += lightMapIrradiance;
	#endif
	#if defined( USE_ENVMAP ) && defined( ENVMAP_TYPE_PMREM )
		#if defined( STANDARD ) || defined( LAMBERT ) || defined( PHONG )
			iblIrradiance += getIBLIrradiance( geometryNormal );
		#endif
	#endif
#endif
#if defined( USE_ENVMAP ) && defined( RE_IndirectSpecular )
	#ifdef USE_ANISOTROPY
		vec3 iblRadiance = getIBLAnisotropyRadiance( geometryViewDir, geometryNormal, material.roughness, material.anisotropyB, material.anisotropy );
	#else
		vec3 iblRadiance = getIBLRadiance( geometryViewDir, geometryNormal, material.roughness );
	#endif
	#ifdef USE_RETROREFLECTION
		#ifdef USE_ANISOTROPY
			vec3 retroIBLRadiance = getIBLAnisotropyRetroRadiance( geometryViewDir, geometryNormal, material.roughness, material.anisotropyB, material.anisotropy );
		#else
			vec3 retroIBLRadiance = getIBLRetroRadiance( geometryViewDir, geometryNormal, material.roughness );
		#endif
		iblRadiance = mix( iblRadiance, retroIBLRadiance, saturate( material.retroreflectivity ) );
	#endif
	radiance += iblRadiance;
	#ifdef USE_CLEARCOAT
		clearcoatRadiance += getIBLRadiance( geometryViewDir, geometryClearcoatNormal, material.clearcoatRoughness );
	#endif
#endif`,qm=`#if defined( RE_IndirectDiffuse )
	#if defined( LAMBERT ) || defined( PHONG )
		irradiance += iblIrradiance;
	#endif
	RE_IndirectDiffuse( irradiance, geometryPosition, geometryNormal, geometryViewDir, geometryClearcoatNormal, material, reflectedLight );
#endif
#if defined( RE_IndirectSpecular )
	RE_IndirectSpecular( radiance, iblIrradiance, clearcoatRadiance, geometryPosition, geometryNormal, geometryViewDir, geometryClearcoatNormal, material, reflectedLight );
#endif`,Ym=`#if NUM_LIGHT_PROBE_GRIDS > 0
uniform highp sampler3D probesSH[ NUM_LIGHT_PROBE_GRIDS ];
uniform vec3 probesMin[ NUM_LIGHT_PROBE_GRIDS ];
uniform vec3 probesMax[ NUM_LIGHT_PROBE_GRIDS ];
uniform vec3 probesResolution[ NUM_LIGHT_PROBE_GRIDS ];
bool isInsideLightProbeGrid( vec3 worldPos, vec3 worldNormal, vec3 probesMin, vec3 probesMax, vec3 probesResolution ) {
	vec3 spacing = ( probesMax - probesMin ) / probesResolution;
	vec3 samplePos = worldPos + worldNormal * spacing * 0.5;
	vec3 margin = spacing * 0.01;
	return all( greaterThanEqual( samplePos, probesMin - margin ) ) && all( lessThanEqual( samplePos, probesMax + margin ) );
}
vec3 getLightProbeGridIrradiance( highp sampler3D probesSH, vec3 probesMin, vec3 probesMax, vec3 probesResolution, vec3 worldPos, vec3 worldNormal ) {
	vec3 res = probesResolution;
	vec3 gridRange = probesMax - probesMin;
	vec3 probeSpacing = gridRange / res;
	vec3 samplePos = worldPos + worldNormal * probeSpacing * 0.5;
	vec3 uvw = clamp( ( samplePos - probesMin ) / gridRange, 0.5 / res, 1.0 - 0.5 / res );
	float nz          = res.z;
	float paddedSlices = nz + 2.0;
	float atlasDepth  = 7.0 * paddedSlices;
	float uvZBase     = uvw.z * nz + 1.0;
	vec4 s0 = texture( probesSH, vec3( uvw.xy, ( uvZBase                       ) / atlasDepth ) );
	vec4 s1 = texture( probesSH, vec3( uvw.xy, ( uvZBase +       paddedSlices   ) / atlasDepth ) );
	vec4 s2 = texture( probesSH, vec3( uvw.xy, ( uvZBase + 2.0 * paddedSlices   ) / atlasDepth ) );
	vec4 s3 = texture( probesSH, vec3( uvw.xy, ( uvZBase + 3.0 * paddedSlices   ) / atlasDepth ) );
	vec4 s4 = texture( probesSH, vec3( uvw.xy, ( uvZBase + 4.0 * paddedSlices   ) / atlasDepth ) );
	vec4 s5 = texture( probesSH, vec3( uvw.xy, ( uvZBase + 5.0 * paddedSlices   ) / atlasDepth ) );
	vec4 s6 = texture( probesSH, vec3( uvw.xy, ( uvZBase + 6.0 * paddedSlices   ) / atlasDepth ) );
	vec3 c0 = s0.xyz;
	vec3 c1 = vec3( s0.w, s1.xy );
	vec3 c2 = vec3( s1.zw, s2.x );
	vec3 c3 = s2.yzw;
	vec3 c4 = s3.xyz;
	vec3 c5 = vec3( s3.w, s4.xy );
	vec3 c6 = vec3( s4.zw, s5.x );
	vec3 c7 = s5.yzw;
	vec3 c8 = s6.xyz;
	float x = worldNormal.x, y = worldNormal.y, z = worldNormal.z;
	vec3 result = c0 * 0.886227;
	result += c1 * 2.0 * 0.511664 * y;
	result += c2 * 2.0 * 0.511664 * z;
	result += c3 * 2.0 * 0.511664 * x;
	result += c4 * 2.0 * 0.429043 * x * y;
	result += c5 * 2.0 * 0.429043 * y * z;
	result += c6 * ( 0.743125 * z * z - 0.247708 );
	result += c7 * 2.0 * 0.429043 * x * z;
	result += c8 * 0.429043 * ( x * x - y * y );
	return max( result, vec3( 0.0 ) );
}
#endif`,Zm=`#if defined( USE_LOGARITHMIC_DEPTH_BUFFER )
	gl_FragDepth = vIsPerspective == 0.0 ? gl_FragCoord.z : log2( vFragDepth ) * logDepthBufFC * 0.5;
#endif`,$m=`#if defined( USE_LOGARITHMIC_DEPTH_BUFFER )
	uniform float logDepthBufFC;
	varying float vFragDepth;
	varying float vIsPerspective;
#endif`,Jm=`#ifdef USE_LOGARITHMIC_DEPTH_BUFFER
	varying float vFragDepth;
	varying float vIsPerspective;
#endif`,Km=`#ifdef USE_LOGARITHMIC_DEPTH_BUFFER
	vFragDepth = 1.0 + gl_Position.w;
	vIsPerspective = float( isPerspectiveMatrix( projectionMatrix ) );
#endif`,jm=`#ifdef USE_MAP
	vec4 sampledDiffuseColor = texture2D( map, vMapUv );
	#ifdef DECODE_VIDEO_TEXTURE
		sampledDiffuseColor = sRGBTransferEOTF( sampledDiffuseColor );
	#endif
	diffuseColor *= sampledDiffuseColor;
#endif`,Qm=`#ifdef USE_MAP
	uniform sampler2D map;
#endif`,eg=`#if defined( USE_MAP ) || defined( USE_ALPHAMAP )
	#if defined( USE_POINTS_UV )
		vec2 uv = vUv;
	#else
		vec2 uv = ( uvTransform * vec3( gl_PointCoord.x, 1.0 - gl_PointCoord.y, 1 ) ).xy;
	#endif
#endif
#ifdef USE_MAP
	diffuseColor *= texture2D( map, uv );
#endif
#ifdef USE_ALPHAMAP
	diffuseColor.a *= texture2D( alphaMap, uv ).g;
#endif`,tg=`#if defined( USE_POINTS_UV )
	varying vec2 vUv;
#else
	#if defined( USE_MAP ) || defined( USE_ALPHAMAP )
		uniform mat3 uvTransform;
	#endif
#endif
#ifdef USE_MAP
	uniform sampler2D map;
#endif
#ifdef USE_ALPHAMAP
	uniform sampler2D alphaMap;
#endif`,ng=`float metalnessFactor = metalness;
#ifdef USE_METALNESSMAP
	vec4 texelMetalness = texture2D( metalnessMap, vMetalnessMapUv );
	metalnessFactor *= texelMetalness.b;
#endif`,ig=`#ifdef USE_METALNESSMAP
	uniform sampler2D metalnessMap;
#endif`,sg=`#ifdef USE_INSTANCING_MORPH
	float morphTargetInfluences[ MORPHTARGETS_COUNT ];
	float morphTargetBaseInfluence = texelFetch( morphTexture, ivec2( 0, gl_InstanceID ), 0 ).r;
	for ( int i = 0; i < MORPHTARGETS_COUNT; i ++ ) {
		morphTargetInfluences[i] =  texelFetch( morphTexture, ivec2( i + 1, gl_InstanceID ), 0 ).r;
	}
#endif`,rg=`#if defined( USE_MORPHCOLORS )
	#if defined( USE_COLOR_ALPHA )
		vColor *= morphTargetBaseInfluence;
	#elif defined( USE_COLOR )
		vColor.rgb *= morphTargetBaseInfluence;
	#endif
	for ( int i = 0; i < MORPHTARGETS_COUNT; i ++ ) {
		#if defined( USE_COLOR_ALPHA )
			if ( morphTargetInfluences[ i ] != 0.0 ) vColor += getMorph( gl_VertexID, i, 2 ) * morphTargetInfluences[ i ];
		#elif defined( USE_COLOR )
			if ( morphTargetInfluences[ i ] != 0.0 ) vColor.rgb += getMorph( gl_VertexID, i, 2 ).rgb * morphTargetInfluences[ i ];
		#endif
	}
#endif`,og=`#ifdef USE_MORPHNORMALS
	objectNormal *= morphTargetBaseInfluence;
	for ( int i = 0; i < MORPHTARGETS_COUNT; i ++ ) {
		if ( morphTargetInfluences[ i ] != 0.0 ) objectNormal += getMorph( gl_VertexID, i, 1 ).xyz * morphTargetInfluences[ i ];
	}
#endif`,ag=`#ifdef USE_MORPHTARGETS
	#ifndef USE_INSTANCING_MORPH
		uniform float morphTargetBaseInfluence;
		uniform float morphTargetInfluences[ MORPHTARGETS_COUNT ];
	#endif
	uniform sampler2DArray morphTargetsTexture;
	uniform ivec2 morphTargetsTextureSize;
	vec4 getMorph( const in int vertexIndex, const in int morphTargetIndex, const in int offset ) {
		int texelIndex = vertexIndex * MORPHTARGETS_TEXTURE_STRIDE + offset;
		int y = texelIndex / morphTargetsTextureSize.x;
		int x = texelIndex - y * morphTargetsTextureSize.x;
		ivec3 morphUV = ivec3( x, y, morphTargetIndex );
		return texelFetch( morphTargetsTexture, morphUV, 0 );
	}
#endif`,lg=`#ifdef USE_MORPHTARGETS
	transformed *= morphTargetBaseInfluence;
	for ( int i = 0; i < MORPHTARGETS_COUNT; i ++ ) {
		if ( morphTargetInfluences[ i ] != 0.0 ) transformed += getMorph( gl_VertexID, i, 0 ).xyz * morphTargetInfluences[ i ];
	}
#endif`,cg=`float faceDirection = gl_FrontFacing ? 1.0 : - 1.0;
#ifdef FLAT_SHADED
	vec3 fdx = dFdx( vViewPosition );
	vec3 fdy = dFdy( vViewPosition );
	vec3 normal = normalize( cross( fdx, fdy ) );
#else
	vec3 normal = normalize( vNormal );
	#ifdef DOUBLE_SIDED
		normal *= faceDirection;
	#endif
#endif
#if defined( USE_NORMALMAP_TANGENTSPACE ) || defined( USE_CLEARCOAT_NORMALMAP ) || defined( USE_ANISOTROPY )
	#ifdef USE_TANGENT
		mat3 tbn = mat3( normalize( vTangent ), normalize( vBitangent ), normal );
	#else
		mat3 tbn = getTangentFrame( - vViewPosition, normal,
		#if defined( USE_NORMALMAP )
			vNormalMapUv
		#elif defined( USE_CLEARCOAT_NORMALMAP )
			vClearcoatNormalMapUv
		#else
			vUv
		#endif
		);
	#endif
	#ifdef DOUBLE_SIDED
		tbn[0] *= faceDirection;
		tbn[1] *= faceDirection;
	#endif
#endif
#ifdef USE_CLEARCOAT_NORMALMAP
	#ifdef USE_TANGENT
		mat3 tbn2 = mat3( normalize( vTangent ), normalize( vBitangent ), normal );
	#else
		mat3 tbn2 = getTangentFrame( - vViewPosition, normal, vClearcoatNormalMapUv );
	#endif
	#ifdef DOUBLE_SIDED
		tbn2[0] *= faceDirection;
		tbn2[1] *= faceDirection;
	#endif
#endif
vec3 nonPerturbedNormal = normal;`,ug=`#ifdef USE_NORMALMAP_OBJECTSPACE
	normal = texture2D( normalMap, vNormalMapUv ).xyz * 2.0 - 1.0;
	#ifdef FLIP_SIDED
		normal = - normal;
	#endif
	#ifdef DOUBLE_SIDED
		normal = normal * faceDirection;
	#endif
	normal = normalize( normalMatrix * normal );
#elif defined( USE_NORMALMAP_TANGENTSPACE )
	vec3 mapN = texture2D( normalMap, vNormalMapUv ).xyz * 2.0 - 1.0;
	#if defined( USE_PACKED_NORMALMAP )
		mapN = vec3( mapN.xy, sqrt( saturate( 1.0 - dot( mapN.xy, mapN.xy ) ) ) );
	#endif
	mapN.xy *= normalScale;
	normal = normalize( tbn * mapN );
#elif defined( USE_BUMPMAP )
	normal = perturbNormalArb( - vViewPosition, normal, dHdxy_fwd(), faceDirection );
#endif`,hg=`#ifndef FLAT_SHADED
	varying vec3 vNormal;
	#ifdef USE_TANGENT
		varying vec3 vTangent;
		varying vec3 vBitangent;
	#endif
#endif`,fg=`#ifndef FLAT_SHADED
	varying vec3 vNormal;
	#ifdef USE_TANGENT
		varying vec3 vTangent;
		varying vec3 vBitangent;
	#endif
#endif`,dg=`#ifndef FLAT_SHADED
	vNormal = normalize( transformedNormal );
	#ifdef USE_TANGENT
		vTangent = normalize( transformedTangent );
		vBitangent = normalize( cross( vNormal, vTangent ) * tangent.w );
		#ifdef FLIP_SIDED
			vBitangent = - vBitangent;
		#endif
	#endif
#endif`,pg=`#ifdef USE_NORMALMAP
	uniform sampler2D normalMap;
	uniform vec2 normalScale;
#endif
#ifdef USE_NORMALMAP_OBJECTSPACE
	uniform mat3 normalMatrix;
#endif
#if ! defined ( USE_TANGENT ) && ( defined ( USE_NORMALMAP_TANGENTSPACE ) || defined ( USE_CLEARCOAT_NORMALMAP ) || defined( USE_ANISOTROPY ) )
	mat3 getTangentFrame( vec3 eye_pos, vec3 surf_norm, vec2 uv ) {
		vec3 q0 = dFdx( eye_pos.xyz );
		vec3 q1 = dFdy( eye_pos.xyz );
		vec2 st0 = dFdx( uv.st );
		vec2 st1 = dFdy( uv.st );
		vec3 N = surf_norm;
		vec3 q1perp = cross( q1, N );
		vec3 q0perp = cross( N, q0 );
		vec3 T = q1perp * st0.x + q0perp * st1.x;
		vec3 B = q1perp * st0.y + q0perp * st1.y;
		float det = max( dot( T, T ), dot( B, B ) );
		float scale = ( det == 0.0 ) ? 0.0 : inversesqrt( det );
		return mat3( T * scale, B * scale, N );
	}
#endif`,mg=`#ifdef USE_CLEARCOAT
	vec3 clearcoatNormal = nonPerturbedNormal;
#endif`,gg=`#ifdef USE_CLEARCOAT_NORMALMAP
	vec3 clearcoatMapN = texture2D( clearcoatNormalMap, vClearcoatNormalMapUv ).xyz * 2.0 - 1.0;
	clearcoatMapN.xy *= clearcoatNormalScale;
	clearcoatNormal = normalize( tbn2 * clearcoatMapN );
#endif`,_g=`#ifdef USE_CLEARCOATMAP
	uniform sampler2D clearcoatMap;
#endif
#ifdef USE_CLEARCOAT_NORMALMAP
	uniform sampler2D clearcoatNormalMap;
	uniform vec2 clearcoatNormalScale;
#endif
#ifdef USE_CLEARCOAT_ROUGHNESSMAP
	uniform sampler2D clearcoatRoughnessMap;
#endif`,xg=`#ifdef USE_IRIDESCENCEMAP
	uniform sampler2D iridescenceMap;
#endif
#ifdef USE_IRIDESCENCE_THICKNESSMAP
	uniform sampler2D iridescenceThicknessMap;
#endif`,yg=`#ifdef OPAQUE
diffuseColor.a = 1.0;
#endif
#ifdef USE_TRANSMISSION
diffuseColor.a *= material.transmissionAlpha;
#endif
gl_FragColor = vec4( outgoingLight, diffuseColor.a );`,vg=`vec3 packNormalToRGB( const in vec3 normal ) {
	return normalize( normal ) * 0.5 + 0.5;
}
vec3 unpackRGBToNormal( const in vec3 rgb ) {
	return 2.0 * rgb.xyz - 1.0;
}
const float PackUpscale = 256. / 255.;const float UnpackDownscale = 255. / 256.;const float ShiftRight8 = 1. / 256.;
const float Inv255 = 1. / 255.;
const vec4 PackFactors = vec4( 1.0, 256.0, 256.0 * 256.0, 256.0 * 256.0 * 256.0 );
const vec2 UnpackFactors2 = vec2( UnpackDownscale, 1.0 / PackFactors.g );
const vec3 UnpackFactors3 = vec3( UnpackDownscale / PackFactors.rg, 1.0 / PackFactors.b );
const vec4 UnpackFactors4 = vec4( UnpackDownscale / PackFactors.rgb, 1.0 / PackFactors.a );
vec4 packDepthToRGBA( const in float v ) {
	if( v <= 0.0 )
		return vec4( 0., 0., 0., 0. );
	if( v >= 1.0 )
		return vec4( 1., 1., 1., 1. );
	float vuf;
	float af = modf( v * PackFactors.a, vuf );
	float bf = modf( vuf * ShiftRight8, vuf );
	float gf = modf( vuf * ShiftRight8, vuf );
	return vec4( vuf * Inv255, gf * PackUpscale, bf * PackUpscale, af );
}
vec3 packDepthToRGB( const in float v ) {
	if( v <= 0.0 )
		return vec3( 0., 0., 0. );
	if( v >= 1.0 )
		return vec3( 1., 1., 1. );
	float vuf;
	float bf = modf( v * PackFactors.b, vuf );
	float gf = modf( vuf * ShiftRight8, vuf );
	return vec3( vuf * Inv255, gf * PackUpscale, bf );
}
vec2 packDepthToRG( const in float v ) {
	if( v <= 0.0 )
		return vec2( 0., 0. );
	if( v >= 1.0 )
		return vec2( 1., 1. );
	float vuf;
	float gf = modf( v * 256., vuf );
	return vec2( vuf * Inv255, gf );
}
float unpackRGBAToDepth( const in vec4 v ) {
	return dot( v, UnpackFactors4 );
}
float unpackRGBToDepth( const in vec3 v ) {
	return dot( v, UnpackFactors3 );
}
float unpackRGToDepth( const in vec2 v ) {
	return v.r * UnpackFactors2.r + v.g * UnpackFactors2.g;
}
vec4 pack2HalfToRGBA( const in vec2 v ) {
	vec4 r = vec4( v.x, fract( v.x * 255.0 ), v.y, fract( v.y * 255.0 ) );
	return vec4( r.x - r.y / 255.0, r.y, r.z - r.w / 255.0, r.w );
}
vec2 unpackRGBATo2Half( const in vec4 v ) {
	return vec2( v.x + ( v.y / 255.0 ), v.z + ( v.w / 255.0 ) );
}
float viewZToOrthographicDepth( const in float viewZ, const in float near, const in float far ) {
	return ( viewZ + near ) / ( near - far );
}
float orthographicDepthToViewZ( const in float depth, const in float near, const in float far ) {
	#ifdef USE_REVERSED_DEPTH_BUFFER
	
		return depth * ( far - near ) - far;
	#else
		return depth * ( near - far ) - near;
	#endif
}
float viewZToPerspectiveDepth( const in float viewZ, const in float near, const in float far ) {
	return ( ( near + viewZ ) * far ) / ( ( far - near ) * viewZ );
}
float perspectiveDepthToViewZ( const in float depth, const in float near, const in float far ) {
	
	#ifdef USE_REVERSED_DEPTH_BUFFER
		return ( near * far ) / ( ( near - far ) * depth - near );
	#else
		return ( near * far ) / ( ( far - near ) * depth - far );
	#endif
}`,Sg=`#ifdef PREMULTIPLIED_ALPHA
	gl_FragColor.rgb *= gl_FragColor.a;
#endif`,Mg=`vec4 mvPosition = vec4( transformed, 1.0 );
#ifdef USE_BATCHING
	mvPosition = batchingMatrix * mvPosition;
#endif
#ifdef USE_INSTANCING
	mvPosition = instanceMatrix * mvPosition;
#endif
mvPosition = modelViewMatrix * mvPosition;
gl_Position = projectionMatrix * mvPosition;`,bg=`#ifdef DITHERING
	gl_FragColor.rgb = dithering( gl_FragColor.rgb );
#endif`,Tg=`#ifdef DITHERING
	vec3 dithering( vec3 color ) {
		float grid_position = rand( gl_FragCoord.xy );
		vec3 dither_shift_RGB = vec3( 0.25 / 255.0, -0.25 / 255.0, 0.25 / 255.0 );
		dither_shift_RGB = mix( 2.0 * dither_shift_RGB, -2.0 * dither_shift_RGB, grid_position );
		return color + dither_shift_RGB;
	}
#endif`,Eg=`float roughnessFactor = roughness;
#ifdef USE_ROUGHNESSMAP
	vec4 texelRoughness = texture2D( roughnessMap, vRoughnessMapUv );
	roughnessFactor *= texelRoughness.g;
#endif`,wg=`#ifdef USE_ROUGHNESSMAP
	uniform sampler2D roughnessMap;
#endif`,Ag=`#if NUM_SPOT_LIGHT_COORDS > 0
	varying vec4 vSpotLightCoord[ NUM_SPOT_LIGHT_COORDS ];
#endif
#if NUM_SPOT_LIGHT_MAPS > 0
	uniform sampler2D spotLightMap[ NUM_SPOT_LIGHT_MAPS ];
#endif
#ifdef USE_SHADOWMAP
	#if NUM_SUN_LIGHT_SHADOWS > 0
		#define SUN_LIGHT_CASCADES 2
		#if defined( SHADOWMAP_TYPE_PCF )
			uniform sampler2DShadow sunShadowMap[ NUM_SUN_LIGHT_SHADOWS ];
		#else
			uniform sampler2D sunShadowMap[ NUM_SUN_LIGHT_SHADOWS ];
		#endif
		uniform mat4 sunShadowMatrix[ NUM_SUN_LIGHT_SHADOWS * SUN_LIGHT_CASCADES ];
		uniform vec4 sunShadowCascade[ NUM_SUN_LIGHT_SHADOWS * SUN_LIGHT_CASCADES ];
		varying vec4 vSunShadowWorldPosition;
		varying vec3 vSunShadowWorldNormal;
		struct SunLightShadow {
			float shadowIntensity;
			float shadowBias;
			float shadowNormalBias;
			float shadowRadius;
			vec2 shadowMapSize;
		};
		uniform SunLightShadow sunLightShadows[ NUM_SUN_LIGHT_SHADOWS ];
	#endif
	#if NUM_DIR_LIGHT_SHADOWS > 0
		#if defined( SHADOWMAP_TYPE_PCF )
			uniform sampler2DShadow directionalShadowMap[ NUM_DIR_LIGHT_SHADOWS ];
		#else
			uniform sampler2D directionalShadowMap[ NUM_DIR_LIGHT_SHADOWS ];
		#endif
		varying vec4 vDirectionalShadowCoord[ NUM_DIR_LIGHT_SHADOWS ];
		struct DirectionalLightShadow {
			float shadowIntensity;
			float shadowBias;
			float shadowNormalBias;
			float shadowRadius;
			vec2 shadowMapSize;
		};
		uniform DirectionalLightShadow directionalLightShadows[ NUM_DIR_LIGHT_SHADOWS ];
	#endif
	#if NUM_SPOT_LIGHT_SHADOWS > 0
		#if defined( SHADOWMAP_TYPE_PCF )
			uniform sampler2DShadow spotShadowMap[ NUM_SPOT_LIGHT_SHADOWS ];
		#else
			uniform sampler2D spotShadowMap[ NUM_SPOT_LIGHT_SHADOWS ];
		#endif
		struct SpotLightShadow {
			float shadowIntensity;
			float shadowBias;
			float shadowNormalBias;
			float shadowRadius;
			vec2 shadowMapSize;
		};
		uniform SpotLightShadow spotLightShadows[ NUM_SPOT_LIGHT_SHADOWS ];
	#endif
	#if NUM_POINT_LIGHT_SHADOWS > 0
		#if defined( SHADOWMAP_TYPE_PCF )
			uniform samplerCubeShadow pointShadowMap[ NUM_POINT_LIGHT_SHADOWS ];
		#elif defined( SHADOWMAP_TYPE_BASIC )
			uniform samplerCube pointShadowMap[ NUM_POINT_LIGHT_SHADOWS ];
		#endif
		varying vec4 vPointShadowCoord[ NUM_POINT_LIGHT_SHADOWS ];
		struct PointLightShadow {
			float shadowIntensity;
			float shadowBias;
			float shadowNormalBias;
			float shadowRadius;
			vec2 shadowMapSize;
			float shadowCameraNear;
			float shadowCameraFar;
		};
		uniform PointLightShadow pointLightShadows[ NUM_POINT_LIGHT_SHADOWS ];
	#endif
	#if defined( SHADOWMAP_TYPE_PCF )
		float interleavedGradientNoise( vec2 position ) {
			return fract( 52.9829189 * fract( dot( position, vec2( 0.06711056, 0.00583715 ) ) ) );
		}
		vec2 vogelDiskSample( int sampleIndex, int samplesCount, float phi ) {
			const float goldenAngle = 2.399963229728653;
			float r = sqrt( ( float( sampleIndex ) + 0.5 ) / float( samplesCount ) );
			float theta = float( sampleIndex ) * goldenAngle + phi;
			return vec2( cos( theta ), sin( theta ) ) * r;
		}
	#endif
	#if defined( SHADOWMAP_TYPE_PCF )
		float getShadow( sampler2DShadow shadowMap, vec2 shadowMapSize, float shadowIntensity, float shadowBias, float shadowRadius, vec4 shadowCoord ) {
			float shadow = 1.0;
			shadowCoord.xyz /= shadowCoord.w;
			#ifdef USE_REVERSED_DEPTH_BUFFER
				shadowCoord.z -= shadowBias;
			#else
				shadowCoord.z += shadowBias;
			#endif
			bool inFrustum = shadowCoord.x >= 0.0 && shadowCoord.x <= 1.0 && shadowCoord.y >= 0.0 && shadowCoord.y <= 1.0;
			bool frustumTest = inFrustum && shadowCoord.z <= 1.0;
			if ( frustumTest ) {
				vec2 texelSize = vec2( 1.0 ) / shadowMapSize;
				vec2 radius = shadowRadius * texelSize;
				float phi = interleavedGradientNoise( gl_FragCoord.xy ) * PI2;
				shadow = (
					texture( shadowMap, vec3( shadowCoord.xy + vogelDiskSample( 0, 5, phi ) * radius, shadowCoord.z ) ) +
					texture( shadowMap, vec3( shadowCoord.xy + vogelDiskSample( 1, 5, phi ) * radius, shadowCoord.z ) ) +
					texture( shadowMap, vec3( shadowCoord.xy + vogelDiskSample( 2, 5, phi ) * radius, shadowCoord.z ) ) +
					texture( shadowMap, vec3( shadowCoord.xy + vogelDiskSample( 3, 5, phi ) * radius, shadowCoord.z ) ) +
					texture( shadowMap, vec3( shadowCoord.xy + vogelDiskSample( 4, 5, phi ) * radius, shadowCoord.z ) )
				) * 0.2;
			}
			return mix( 1.0, shadow, shadowIntensity );
		}
	#elif defined( SHADOWMAP_TYPE_VSM )
		float getShadow( sampler2D shadowMap, vec2 shadowMapSize, float shadowIntensity, float shadowBias, float shadowRadius, vec4 shadowCoord ) {
			float shadow = 1.0;
			shadowCoord.xyz /= shadowCoord.w;
			#ifdef USE_REVERSED_DEPTH_BUFFER
				shadowCoord.z -= shadowBias;
			#else
				shadowCoord.z += shadowBias;
			#endif
			bool inFrustum = shadowCoord.x >= 0.0 && shadowCoord.x <= 1.0 && shadowCoord.y >= 0.0 && shadowCoord.y <= 1.0;
			bool frustumTest = inFrustum && shadowCoord.z <= 1.0;
			if ( frustumTest ) {
				vec2 distribution = texture2D( shadowMap, shadowCoord.xy ).rg;
				float mean = distribution.x;
				float variance = distribution.y * distribution.y;
				#ifdef USE_REVERSED_DEPTH_BUFFER
					float hard_shadow = step( mean, shadowCoord.z );
				#else
					float hard_shadow = step( shadowCoord.z, mean );
				#endif
				
				if ( hard_shadow == 1.0 ) {
					shadow = 1.0;
				} else {
					variance = max( variance, 0.0000001 );
					float d = shadowCoord.z - mean;
					float p_max = variance / ( variance + d * d );
					p_max = clamp( ( p_max - 0.3 ) / 0.65, 0.0, 1.0 );
					shadow = max( hard_shadow, p_max );
				}
			}
			return mix( 1.0, shadow, shadowIntensity );
		}
	#else
		float getShadow( sampler2D shadowMap, vec2 shadowMapSize, float shadowIntensity, float shadowBias, float shadowRadius, vec4 shadowCoord ) {
			float shadow = 1.0;
			shadowCoord.xyz /= shadowCoord.w;
			#ifdef USE_REVERSED_DEPTH_BUFFER
				shadowCoord.z -= shadowBias;
			#else
				shadowCoord.z += shadowBias;
			#endif
			bool inFrustum = shadowCoord.x >= 0.0 && shadowCoord.x <= 1.0 && shadowCoord.y >= 0.0 && shadowCoord.y <= 1.0;
			bool frustumTest = inFrustum && shadowCoord.z <= 1.0;
			if ( frustumTest ) {
				float depth = texture2D( shadowMap, shadowCoord.xy ).r;
				#ifdef USE_REVERSED_DEPTH_BUFFER
					shadow = step( depth, shadowCoord.z );
				#else
					shadow = step( shadowCoord.z, depth );
				#endif
			}
			return mix( 1.0, shadow, shadowIntensity );
		}
	#endif
	#if NUM_SUN_LIGHT_SHADOWS > 0
		float getSunShadow(
			#if defined( SHADOWMAP_TYPE_PCF )
				sampler2DShadow shadowMap,
			#else
				sampler2D shadowMap,
			#endif
			SunLightShadow sunLightShadow,
			int shadowIndex
		) {
			vec4 shadowWorldPosition = vec4( vSunShadowWorldPosition.xyz + vSunShadowWorldNormal * sunLightShadow.shadowNormalBias, 1.0 );
			float viewDepth = vSunShadowWorldPosition.w;
			int cascadeOffset = shadowIndex * SUN_LIGHT_CASCADES;
			float shadow = 1.0;
			for ( int i = SUN_LIGHT_CASCADES - 1; i >= 0; i -- ) {
				vec4 cascade = sunShadowCascade[ cascadeOffset + i ];
				if ( viewDepth >= cascade.x && viewDepth < cascade.y ) {
					float cascadeShadow = getShadow(
						shadowMap,
						sunLightShadow.shadowMapSize,
						sunLightShadow.shadowIntensity,
						sunLightShadow.shadowBias,
						sunLightShadow.shadowRadius,
						sunShadowMatrix[ cascadeOffset + i ] * shadowWorldPosition
					);
					shadow = mix( cascadeShadow, shadow, smoothstep( cascade.z, cascade.y, viewDepth ) );
				}
			}
			return shadow;
		}
	#endif
	#if NUM_POINT_LIGHT_SHADOWS > 0
	#if defined( SHADOWMAP_TYPE_PCF )
	float getPointShadow( samplerCubeShadow shadowMap, vec2 shadowMapSize, float shadowIntensity, float shadowBias, float shadowRadius, vec4 shadowCoord, float shadowCameraNear, float shadowCameraFar ) {
		float shadow = 1.0;
		vec3 lightToPosition = shadowCoord.xyz;
		vec3 bd3D = normalize( lightToPosition );
		vec3 absVec = abs( lightToPosition );
		float viewSpaceZ = max( max( absVec.x, absVec.y ), absVec.z );
		if ( viewSpaceZ - shadowCameraFar <= 0.0 && viewSpaceZ - shadowCameraNear >= 0.0 ) {
			float lightDistance = length( lightToPosition );
			float depthRange = shadowCameraFar - shadowCameraNear;
			#ifdef USE_REVERSED_DEPTH_BUFFER
				float depthA = - shadowCameraNear / depthRange - shadowBias;
				float depthB = shadowCameraNear * shadowCameraFar / ( depthRange * lightDistance );
			#else
				float depthA = shadowCameraFar / depthRange + shadowBias;
				float depthB = - shadowCameraNear * shadowCameraFar / ( depthRange * lightDistance );
			#endif
			float texelSize = shadowRadius / shadowMapSize.x;
			vec3 absDir = abs( bd3D );
			vec3 tangent = absDir.x > absDir.z ? vec3( 0.0, 1.0, 0.0 ) : vec3( 1.0, 0.0, 0.0 );
			tangent = normalize( cross( bd3D, tangent ) );
			vec3 bitangent = cross( bd3D, tangent );
			float phi = interleavedGradientNoise( gl_FragCoord.xy ) * PI2;
			shadow = 0.0;
			for ( int i = 0; i < 5; i ++ ) {
				vec2 offset = vogelDiskSample( i, 5, phi );
				vec3 direction = bd3D + ( tangent * offset.x + bitangent * offset.y ) * texelSize;
				vec3 absDirection = abs( direction );
				float dp = depthA + depthB / max( max( absDirection.x, absDirection.y ), absDirection.z );
				shadow += texture( shadowMap, vec4( direction, dp ) );
			}
			shadow *= 0.2;
		}
		return mix( 1.0, shadow, shadowIntensity );
	}
	#elif defined( SHADOWMAP_TYPE_BASIC )
	float getPointShadow( samplerCube shadowMap, vec2 shadowMapSize, float shadowIntensity, float shadowBias, float shadowRadius, vec4 shadowCoord, float shadowCameraNear, float shadowCameraFar ) {
		float shadow = 1.0;
		vec3 lightToPosition = shadowCoord.xyz;
		vec3 absVec = abs( lightToPosition );
		float viewSpaceZ = max( max( absVec.x, absVec.y ), absVec.z );
		if ( viewSpaceZ - shadowCameraFar <= 0.0 && viewSpaceZ - shadowCameraNear >= 0.0 ) {
			float dp = ( shadowCameraFar * ( viewSpaceZ - shadowCameraNear ) ) / ( viewSpaceZ * ( shadowCameraFar - shadowCameraNear ) );
			dp += shadowBias;
			vec3 bd3D = normalize( lightToPosition );
			float depth = textureCube( shadowMap, bd3D ).r;
			#ifdef USE_REVERSED_DEPTH_BUFFER
				depth = 1.0 - depth;
			#endif
			shadow = step( dp, depth );
		}
		return mix( 1.0, shadow, shadowIntensity );
	}
	#endif
	#endif
#endif`,Rg=`#if NUM_SPOT_LIGHT_COORDS > 0
	uniform mat4 spotLightMatrix[ NUM_SPOT_LIGHT_COORDS ];
	varying vec4 vSpotLightCoord[ NUM_SPOT_LIGHT_COORDS ];
#endif
#ifdef USE_SHADOWMAP
	#if NUM_SUN_LIGHT_SHADOWS > 0
		varying vec4 vSunShadowWorldPosition;
		varying vec3 vSunShadowWorldNormal;
	#endif
	#if NUM_DIR_LIGHT_SHADOWS > 0
		uniform mat4 directionalShadowMatrix[ NUM_DIR_LIGHT_SHADOWS ];
		varying vec4 vDirectionalShadowCoord[ NUM_DIR_LIGHT_SHADOWS ];
		struct DirectionalLightShadow {
			float shadowIntensity;
			float shadowBias;
			float shadowNormalBias;
			float shadowRadius;
			vec2 shadowMapSize;
		};
		uniform DirectionalLightShadow directionalLightShadows[ NUM_DIR_LIGHT_SHADOWS ];
	#endif
	#if NUM_SPOT_LIGHT_SHADOWS > 0
		struct SpotLightShadow {
			float shadowIntensity;
			float shadowBias;
			float shadowNormalBias;
			float shadowRadius;
			vec2 shadowMapSize;
		};
		uniform SpotLightShadow spotLightShadows[ NUM_SPOT_LIGHT_SHADOWS ];
	#endif
	#if NUM_POINT_LIGHT_SHADOWS > 0
		uniform mat4 pointShadowMatrix[ NUM_POINT_LIGHT_SHADOWS ];
		varying vec4 vPointShadowCoord[ NUM_POINT_LIGHT_SHADOWS ];
		struct PointLightShadow {
			float shadowIntensity;
			float shadowBias;
			float shadowNormalBias;
			float shadowRadius;
			vec2 shadowMapSize;
			float shadowCameraNear;
			float shadowCameraFar;
		};
		uniform PointLightShadow pointLightShadows[ NUM_POINT_LIGHT_SHADOWS ];
	#endif
#endif`,Cg=`#if ( defined( USE_SHADOWMAP ) && ( NUM_DIR_LIGHT_SHADOWS > 0 || NUM_SUN_LIGHT_SHADOWS > 0 || NUM_POINT_LIGHT_SHADOWS > 0 ) ) || ( NUM_SPOT_LIGHT_COORDS > 0 )
	#ifdef HAS_NORMAL
		vec3 shadowWorldNormal = transformNormalByInverseViewMatrix( transformedNormal, viewMatrix );
	#else
		vec3 shadowWorldNormal = vec3( 0.0 );
	#endif
	vec4 shadowWorldPosition;
#endif
#if defined( USE_SHADOWMAP )
	#if NUM_SUN_LIGHT_SHADOWS > 0
		vSunShadowWorldPosition = vec4( worldPosition.xyz, - mvPosition.z );
		vSunShadowWorldNormal = shadowWorldNormal;
	#endif
	#if NUM_DIR_LIGHT_SHADOWS > 0
		#pragma unroll_loop_start
		for ( int i = 0; i < NUM_DIR_LIGHT_SHADOWS; i ++ ) {
			shadowWorldPosition = worldPosition + vec4( shadowWorldNormal * directionalLightShadows[ i ].shadowNormalBias, 0 );
			vDirectionalShadowCoord[ i ] = directionalShadowMatrix[ i ] * shadowWorldPosition;
		}
		#pragma unroll_loop_end
	#endif
	#if NUM_POINT_LIGHT_SHADOWS > 0
		#pragma unroll_loop_start
		for ( int i = 0; i < NUM_POINT_LIGHT_SHADOWS; i ++ ) {
			shadowWorldPosition = worldPosition + vec4( shadowWorldNormal * pointLightShadows[ i ].shadowNormalBias, 0 );
			vPointShadowCoord[ i ] = pointShadowMatrix[ i ] * shadowWorldPosition;
		}
		#pragma unroll_loop_end
	#endif
#endif
#if NUM_SPOT_LIGHT_COORDS > 0
	#pragma unroll_loop_start
	for ( int i = 0; i < NUM_SPOT_LIGHT_COORDS; i ++ ) {
		shadowWorldPosition = worldPosition;
		#if ( defined( USE_SHADOWMAP ) && UNROLLED_LOOP_INDEX < NUM_SPOT_LIGHT_SHADOWS )
			shadowWorldPosition.xyz += shadowWorldNormal * spotLightShadows[ i ].shadowNormalBias;
		#endif
		vSpotLightCoord[ i ] = spotLightMatrix[ i ] * shadowWorldPosition;
	}
	#pragma unroll_loop_end
#endif`,Pg=`float getShadowMask() {
	float shadow = 1.0;
	#ifdef USE_SHADOWMAP
	#if NUM_SUN_LIGHT_SHADOWS > 0
	SunLightShadow sunLight;
	#pragma unroll_loop_start
	for ( int i = 0; i < NUM_SUN_LIGHT_SHADOWS; i ++ ) {
		sunLight = sunLightShadows[ i ];
		shadow *= receiveShadow ? getSunShadow( sunShadowMap[ i ], sunLight, UNROLLED_LOOP_INDEX ) : 1.0;
	}
	#pragma unroll_loop_end
	#endif
	#if NUM_DIR_LIGHT_SHADOWS > 0
	DirectionalLightShadow directionalLight;
	#pragma unroll_loop_start
	for ( int i = 0; i < NUM_DIR_LIGHT_SHADOWS; i ++ ) {
		directionalLight = directionalLightShadows[ i ];
		shadow *= receiveShadow ? getShadow( directionalShadowMap[ i ], directionalLight.shadowMapSize, directionalLight.shadowIntensity, directionalLight.shadowBias, directionalLight.shadowRadius, vDirectionalShadowCoord[ i ] ) : 1.0;
	}
	#pragma unroll_loop_end
	#endif
	#if NUM_SPOT_LIGHT_SHADOWS > 0
	SpotLightShadow spotLight;
	#pragma unroll_loop_start
	for ( int i = 0; i < NUM_SPOT_LIGHT_SHADOWS; i ++ ) {
		spotLight = spotLightShadows[ i ];
		shadow *= receiveShadow ? getShadow( spotShadowMap[ i ], spotLight.shadowMapSize, spotLight.shadowIntensity, spotLight.shadowBias, spotLight.shadowRadius, vSpotLightCoord[ i ] ) : 1.0;
	}
	#pragma unroll_loop_end
	#endif
	#if NUM_POINT_LIGHT_SHADOWS > 0 && ( defined( SHADOWMAP_TYPE_PCF ) || defined( SHADOWMAP_TYPE_BASIC ) )
	PointLightShadow pointLight;
	#pragma unroll_loop_start
	for ( int i = 0; i < NUM_POINT_LIGHT_SHADOWS; i ++ ) {
		pointLight = pointLightShadows[ i ];
		shadow *= receiveShadow ? getPointShadow( pointShadowMap[ i ], pointLight.shadowMapSize, pointLight.shadowIntensity, pointLight.shadowBias, pointLight.shadowRadius, vPointShadowCoord[ i ], pointLight.shadowCameraNear, pointLight.shadowCameraFar ) : 1.0;
	}
	#pragma unroll_loop_end
	#endif
	#endif
	return shadow;
}`,Ig=`#ifdef USE_SKINNING
	mat4 boneMatX = getBoneMatrix( skinIndex.x );
	mat4 boneMatY = getBoneMatrix( skinIndex.y );
	mat4 boneMatZ = getBoneMatrix( skinIndex.z );
	mat4 boneMatW = getBoneMatrix( skinIndex.w );
#endif`,Ng=`#ifdef USE_SKINNING
	uniform mat4 bindMatrix;
	uniform mat4 bindMatrixInverse;
	uniform highp sampler2D boneTexture;
	mat4 getBoneMatrix( const in float i ) {
		int size = textureSize( boneTexture, 0 ).x;
		int j = int( i ) * 4;
		int x = j % size;
		int y = j / size;
		vec4 v1 = texelFetch( boneTexture, ivec2( x, y ), 0 );
		vec4 v2 = texelFetch( boneTexture, ivec2( x + 1, y ), 0 );
		vec4 v3 = texelFetch( boneTexture, ivec2( x + 2, y ), 0 );
		vec4 v4 = texelFetch( boneTexture, ivec2( x + 3, y ), 0 );
		return mat4( v1, v2, v3, v4 );
	}
#endif`,Lg=`#ifdef USE_SKINNING
	vec4 skinVertex = bindMatrix * vec4( transformed, 1.0 );
	vec4 skinned = vec4( 0.0 );
	skinned += boneMatX * skinVertex * skinWeight.x;
	skinned += boneMatY * skinVertex * skinWeight.y;
	skinned += boneMatZ * skinVertex * skinWeight.z;
	skinned += boneMatW * skinVertex * skinWeight.w;
	transformed = ( bindMatrixInverse * skinned ).xyz;
#endif`,Dg=`#ifdef USE_SKINNING
	mat4 skinMatrix = mat4( 0.0 );
	skinMatrix += skinWeight.x * boneMatX;
	skinMatrix += skinWeight.y * boneMatY;
	skinMatrix += skinWeight.z * boneMatZ;
	skinMatrix += skinWeight.w * boneMatW;
	skinMatrix = bindMatrixInverse * skinMatrix * bindMatrix;
	objectNormal = vec4( skinMatrix * vec4( objectNormal, 0.0 ) ).xyz;
	#ifdef USE_TANGENT
		objectTangent = vec4( skinMatrix * vec4( objectTangent, 0.0 ) ).xyz;
	#endif
#endif`,Ug=`float specularStrength;
#ifdef USE_SPECULARMAP
	vec4 texelSpecular = texture2D( specularMap, vSpecularMapUv );
	specularStrength = texelSpecular.r;
#else
	specularStrength = 1.0;
#endif`,Og=`#ifdef USE_SPECULARMAP
	uniform sampler2D specularMap;
#endif`,Fg=`#if defined( TONE_MAPPING )
	gl_FragColor.rgb = toneMapping( gl_FragColor.rgb );
#endif`,Bg=`#ifndef saturate
#define saturate( a ) clamp( a, 0.0, 1.0 )
#endif
uniform float toneMappingExposure;
vec3 LinearToneMapping( vec3 color ) {
	return saturate( toneMappingExposure * color );
}
vec3 ReinhardToneMapping( vec3 color ) {
	color *= toneMappingExposure;
	return saturate( color / ( vec3( 1.0 ) + color ) );
}
vec3 CineonToneMapping( vec3 color ) {
	color *= toneMappingExposure;
	color = max( vec3( 0.0 ), color - 0.004 );
	return pow( ( color * ( 6.2 * color + 0.5 ) ) / ( color * ( 6.2 * color + 1.7 ) + 0.06 ), vec3( 2.2 ) );
}
vec3 RRTAndODTFit( vec3 v ) {
	vec3 a = v * ( v + 0.0245786 ) - 0.000090537;
	vec3 b = v * ( 0.983729 * v + 0.4329510 ) + 0.238081;
	return a / b;
}
vec3 ACESFilmicToneMapping( vec3 color ) {
	const mat3 ACESInputMat = mat3(
		vec3( 0.59719, 0.07600, 0.02840 ),		vec3( 0.35458, 0.90834, 0.13383 ),
		vec3( 0.04823, 0.01566, 0.83777 )
	);
	const mat3 ACESOutputMat = mat3(
		vec3(  1.60475, -0.10208, -0.00327 ),		vec3( -0.53108,  1.10813, -0.07276 ),
		vec3( -0.07367, -0.00605,  1.07602 )
	);
	color *= toneMappingExposure / 0.6;
	color = ACESInputMat * color;
	color = RRTAndODTFit( color );
	color = ACESOutputMat * color;
	return saturate( color );
}
const mat3 LINEAR_REC2020_TO_LINEAR_SRGB = mat3(
	vec3( 1.6605, - 0.1246, - 0.0182 ),
	vec3( - 0.5876, 1.1329, - 0.1006 ),
	vec3( - 0.0728, - 0.0083, 1.1187 )
);
const mat3 LINEAR_SRGB_TO_LINEAR_REC2020 = mat3(
	vec3( 0.6274, 0.0691, 0.0164 ),
	vec3( 0.3293, 0.9195, 0.0880 ),
	vec3( 0.0433, 0.0113, 0.8956 )
);
vec3 agxDefaultContrastApprox( vec3 x ) {
	vec3 x2 = x * x;
	vec3 x4 = x2 * x2;
	return + 15.5 * x4 * x2
		- 40.14 * x4 * x
		+ 31.96 * x4
		- 6.868 * x2 * x
		+ 0.4298 * x2
		+ 0.1191 * x
		- 0.00232;
}
vec3 AgXToneMapping( vec3 color ) {
	const mat3 AgXInsetMatrix = mat3(
		vec3( 0.856627153315983, 0.137318972929847, 0.11189821299995 ),
		vec3( 0.0951212405381588, 0.761241990602591, 0.0767994186031903 ),
		vec3( 0.0482516061458583, 0.101439036467562, 0.811302368396859 )
	);
	const mat3 AgXOutsetMatrix = mat3(
		vec3( 1.1271005818144368, - 0.1413297634984383, - 0.14132976349843826 ),
		vec3( - 0.11060664309660323, 1.157823702216272, - 0.11060664309660294 ),
		vec3( - 0.016493938717834573, - 0.016493938717834257, 1.2519364065950405 )
	);
	const float AgxMinEv = - 12.47393;	const float AgxMaxEv = 4.026069;
	color *= toneMappingExposure;
	color = LINEAR_SRGB_TO_LINEAR_REC2020 * color;
	color = AgXInsetMatrix * color;
	color = max( color, 1e-10 );	color = log2( color );
	color = ( color - AgxMinEv ) / ( AgxMaxEv - AgxMinEv );
	color = clamp( color, 0.0, 1.0 );
	color = agxDefaultContrastApprox( color );
	color = AgXOutsetMatrix * color;
	color = pow( max( vec3( 0.0 ), color ), vec3( 2.2 ) );
	color = LINEAR_REC2020_TO_LINEAR_SRGB * color;
	color = clamp( color, 0.0, 1.0 );
	return color;
}
vec3 NeutralToneMapping( vec3 color ) {
	const float StartCompression = 0.8 - 0.04;
	const float Desaturation = 0.15;
	color *= toneMappingExposure;
	float x = min( color.r, min( color.g, color.b ) );
	float offset = x < 0.08 ? x - 6.25 * x * x : 0.04;
	color -= offset;
	float peak = max( color.r, max( color.g, color.b ) );
	if ( peak < StartCompression ) return color;
	float d = 1. - StartCompression;
	float newPeak = 1. - d * d / ( peak + d - StartCompression );
	color *= newPeak / peak;
	float g = 1. - 1. / ( Desaturation * ( peak - newPeak ) + 1. );
	return mix( color, vec3( newPeak ), g );
}
vec3 CustomToneMapping( vec3 color ) { return color; }`,kg=`#ifdef USE_TRANSMISSION
	material.transmission = transmission;
	material.transmissionAlpha = 1.0;
	material.thickness = thickness;
	material.attenuationDistance = attenuationDistance;
	material.attenuationColor = attenuationColor;
	#ifdef USE_TRANSMISSIONMAP
		material.transmission *= texture2D( transmissionMap, vTransmissionMapUv ).r;
	#endif
	#ifdef USE_THICKNESSMAP
		material.thickness *= texture2D( thicknessMap, vThicknessMapUv ).g;
	#endif
	vec3 pos = vWorldPosition;
	vec3 v = normalize( cameraPosition - pos );
	vec3 n = transformNormalByInverseViewMatrix( normal, viewMatrix );
	vec4 transmitted = getIBLVolumeRefraction(
		n, v, material.roughness, material.diffuseContribution, material.specularColorBlended, material.specularF90,
		pos, modelMatrix, viewMatrix, projectionMatrix, material.dispersion, material.ior, material.thickness,
		material.attenuationColor, material.attenuationDistance );
	material.transmissionAlpha = mix( material.transmissionAlpha, transmitted.a, material.transmission );
	totalDiffuse = mix( totalDiffuse, transmitted.rgb, material.transmission );
#endif`,zg=`#ifdef USE_TRANSMISSION
	uniform float transmission;
	uniform float thickness;
	uniform float attenuationDistance;
	uniform vec3 attenuationColor;
	#ifdef USE_TRANSMISSIONMAP
		uniform sampler2D transmissionMap;
	#endif
	#ifdef USE_THICKNESSMAP
		uniform sampler2D thicknessMap;
	#endif
	uniform vec2 transmissionSamplerSize;
	uniform sampler2D transmissionSamplerMap;
	uniform mat4 modelMatrix;
	uniform mat4 projectionMatrix;
	varying vec3 vWorldPosition;
	float w0( float a ) {
		return ( 1.0 / 6.0 ) * ( a * ( a * ( - a + 3.0 ) - 3.0 ) + 1.0 );
	}
	float w1( float a ) {
		return ( 1.0 / 6.0 ) * ( a *  a * ( 3.0 * a - 6.0 ) + 4.0 );
	}
	float w2( float a ){
		return ( 1.0 / 6.0 ) * ( a * ( a * ( - 3.0 * a + 3.0 ) + 3.0 ) + 1.0 );
	}
	float w3( float a ) {
		return ( 1.0 / 6.0 ) * ( a * a * a );
	}
	float g0( float a ) {
		return w0( a ) + w1( a );
	}
	float g1( float a ) {
		return w2( a ) + w3( a );
	}
	float h0( float a ) {
		return - 1.0 + w1( a ) / ( w0( a ) + w1( a ) );
	}
	float h1( float a ) {
		return 1.0 + w3( a ) / ( w2( a ) + w3( a ) );
	}
	vec4 bicubic( sampler2D tex, vec2 uv, vec4 texelSize, float lod ) {
		uv = uv * texelSize.zw + 0.5;
		vec2 iuv = floor( uv );
		vec2 fuv = fract( uv );
		float g0x = g0( fuv.x );
		float g1x = g1( fuv.x );
		float h0x = h0( fuv.x );
		float h1x = h1( fuv.x );
		float h0y = h0( fuv.y );
		float h1y = h1( fuv.y );
		vec2 p0 = ( vec2( iuv.x + h0x, iuv.y + h0y ) - 0.5 ) * texelSize.xy;
		vec2 p1 = ( vec2( iuv.x + h1x, iuv.y + h0y ) - 0.5 ) * texelSize.xy;
		vec2 p2 = ( vec2( iuv.x + h0x, iuv.y + h1y ) - 0.5 ) * texelSize.xy;
		vec2 p3 = ( vec2( iuv.x + h1x, iuv.y + h1y ) - 0.5 ) * texelSize.xy;
		return g0( fuv.y ) * ( g0x * textureLod( tex, p0, lod ) + g1x * textureLod( tex, p1, lod ) ) +
			g1( fuv.y ) * ( g0x * textureLod( tex, p2, lod ) + g1x * textureLod( tex, p3, lod ) );
	}
	vec4 textureBicubic( sampler2D sampler, vec2 uv, float lod ) {
		vec2 fLodSize = vec2( textureSize( sampler, int( lod ) ) );
		vec2 cLodSize = vec2( textureSize( sampler, int( lod + 1.0 ) ) );
		vec2 fLodSizeInv = 1.0 / fLodSize;
		vec2 cLodSizeInv = 1.0 / cLodSize;
		vec4 fSample = bicubic( sampler, uv, vec4( fLodSizeInv, fLodSize ), floor( lod ) );
		vec4 cSample = bicubic( sampler, uv, vec4( cLodSizeInv, cLodSize ), ceil( lod ) );
		return mix( fSample, cSample, fract( lod ) );
	}
	vec3 getVolumeTransmissionRay( const in vec3 n, const in vec3 v, const in float thickness, const in float ior, const in mat4 modelMatrix ) {
		vec3 refractionVector = refract( - v, normalize( n ), 1.0 / ior );
		vec3 modelScale;
		modelScale.x = length( vec3( modelMatrix[ 0 ].xyz ) );
		modelScale.y = length( vec3( modelMatrix[ 1 ].xyz ) );
		modelScale.z = length( vec3( modelMatrix[ 2 ].xyz ) );
		return normalize( refractionVector ) * thickness * modelScale;
	}
	float applyIorToRoughness( const in float roughness, const in float ior ) {
		return roughness * clamp( ior * 2.0 - 2.0, 0.0, 1.0 );
	}
	vec4 getTransmissionSample( const in vec2 fragCoord, const in float roughness, const in float ior ) {
		float lod = log2( transmissionSamplerSize.x ) * applyIorToRoughness( roughness, ior );
		return textureBicubic( transmissionSamplerMap, fragCoord.xy, lod );
	}
	vec3 volumeAttenuation( const in float transmissionDistance, const in vec3 attenuationColor, const in float attenuationDistance ) {
		if ( isinf( attenuationDistance ) ) {
			return vec3( 1.0 );
		} else {
			vec3 attenuationCoefficient = -log( attenuationColor ) / attenuationDistance;
			vec3 transmittance = exp( - attenuationCoefficient * transmissionDistance );			return transmittance;
		}
	}
	vec4 getIBLVolumeRefraction( const in vec3 n, const in vec3 v, const in float roughness, const in vec3 diffuseColor,
		const in vec3 specularColor, const in float specularF90, const in vec3 position, const in mat4 modelMatrix,
		const in mat4 viewMatrix, const in mat4 projMatrix, const in float dispersion, const in float ior, const in float thickness,
		const in vec3 attenuationColor, const in float attenuationDistance ) {
		vec4 transmittedLight;
		vec3 transmittance;
		#ifdef USE_DISPERSION
			float halfSpread = ( ior - 1.0 ) * 0.025 * dispersion;
			vec3 iors = vec3( ior - halfSpread, ior, ior + halfSpread );
			for ( int i = 0; i < 3; i ++ ) {
				vec3 transmissionRay = getVolumeTransmissionRay( n, v, thickness, iors[ i ], modelMatrix );
				vec3 refractedRayExit = position + transmissionRay;
				vec4 ndcPos = projMatrix * viewMatrix * vec4( refractedRayExit, 1.0 );
				vec2 refractionCoords = ndcPos.xy / ndcPos.w;
				refractionCoords += 1.0;
				refractionCoords /= 2.0;
				vec4 transmissionSample = getTransmissionSample( refractionCoords, roughness, iors[ i ] );
				transmittedLight[ i ] = transmissionSample[ i ];
				transmittedLight.a += transmissionSample.a;
				transmittance[ i ] = diffuseColor[ i ] * volumeAttenuation( length( transmissionRay ), attenuationColor, attenuationDistance )[ i ];
			}
			transmittedLight.a /= 3.0;
		#else
			vec3 transmissionRay = getVolumeTransmissionRay( n, v, thickness, ior, modelMatrix );
			vec3 refractedRayExit = position + transmissionRay;
			vec4 ndcPos = projMatrix * viewMatrix * vec4( refractedRayExit, 1.0 );
			vec2 refractionCoords = ndcPos.xy / ndcPos.w;
			refractionCoords += 1.0;
			refractionCoords /= 2.0;
			transmittedLight = getTransmissionSample( refractionCoords, roughness, ior );
			transmittance = diffuseColor * volumeAttenuation( length( transmissionRay ), attenuationColor, attenuationDistance );
		#endif
		vec3 attenuatedColor = transmittance * transmittedLight.rgb;
		vec3 F = EnvironmentBRDF( n, v, specularColor, specularF90, roughness );
		float transmittanceFactor = ( transmittance.r + transmittance.g + transmittance.b ) / 3.0;
		return vec4( ( 1.0 - F ) * attenuatedColor, 1.0 - ( 1.0 - transmittedLight.a ) * transmittanceFactor );
	}
#endif`,Vg=`#if defined( USE_UV ) || defined( USE_ANISOTROPY )
	varying vec2 vUv;
#endif
#ifdef USE_MAP
	varying vec2 vMapUv;
#endif
#ifdef USE_ALPHAMAP
	varying vec2 vAlphaMapUv;
#endif
#ifdef USE_LIGHTMAP
	varying vec2 vLightMapUv;
#endif
#ifdef USE_AOMAP
	varying vec2 vAoMapUv;
#endif
#ifdef USE_BUMPMAP
	varying vec2 vBumpMapUv;
#endif
#ifdef USE_NORMALMAP
	varying vec2 vNormalMapUv;
#endif
#ifdef USE_EMISSIVEMAP
	varying vec2 vEmissiveMapUv;
#endif
#ifdef USE_METALNESSMAP
	varying vec2 vMetalnessMapUv;
#endif
#ifdef USE_ROUGHNESSMAP
	varying vec2 vRoughnessMapUv;
#endif
#ifdef USE_DIFFUSE_ROUGHNESSMAP
	varying vec2 vDiffuseRoughnessMapUv;
#endif
#ifdef USE_ANISOTROPYMAP
	varying vec2 vAnisotropyMapUv;
#endif
#ifdef USE_CLEARCOATMAP
	varying vec2 vClearcoatMapUv;
#endif
#ifdef USE_CLEARCOAT_NORMALMAP
	varying vec2 vClearcoatNormalMapUv;
#endif
#ifdef USE_CLEARCOAT_ROUGHNESSMAP
	varying vec2 vClearcoatRoughnessMapUv;
#endif
#ifdef USE_IRIDESCENCEMAP
	varying vec2 vIridescenceMapUv;
#endif
#ifdef USE_IRIDESCENCE_THICKNESSMAP
	varying vec2 vIridescenceThicknessMapUv;
#endif
#ifdef USE_SHEEN_COLORMAP
	varying vec2 vSheenColorMapUv;
#endif
#ifdef USE_SHEEN_ROUGHNESSMAP
	varying vec2 vSheenRoughnessMapUv;
#endif
#ifdef USE_SPECULARMAP
	varying vec2 vSpecularMapUv;
#endif
#ifdef USE_SPECULAR_COLORMAP
	varying vec2 vSpecularColorMapUv;
#endif
#ifdef USE_SPECULAR_INTENSITYMAP
	varying vec2 vSpecularIntensityMapUv;
#endif
#ifdef USE_TRANSMISSIONMAP
	uniform mat3 transmissionMapTransform;
	varying vec2 vTransmissionMapUv;
#endif
#ifdef USE_THICKNESSMAP
	uniform mat3 thicknessMapTransform;
	varying vec2 vThicknessMapUv;
#endif`,Hg=`#if defined( USE_UV ) || defined( USE_ANISOTROPY )
	varying vec2 vUv;
#endif
#ifdef USE_MAP
	uniform mat3 mapTransform;
	varying vec2 vMapUv;
#endif
#ifdef USE_ALPHAMAP
	uniform mat3 alphaMapTransform;
	varying vec2 vAlphaMapUv;
#endif
#ifdef USE_LIGHTMAP
	uniform mat3 lightMapTransform;
	varying vec2 vLightMapUv;
#endif
#ifdef USE_AOMAP
	uniform mat3 aoMapTransform;
	varying vec2 vAoMapUv;
#endif
#ifdef USE_BUMPMAP
	uniform mat3 bumpMapTransform;
	varying vec2 vBumpMapUv;
#endif
#ifdef USE_NORMALMAP
	uniform mat3 normalMapTransform;
	varying vec2 vNormalMapUv;
#endif
#ifdef USE_DISPLACEMENTMAP
	uniform mat3 displacementMapTransform;
	varying vec2 vDisplacementMapUv;
#endif
#ifdef USE_EMISSIVEMAP
	uniform mat3 emissiveMapTransform;
	varying vec2 vEmissiveMapUv;
#endif
#ifdef USE_METALNESSMAP
	uniform mat3 metalnessMapTransform;
	varying vec2 vMetalnessMapUv;
#endif
#ifdef USE_ROUGHNESSMAP
	uniform mat3 roughnessMapTransform;
	varying vec2 vRoughnessMapUv;
#endif
#ifdef USE_DIFFUSE_ROUGHNESSMAP
	uniform mat3 diffuseRoughnessMapTransform;
	varying vec2 vDiffuseRoughnessMapUv;
#endif
#ifdef USE_ANISOTROPYMAP
	uniform mat3 anisotropyMapTransform;
	varying vec2 vAnisotropyMapUv;
#endif
#ifdef USE_CLEARCOATMAP
	uniform mat3 clearcoatMapTransform;
	varying vec2 vClearcoatMapUv;
#endif
#ifdef USE_CLEARCOAT_NORMALMAP
	uniform mat3 clearcoatNormalMapTransform;
	varying vec2 vClearcoatNormalMapUv;
#endif
#ifdef USE_CLEARCOAT_ROUGHNESSMAP
	uniform mat3 clearcoatRoughnessMapTransform;
	varying vec2 vClearcoatRoughnessMapUv;
#endif
#ifdef USE_SHEEN_COLORMAP
	uniform mat3 sheenColorMapTransform;
	varying vec2 vSheenColorMapUv;
#endif
#ifdef USE_SHEEN_ROUGHNESSMAP
	uniform mat3 sheenRoughnessMapTransform;
	varying vec2 vSheenRoughnessMapUv;
#endif
#ifdef USE_IRIDESCENCEMAP
	uniform mat3 iridescenceMapTransform;
	varying vec2 vIridescenceMapUv;
#endif
#ifdef USE_IRIDESCENCE_THICKNESSMAP
	uniform mat3 iridescenceThicknessMapTransform;
	varying vec2 vIridescenceThicknessMapUv;
#endif
#ifdef USE_SPECULARMAP
	uniform mat3 specularMapTransform;
	varying vec2 vSpecularMapUv;
#endif
#ifdef USE_SPECULAR_COLORMAP
	uniform mat3 specularColorMapTransform;
	varying vec2 vSpecularColorMapUv;
#endif
#ifdef USE_SPECULAR_INTENSITYMAP
	uniform mat3 specularIntensityMapTransform;
	varying vec2 vSpecularIntensityMapUv;
#endif
#ifdef USE_TRANSMISSIONMAP
	uniform mat3 transmissionMapTransform;
	varying vec2 vTransmissionMapUv;
#endif
#ifdef USE_THICKNESSMAP
	uniform mat3 thicknessMapTransform;
	varying vec2 vThicknessMapUv;
#endif`,Gg=`#if defined( USE_UV ) || defined( USE_ANISOTROPY )
	vUv = vec3( uv, 1 ).xy;
#endif
#ifdef USE_MAP
	vMapUv = ( mapTransform * vec3( MAP_UV, 1 ) ).xy;
#endif
#ifdef USE_ALPHAMAP
	vAlphaMapUv = ( alphaMapTransform * vec3( ALPHAMAP_UV, 1 ) ).xy;
#endif
#ifdef USE_LIGHTMAP
	vLightMapUv = ( lightMapTransform * vec3( LIGHTMAP_UV, 1 ) ).xy;
#endif
#ifdef USE_AOMAP
	vAoMapUv = ( aoMapTransform * vec3( AOMAP_UV, 1 ) ).xy;
#endif
#ifdef USE_BUMPMAP
	vBumpMapUv = ( bumpMapTransform * vec3( BUMPMAP_UV, 1 ) ).xy;
#endif
#ifdef USE_NORMALMAP
	vNormalMapUv = ( normalMapTransform * vec3( NORMALMAP_UV, 1 ) ).xy;
#endif
#ifdef USE_DISPLACEMENTMAP
	vDisplacementMapUv = ( displacementMapTransform * vec3( DISPLACEMENTMAP_UV, 1 ) ).xy;
#endif
#ifdef USE_EMISSIVEMAP
	vEmissiveMapUv = ( emissiveMapTransform * vec3( EMISSIVEMAP_UV, 1 ) ).xy;
#endif
#ifdef USE_METALNESSMAP
	vMetalnessMapUv = ( metalnessMapTransform * vec3( METALNESSMAP_UV, 1 ) ).xy;
#endif
#ifdef USE_ROUGHNESSMAP
	vRoughnessMapUv = ( roughnessMapTransform * vec3( ROUGHNESSMAP_UV, 1 ) ).xy;
#endif
#ifdef USE_DIFFUSE_ROUGHNESSMAP
	vDiffuseRoughnessMapUv = ( diffuseRoughnessMapTransform * vec3( DIFFUSE_ROUGHNESSMAP_UV, 1 ) ).xy;
#endif
#ifdef USE_ANISOTROPYMAP
	vAnisotropyMapUv = ( anisotropyMapTransform * vec3( ANISOTROPYMAP_UV, 1 ) ).xy;
#endif
#ifdef USE_CLEARCOATMAP
	vClearcoatMapUv = ( clearcoatMapTransform * vec3( CLEARCOATMAP_UV, 1 ) ).xy;
#endif
#ifdef USE_CLEARCOAT_NORMALMAP
	vClearcoatNormalMapUv = ( clearcoatNormalMapTransform * vec3( CLEARCOAT_NORMALMAP_UV, 1 ) ).xy;
#endif
#ifdef USE_CLEARCOAT_ROUGHNESSMAP
	vClearcoatRoughnessMapUv = ( clearcoatRoughnessMapTransform * vec3( CLEARCOAT_ROUGHNESSMAP_UV, 1 ) ).xy;
#endif
#ifdef USE_IRIDESCENCEMAP
	vIridescenceMapUv = ( iridescenceMapTransform * vec3( IRIDESCENCEMAP_UV, 1 ) ).xy;
#endif
#ifdef USE_IRIDESCENCE_THICKNESSMAP
	vIridescenceThicknessMapUv = ( iridescenceThicknessMapTransform * vec3( IRIDESCENCE_THICKNESSMAP_UV, 1 ) ).xy;
#endif
#ifdef USE_SHEEN_COLORMAP
	vSheenColorMapUv = ( sheenColorMapTransform * vec3( SHEEN_COLORMAP_UV, 1 ) ).xy;
#endif
#ifdef USE_SHEEN_ROUGHNESSMAP
	vSheenRoughnessMapUv = ( sheenRoughnessMapTransform * vec3( SHEEN_ROUGHNESSMAP_UV, 1 ) ).xy;
#endif
#ifdef USE_SPECULARMAP
	vSpecularMapUv = ( specularMapTransform * vec3( SPECULARMAP_UV, 1 ) ).xy;
#endif
#ifdef USE_SPECULAR_COLORMAP
	vSpecularColorMapUv = ( specularColorMapTransform * vec3( SPECULAR_COLORMAP_UV, 1 ) ).xy;
#endif
#ifdef USE_SPECULAR_INTENSITYMAP
	vSpecularIntensityMapUv = ( specularIntensityMapTransform * vec3( SPECULAR_INTENSITYMAP_UV, 1 ) ).xy;
#endif
#ifdef USE_TRANSMISSIONMAP
	vTransmissionMapUv = ( transmissionMapTransform * vec3( TRANSMISSIONMAP_UV, 1 ) ).xy;
#endif
#ifdef USE_THICKNESSMAP
	vThicknessMapUv = ( thicknessMapTransform * vec3( THICKNESSMAP_UV, 1 ) ).xy;
#endif`,Wg=`#if defined( USE_ENVMAP ) || defined( DISTANCE ) || defined ( USE_SHADOWMAP ) || defined ( USE_TRANSMISSION ) || NUM_SPOT_LIGHT_COORDS > 0
	vec4 worldPosition = vec4( transformed, 1.0 );
	#ifdef USE_BATCHING
		worldPosition = batchingMatrix * worldPosition;
	#endif
	#ifdef USE_INSTANCING
		worldPosition = instanceMatrix * worldPosition;
	#endif
	worldPosition = modelMatrix * worldPosition;
#endif`,Xg=`varying vec2 vUv;
uniform mat3 uvTransform;
void main() {
	vUv = ( uvTransform * vec3( uv, 1 ) ).xy;
	gl_Position = vec4( position.xy, 1.0, 1.0 );
}`,qg=`uniform sampler2D t2D;
uniform float backgroundIntensity;
varying vec2 vUv;
void main() {
	vec4 texColor = texture2D( t2D, vUv );
	#ifdef DECODE_VIDEO_TEXTURE
		texColor = vec4( mix( pow( texColor.rgb * 0.9478672986 + vec3( 0.0521327014 ), vec3( 2.4 ) ), texColor.rgb * 0.0773993808, vec3( lessThanEqual( texColor.rgb, vec3( 0.04045 ) ) ) ), texColor.w );
	#endif
	texColor.rgb *= backgroundIntensity;
	gl_FragColor = texColor;
	#include <tonemapping_fragment>
	#include <colorspace_fragment>
}`,Yg=`varying vec3 vWorldDirection;
#include <common>
void main() {
	vWorldDirection = transformDirection( position, modelMatrix );
	#include <begin_vertex>
	#include <project_vertex>
	gl_Position.z = gl_Position.w;
}`,Zg=`uniform float backgroundBlurriness;
uniform float backgroundIntensity;
uniform mat3 backgroundRotation;
varying vec3 vWorldDirection;
#include <envmap_common_pars_fragment>
void main() {
	#ifdef ENVMAP_TYPE_PMREM
		vec4 texColor = textureLod( envMap, backgroundRotation * vWorldDirection, roughnessToMip( backgroundBlurriness ) );
	#else
		vec4 texColor = textureCube( envMap, backgroundRotation * vWorldDirection );
	#endif
	texColor.rgb *= backgroundIntensity;
	gl_FragColor = texColor;
	#include <tonemapping_fragment>
	#include <colorspace_fragment>
}`,$g=`varying vec3 vWorldDirection;
#include <common>
void main() {
	vWorldDirection = transformDirection( position, modelMatrix );
	#include <begin_vertex>
	#include <project_vertex>
	gl_Position.z = gl_Position.w;
}`,Jg=`uniform samplerCube tCube;
uniform float tFlip;
uniform float opacity;
varying vec3 vWorldDirection;
void main() {
	vec4 texColor = textureCube( tCube, vec3( tFlip * vWorldDirection.x, vWorldDirection.yz ) );
	gl_FragColor = texColor;
	gl_FragColor.a *= opacity;
	#include <tonemapping_fragment>
	#include <colorspace_fragment>
}`,Kg=`#include <common>
#include <batching_pars_vertex>
#include <uv_pars_vertex>
#include <displacementmap_pars_vertex>
#include <morphtarget_pars_vertex>
#include <skinning_pars_vertex>
#include <logdepthbuf_pars_vertex>
#include <clipping_planes_pars_vertex>
varying vec2 vHighPrecisionZW;
void main() {
	#include <uv_vertex>
	#include <batching_vertex>
	#include <skinbase_vertex>
	#include <morphinstance_vertex>
	#ifdef USE_DISPLACEMENTMAP
		#include <beginnormal_vertex>
		#include <morphnormal_vertex>
		#include <skinnormal_vertex>
	#endif
	#include <begin_vertex>
	#include <morphtarget_vertex>
	#include <skinning_vertex>
	#include <displacementmap_vertex>
	#include <project_vertex>
	#include <logdepthbuf_vertex>
	#include <clipping_planes_vertex>
	vHighPrecisionZW = gl_Position.zw;
}`,jg=`#if DEPTH_PACKING == 3200
	uniform float opacity;
#endif
#include <common>
#include <packing>
#include <uv_pars_fragment>
#include <map_pars_fragment>
#include <alphamap_pars_fragment>
#include <alphatest_pars_fragment>
#include <alphahash_pars_fragment>
#include <logdepthbuf_pars_fragment>
#include <clipping_planes_pars_fragment>
varying vec2 vHighPrecisionZW;
void main() {
	vec4 diffuseColor = vec4( 1.0 );
	#include <clipping_planes_fragment>
	#if DEPTH_PACKING == 3200
		diffuseColor.a = opacity;
	#endif
	#include <map_fragment>
	#include <alphamap_fragment>
	#include <alphatest_fragment>
	#include <alphahash_fragment>
	#include <logdepthbuf_fragment>
	#ifdef USE_REVERSED_DEPTH_BUFFER
		float fragCoordZ = vHighPrecisionZW[ 0 ] / vHighPrecisionZW[ 1 ];
	#else
		float fragCoordZ = 0.5 * vHighPrecisionZW[ 0 ] / vHighPrecisionZW[ 1 ] + 0.5;
	#endif
	#if DEPTH_PACKING == 3200
		gl_FragColor = vec4( vec3( 1.0 - fragCoordZ ), opacity );
	#elif DEPTH_PACKING == 3201
		gl_FragColor = packDepthToRGBA( fragCoordZ );
	#elif DEPTH_PACKING == 3202
		gl_FragColor = vec4( packDepthToRGB( fragCoordZ ), 1.0 );
	#elif DEPTH_PACKING == 3203
		gl_FragColor = vec4( packDepthToRG( fragCoordZ ), 0.0, 1.0 );
	#endif
}`,Qg=`#define DISTANCE
varying vec3 vWorldPosition;
#include <common>
#include <batching_pars_vertex>
#include <uv_pars_vertex>
#include <displacementmap_pars_vertex>
#include <morphtarget_pars_vertex>
#include <skinning_pars_vertex>
#include <clipping_planes_pars_vertex>
void main() {
	#include <uv_vertex>
	#include <batching_vertex>
	#include <skinbase_vertex>
	#include <morphinstance_vertex>
	#ifdef USE_DISPLACEMENTMAP
		#include <beginnormal_vertex>
		#include <morphnormal_vertex>
		#include <skinnormal_vertex>
	#endif
	#include <begin_vertex>
	#include <morphtarget_vertex>
	#include <skinning_vertex>
	#include <displacementmap_vertex>
	#include <project_vertex>
	#include <worldpos_vertex>
	#include <clipping_planes_vertex>
	vWorldPosition = worldPosition.xyz;
}`,e0=`#define DISTANCE
uniform vec3 referencePosition;
uniform float nearDistance;
uniform float farDistance;
varying vec3 vWorldPosition;
#include <common>
#include <uv_pars_fragment>
#include <map_pars_fragment>
#include <alphamap_pars_fragment>
#include <alphatest_pars_fragment>
#include <alphahash_pars_fragment>
#include <clipping_planes_pars_fragment>
void main() {
	vec4 diffuseColor = vec4( 1.0 );
	#include <clipping_planes_fragment>
	#include <map_fragment>
	#include <alphamap_fragment>
	#include <alphatest_fragment>
	#include <alphahash_fragment>
	float dist = length( vWorldPosition - referencePosition );
	dist = ( dist - nearDistance ) / ( farDistance - nearDistance );
	dist = saturate( dist );
	gl_FragColor = vec4( dist, 0.0, 0.0, 1.0 );
}`,t0=`varying vec3 vWorldDirection;
#include <common>
void main() {
	vWorldDirection = transformDirection( position, modelMatrix );
	#include <begin_vertex>
	#include <project_vertex>
}`,n0=`uniform sampler2D tEquirect;
varying vec3 vWorldDirection;
#include <common>
void main() {
	vec3 direction = normalize( vWorldDirection );
	vec2 sampleUV = equirectUv( direction );
	gl_FragColor = texture2D( tEquirect, sampleUV );
	#include <tonemapping_fragment>
	#include <colorspace_fragment>
}`,i0=`uniform float scale;
attribute float lineDistance;
varying float vLineDistance;
#include <common>
#include <uv_pars_vertex>
#include <color_pars_vertex>
#include <fog_pars_vertex>
#include <morphtarget_pars_vertex>
#include <logdepthbuf_pars_vertex>
#include <clipping_planes_pars_vertex>
void main() {
	vLineDistance = scale * lineDistance;
	#include <uv_vertex>
	#include <color_vertex>
	#include <morphinstance_vertex>
	#include <morphcolor_vertex>
	#include <begin_vertex>
	#include <morphtarget_vertex>
	#include <project_vertex>
	#include <logdepthbuf_vertex>
	#include <clipping_planes_vertex>
	#include <fog_vertex>
}`,s0=`uniform vec3 diffuse;
uniform float opacity;
uniform float dashSize;
uniform float totalSize;
varying float vLineDistance;
#include <common>
#include <color_pars_fragment>
#include <uv_pars_fragment>
#include <map_pars_fragment>
#include <fog_pars_fragment>
#include <logdepthbuf_pars_fragment>
#include <clipping_planes_pars_fragment>
void main() {
	vec4 diffuseColor = vec4( diffuse, opacity );
	#include <clipping_planes_fragment>
	if ( mod( vLineDistance, totalSize ) > dashSize ) {
		discard;
	}
	vec3 outgoingLight = vec3( 0.0 );
	#include <logdepthbuf_fragment>
	#include <map_fragment>
	#include <color_fragment>
	outgoingLight = diffuseColor.rgb;
	#include <opaque_fragment>
	#include <tonemapping_fragment>
	#include <colorspace_fragment>
	#include <fog_fragment>
	#include <premultiplied_alpha_fragment>
}`,r0=`#include <common>
#include <batching_pars_vertex>
#include <uv_pars_vertex>
#include <envmap_pars_vertex>
#include <color_pars_vertex>
#include <fog_pars_vertex>
#include <morphtarget_pars_vertex>
#include <skinning_pars_vertex>
#include <logdepthbuf_pars_vertex>
#include <clipping_planes_pars_vertex>
void main() {
	#include <uv_vertex>
	#include <color_vertex>
	#include <morphinstance_vertex>
	#include <morphcolor_vertex>
	#include <batching_vertex>
	#if defined ( USE_ENVMAP ) || defined ( USE_SKINNING )
		#include <beginnormal_vertex>
		#include <morphnormal_vertex>
		#include <skinbase_vertex>
		#include <skinnormal_vertex>
		#include <defaultnormal_vertex>
	#endif
	#include <begin_vertex>
	#include <morphtarget_vertex>
	#include <skinning_vertex>
	#include <project_vertex>
	#include <logdepthbuf_vertex>
	#include <clipping_planes_vertex>
	#include <worldpos_vertex>
	#include <envmap_vertex>
	#include <fog_vertex>
}`,o0=`uniform vec3 diffuse;
uniform float opacity;
#ifndef FLAT_SHADED
	varying vec3 vNormal;
#endif
#include <common>
#include <dithering_pars_fragment>
#include <color_pars_fragment>
#include <uv_pars_fragment>
#include <map_pars_fragment>
#include <alphamap_pars_fragment>
#include <alphatest_pars_fragment>
#include <alphahash_pars_fragment>
#include <aomap_pars_fragment>
#include <lightmap_pars_fragment>
#include <envmap_common_pars_fragment>
#include <envmap_pars_fragment>
#include <fog_pars_fragment>
#include <specularmap_pars_fragment>
#include <logdepthbuf_pars_fragment>
#include <clipping_planes_pars_fragment>
void main() {
	vec4 diffuseColor = vec4( diffuse, opacity );
	#include <clipping_planes_fragment>
	#include <logdepthbuf_fragment>
	#include <map_fragment>
	#include <color_fragment>
	#include <alphamap_fragment>
	#include <alphatest_fragment>
	#include <alphahash_fragment>
	#include <specularmap_fragment>
	ReflectedLight reflectedLight = ReflectedLight( vec3( 0.0 ), vec3( 0.0 ), vec3( 0.0 ), vec3( 0.0 ) );
	#ifdef USE_LIGHTMAP
		vec4 lightMapTexel = texture2D( lightMap, vLightMapUv );
		reflectedLight.indirectDiffuse += lightMapTexel.rgb * lightMapIntensity * RECIPROCAL_PI;
	#else
		reflectedLight.indirectDiffuse += vec3( 1.0 );
	#endif
	#include <aomap_fragment>
	reflectedLight.indirectDiffuse *= diffuseColor.rgb;
	vec3 outgoingLight = reflectedLight.indirectDiffuse;
	#include <envmap_fragment>
	#include <opaque_fragment>
	#include <tonemapping_fragment>
	#include <colorspace_fragment>
	#include <fog_fragment>
	#include <premultiplied_alpha_fragment>
	#include <dithering_fragment>
}`,a0=`#define LAMBERT
varying vec3 vViewPosition;
#include <common>
#include <batching_pars_vertex>
#include <uv_pars_vertex>
#include <displacementmap_pars_vertex>
#include <envmap_pars_vertex>
#include <color_pars_vertex>
#include <fog_pars_vertex>
#include <normal_pars_vertex>
#include <morphtarget_pars_vertex>
#include <skinning_pars_vertex>
#include <shadowmap_pars_vertex>
#include <logdepthbuf_pars_vertex>
#include <clipping_planes_pars_vertex>
void main() {
	#include <uv_vertex>
	#include <color_vertex>
	#include <morphinstance_vertex>
	#include <morphcolor_vertex>
	#include <batching_vertex>
	#include <beginnormal_vertex>
	#include <morphnormal_vertex>
	#include <skinbase_vertex>
	#include <skinnormal_vertex>
	#include <defaultnormal_vertex>
	#include <normal_vertex>
	#include <begin_vertex>
	#include <morphtarget_vertex>
	#include <skinning_vertex>
	#include <displacementmap_vertex>
	#include <project_vertex>
	#include <logdepthbuf_vertex>
	#include <clipping_planes_vertex>
	vViewPosition = - mvPosition.xyz;
	#include <worldpos_vertex>
	#include <envmap_vertex>
	#include <shadowmap_vertex>
	#include <fog_vertex>
}`,l0=`#define LAMBERT
uniform vec3 diffuse;
uniform vec3 emissive;
uniform float opacity;
#include <common>
#include <dithering_pars_fragment>
#include <color_pars_fragment>
#include <uv_pars_fragment>
#include <map_pars_fragment>
#include <alphamap_pars_fragment>
#include <alphatest_pars_fragment>
#include <alphahash_pars_fragment>
#include <aomap_pars_fragment>
#include <lightmap_pars_fragment>
#include <emissivemap_pars_fragment>
#include <envmap_common_pars_fragment>
#include <envmap_pars_fragment>
#include <envmap_physical_pars_fragment>
#include <fog_pars_fragment>
#include <bsdfs>
#include <lights_pars_begin>
#include <normal_pars_fragment>
#include <lights_lambert_pars_fragment>
#include <shadowmap_pars_fragment>
#include <bumpmap_pars_fragment>
#include <normalmap_pars_fragment>
#include <specularmap_pars_fragment>
#include <logdepthbuf_pars_fragment>
#include <clipping_planes_pars_fragment>
void main() {
	vec4 diffuseColor = vec4( diffuse, opacity );
	#include <clipping_planes_fragment>
	ReflectedLight reflectedLight = ReflectedLight( vec3( 0.0 ), vec3( 0.0 ), vec3( 0.0 ), vec3( 0.0 ) );
	vec3 totalEmissiveRadiance = emissive;
	#include <logdepthbuf_fragment>
	#include <map_fragment>
	#include <color_fragment>
	#include <alphamap_fragment>
	#include <alphatest_fragment>
	#include <alphahash_fragment>
	#include <specularmap_fragment>
	#include <normal_fragment_begin>
	#include <normal_fragment_maps>
	#include <emissivemap_fragment>
	#include <lights_lambert_fragment>
	#include <lights_fragment_begin>
	#include <lights_fragment_maps>
	#include <lights_fragment_end>
	#include <aomap_fragment>
	vec3 outgoingLight = reflectedLight.directDiffuse + reflectedLight.indirectDiffuse + totalEmissiveRadiance;
	#include <envmap_fragment>
	#include <opaque_fragment>
	#include <tonemapping_fragment>
	#include <colorspace_fragment>
	#include <fog_fragment>
	#include <premultiplied_alpha_fragment>
	#include <dithering_fragment>
}`,c0=`#define MATCAP
varying vec3 vViewPosition;
#include <common>
#include <batching_pars_vertex>
#include <uv_pars_vertex>
#include <color_pars_vertex>
#include <displacementmap_pars_vertex>
#include <fog_pars_vertex>
#include <normal_pars_vertex>
#include <morphtarget_pars_vertex>
#include <skinning_pars_vertex>
#include <logdepthbuf_pars_vertex>
#include <clipping_planes_pars_vertex>
void main() {
	#include <uv_vertex>
	#include <color_vertex>
	#include <morphinstance_vertex>
	#include <morphcolor_vertex>
	#include <batching_vertex>
	#include <beginnormal_vertex>
	#include <morphnormal_vertex>
	#include <skinbase_vertex>
	#include <skinnormal_vertex>
	#include <defaultnormal_vertex>
	#include <normal_vertex>
	#include <begin_vertex>
	#include <morphtarget_vertex>
	#include <skinning_vertex>
	#include <displacementmap_vertex>
	#include <project_vertex>
	#include <logdepthbuf_vertex>
	#include <clipping_planes_vertex>
	#include <fog_vertex>
	vViewPosition = - mvPosition.xyz;
}`,u0=`#define MATCAP
uniform vec3 diffuse;
uniform float opacity;
uniform sampler2D matcap;
varying vec3 vViewPosition;
#include <common>
#include <dithering_pars_fragment>
#include <color_pars_fragment>
#include <uv_pars_fragment>
#include <map_pars_fragment>
#include <alphamap_pars_fragment>
#include <alphatest_pars_fragment>
#include <alphahash_pars_fragment>
#include <fog_pars_fragment>
#include <normal_pars_fragment>
#include <bumpmap_pars_fragment>
#include <normalmap_pars_fragment>
#include <logdepthbuf_pars_fragment>
#include <clipping_planes_pars_fragment>
void main() {
	vec4 diffuseColor = vec4( diffuse, opacity );
	#include <clipping_planes_fragment>
	#include <logdepthbuf_fragment>
	#include <map_fragment>
	#include <color_fragment>
	#include <alphamap_fragment>
	#include <alphatest_fragment>
	#include <alphahash_fragment>
	#include <normal_fragment_begin>
	#include <normal_fragment_maps>
	vec3 viewDir = normalize( vViewPosition );
	vec3 x = normalize( vec3( viewDir.z, 0.0, - viewDir.x ) );
	vec3 y = cross( viewDir, x );
	vec2 uv = vec2( dot( x, normal ), dot( y, normal ) ) * 0.495 + 0.5;
	#ifdef USE_MATCAP
		vec4 matcapColor = texture2D( matcap, uv );
	#else
		vec4 matcapColor = vec4( vec3( mix( 0.2, 0.8, uv.y ) ), 1.0 );
	#endif
	vec3 outgoingLight = diffuseColor.rgb * matcapColor.rgb;
	#include <opaque_fragment>
	#include <tonemapping_fragment>
	#include <colorspace_fragment>
	#include <fog_fragment>
	#include <premultiplied_alpha_fragment>
	#include <dithering_fragment>
}`,h0=`#define NORMAL
#if defined( FLAT_SHADED ) || defined( USE_BUMPMAP ) || defined( USE_NORMALMAP_TANGENTSPACE )
	varying vec3 vViewPosition;
#endif
#include <common>
#include <batching_pars_vertex>
#include <uv_pars_vertex>
#include <displacementmap_pars_vertex>
#include <normal_pars_vertex>
#include <morphtarget_pars_vertex>
#include <skinning_pars_vertex>
#include <logdepthbuf_pars_vertex>
#include <clipping_planes_pars_vertex>
void main() {
	#include <uv_vertex>
	#include <batching_vertex>
	#include <beginnormal_vertex>
	#include <morphinstance_vertex>
	#include <morphnormal_vertex>
	#include <skinbase_vertex>
	#include <skinnormal_vertex>
	#include <defaultnormal_vertex>
	#include <normal_vertex>
	#include <begin_vertex>
	#include <morphtarget_vertex>
	#include <skinning_vertex>
	#include <displacementmap_vertex>
	#include <project_vertex>
	#include <logdepthbuf_vertex>
	#include <clipping_planes_vertex>
#if defined( FLAT_SHADED ) || defined( USE_BUMPMAP ) || defined( USE_NORMALMAP_TANGENTSPACE )
	vViewPosition = - mvPosition.xyz;
#endif
}`,f0=`#define NORMAL
uniform float opacity;
#if defined( FLAT_SHADED ) || defined( USE_BUMPMAP ) || defined( USE_NORMALMAP_TANGENTSPACE )
	varying vec3 vViewPosition;
#endif
#include <uv_pars_fragment>
#include <normal_pars_fragment>
#include <bumpmap_pars_fragment>
#include <normalmap_pars_fragment>
#include <logdepthbuf_pars_fragment>
#include <clipping_planes_pars_fragment>
void main() {
	vec4 diffuseColor = vec4( 0.0, 0.0, 0.0, opacity );
	#include <clipping_planes_fragment>
	#include <logdepthbuf_fragment>
	#include <normal_fragment_begin>
	#include <normal_fragment_maps>
	gl_FragColor = vec4( normalize( normal ) * 0.5 + 0.5, diffuseColor.a );
	#ifdef OPAQUE
		gl_FragColor.a = 1.0;
	#endif
}`,d0=`#define PHONG
varying vec3 vViewPosition;
#include <common>
#include <batching_pars_vertex>
#include <uv_pars_vertex>
#include <displacementmap_pars_vertex>
#include <envmap_pars_vertex>
#include <color_pars_vertex>
#include <fog_pars_vertex>
#include <normal_pars_vertex>
#include <morphtarget_pars_vertex>
#include <skinning_pars_vertex>
#include <shadowmap_pars_vertex>
#include <logdepthbuf_pars_vertex>
#include <clipping_planes_pars_vertex>
void main() {
	#include <uv_vertex>
	#include <color_vertex>
	#include <morphcolor_vertex>
	#include <batching_vertex>
	#include <beginnormal_vertex>
	#include <morphinstance_vertex>
	#include <morphnormal_vertex>
	#include <skinbase_vertex>
	#include <skinnormal_vertex>
	#include <defaultnormal_vertex>
	#include <normal_vertex>
	#include <begin_vertex>
	#include <morphtarget_vertex>
	#include <skinning_vertex>
	#include <displacementmap_vertex>
	#include <project_vertex>
	#include <logdepthbuf_vertex>
	#include <clipping_planes_vertex>
	vViewPosition = - mvPosition.xyz;
	#include <worldpos_vertex>
	#include <envmap_vertex>
	#include <shadowmap_vertex>
	#include <fog_vertex>
}`,p0=`#define PHONG
uniform vec3 diffuse;
uniform vec3 emissive;
uniform vec3 specular;
uniform float shininess;
uniform float opacity;
#include <common>
#include <dithering_pars_fragment>
#include <color_pars_fragment>
#include <uv_pars_fragment>
#include <map_pars_fragment>
#include <alphamap_pars_fragment>
#include <alphatest_pars_fragment>
#include <alphahash_pars_fragment>
#include <aomap_pars_fragment>
#include <lightmap_pars_fragment>
#include <emissivemap_pars_fragment>
#include <envmap_common_pars_fragment>
#include <envmap_pars_fragment>
#include <envmap_physical_pars_fragment>
#include <fog_pars_fragment>
#include <bsdfs>
#include <lights_pars_begin>
#include <normal_pars_fragment>
#include <lights_phong_pars_fragment>
#include <shadowmap_pars_fragment>
#include <bumpmap_pars_fragment>
#include <normalmap_pars_fragment>
#include <specularmap_pars_fragment>
#include <logdepthbuf_pars_fragment>
#include <clipping_planes_pars_fragment>
void main() {
	vec4 diffuseColor = vec4( diffuse, opacity );
	#include <clipping_planes_fragment>
	ReflectedLight reflectedLight = ReflectedLight( vec3( 0.0 ), vec3( 0.0 ), vec3( 0.0 ), vec3( 0.0 ) );
	vec3 totalEmissiveRadiance = emissive;
	#include <logdepthbuf_fragment>
	#include <map_fragment>
	#include <color_fragment>
	#include <alphamap_fragment>
	#include <alphatest_fragment>
	#include <alphahash_fragment>
	#include <specularmap_fragment>
	#include <normal_fragment_begin>
	#include <normal_fragment_maps>
	#include <emissivemap_fragment>
	#include <lights_phong_fragment>
	#include <lights_fragment_begin>
	#include <lights_fragment_maps>
	#include <lights_fragment_end>
	#include <aomap_fragment>
	vec3 outgoingLight = reflectedLight.directDiffuse + reflectedLight.indirectDiffuse + reflectedLight.directSpecular + reflectedLight.indirectSpecular + totalEmissiveRadiance;
	#include <envmap_fragment>
	#include <opaque_fragment>
	#include <tonemapping_fragment>
	#include <colorspace_fragment>
	#include <fog_fragment>
	#include <premultiplied_alpha_fragment>
	#include <dithering_fragment>
}`,m0=`#define STANDARD
varying vec3 vViewPosition;
#ifdef USE_TRANSMISSION
	varying vec3 vWorldPosition;
#endif
#include <common>
#include <batching_pars_vertex>
#include <uv_pars_vertex>
#include <displacementmap_pars_vertex>
#include <color_pars_vertex>
#include <fog_pars_vertex>
#include <normal_pars_vertex>
#include <morphtarget_pars_vertex>
#include <skinning_pars_vertex>
#include <shadowmap_pars_vertex>
#include <logdepthbuf_pars_vertex>
#include <clipping_planes_pars_vertex>
void main() {
	#include <uv_vertex>
	#include <color_vertex>
	#include <morphinstance_vertex>
	#include <morphcolor_vertex>
	#include <batching_vertex>
	#include <beginnormal_vertex>
	#include <morphnormal_vertex>
	#include <skinbase_vertex>
	#include <skinnormal_vertex>
	#include <defaultnormal_vertex>
	#include <normal_vertex>
	#include <begin_vertex>
	#include <morphtarget_vertex>
	#include <skinning_vertex>
	#include <displacementmap_vertex>
	#include <project_vertex>
	#include <logdepthbuf_vertex>
	#include <clipping_planes_vertex>
	vViewPosition = - mvPosition.xyz;
	#include <worldpos_vertex>
	#include <shadowmap_vertex>
	#include <fog_vertex>
#ifdef USE_TRANSMISSION
	vWorldPosition = worldPosition.xyz;
#endif
}`,g0=`#define STANDARD
#ifdef PHYSICAL
	#define IOR
	#define USE_SPECULAR
#endif
uniform vec3 diffuse;
uniform vec3 emissive;
uniform float roughness;
uniform float metalness;
uniform float opacity;
#ifdef IOR
	uniform float ior;
#endif
#ifdef USE_SPECULAR
	uniform float specularIntensity;
	uniform vec3 specularColor;
	#ifdef USE_SPECULAR_COLORMAP
		uniform sampler2D specularColorMap;
	#endif
	#ifdef USE_SPECULAR_INTENSITYMAP
		uniform sampler2D specularIntensityMap;
	#endif
#endif
#ifdef USE_CLEARCOAT
	uniform float clearcoat;
	uniform float clearcoatRoughness;
#endif
#ifdef USE_DIFFUSE_ROUGHNESS
	uniform float diffuseRoughness;
	#ifdef USE_DIFFUSE_ROUGHNESSMAP
		uniform sampler2D diffuseRoughnessMap;
	#endif
#endif
#ifdef USE_DISPERSION
	uniform float dispersion;
#endif
#ifdef USE_RETROREFLECTION
	uniform float retroreflectivity;
#endif
#ifdef USE_IRIDESCENCE
	uniform float iridescence;
	uniform float iridescenceIOR;
	uniform float iridescenceThicknessMinimum;
	uniform float iridescenceThicknessMaximum;
#endif
#ifdef USE_SHEEN
	uniform vec3 sheenColor;
	uniform float sheenRoughness;
	#ifdef USE_SHEEN_COLORMAP
		uniform sampler2D sheenColorMap;
	#endif
	#ifdef USE_SHEEN_ROUGHNESSMAP
		uniform sampler2D sheenRoughnessMap;
	#endif
#endif
#ifdef USE_ANISOTROPY
	uniform vec2 anisotropyVector;
	#ifdef USE_ANISOTROPYMAP
		uniform sampler2D anisotropyMap;
	#endif
#endif
varying vec3 vViewPosition;
#include <common>
#include <dithering_pars_fragment>
#include <color_pars_fragment>
#include <uv_pars_fragment>
#include <map_pars_fragment>
#include <alphamap_pars_fragment>
#include <alphatest_pars_fragment>
#include <alphahash_pars_fragment>
#include <aomap_pars_fragment>
#include <lightmap_pars_fragment>
#include <emissivemap_pars_fragment>
#include <iridescence_fragment>
#include <envmap_common_pars_fragment>
#include <envmap_physical_pars_fragment>
#include <fog_pars_fragment>
#include <lights_pars_begin>
#include <normal_pars_fragment>
#include <lights_physical_pars_fragment>
#include <transmission_pars_fragment>
#include <shadowmap_pars_fragment>
#include <bumpmap_pars_fragment>
#include <normalmap_pars_fragment>
#include <clearcoat_pars_fragment>
#include <iridescence_pars_fragment>
#include <roughnessmap_pars_fragment>
#include <metalnessmap_pars_fragment>
#include <logdepthbuf_pars_fragment>
#include <clipping_planes_pars_fragment>
void main() {
	vec4 diffuseColor = vec4( diffuse, opacity );
	#include <clipping_planes_fragment>
	ReflectedLight reflectedLight = ReflectedLight( vec3( 0.0 ), vec3( 0.0 ), vec3( 0.0 ), vec3( 0.0 ) );
	vec3 totalEmissiveRadiance = emissive;
	#include <logdepthbuf_fragment>
	#include <map_fragment>
	#include <color_fragment>
	#include <alphamap_fragment>
	#include <alphatest_fragment>
	#include <alphahash_fragment>
	#include <roughnessmap_fragment>
	#include <metalnessmap_fragment>
	#include <normal_fragment_begin>
	#include <normal_fragment_maps>
	#include <clearcoat_normal_fragment_begin>
	#include <clearcoat_normal_fragment_maps>
	#include <emissivemap_fragment>
	#include <lights_physical_fragment>
	#include <lights_fragment_begin>
	#include <lights_fragment_maps>
	#include <lights_fragment_end>
	#include <aomap_fragment>
	vec3 totalDiffuse = reflectedLight.directDiffuse + reflectedLight.indirectDiffuse;
	vec3 totalSpecular = reflectedLight.directSpecular + reflectedLight.indirectSpecular;
	#include <transmission_fragment>
	vec3 outgoingLight = totalDiffuse + totalSpecular + totalEmissiveRadiance;
	#ifdef USE_SHEEN
 
		outgoingLight = outgoingLight + sheenSpecularDirect + sheenSpecularIndirect;
 
 	#endif
	#ifdef USE_CLEARCOAT
		float dotNVcc = saturate( dot( geometryClearcoatNormal, geometryViewDir ) );
		vec3 Fcc = F_Schlick( material.clearcoatF0, material.clearcoatF90, dotNVcc );
		outgoingLight = outgoingLight * ( 1.0 - material.clearcoat * Fcc ) + ( clearcoatSpecularDirect + clearcoatSpecularIndirect ) * material.clearcoat;
	#endif
	#include <opaque_fragment>
	#include <tonemapping_fragment>
	#include <colorspace_fragment>
	#include <fog_fragment>
	#include <premultiplied_alpha_fragment>
	#include <dithering_fragment>
}`,_0=`#define TOON
varying vec3 vViewPosition;
#include <common>
#include <batching_pars_vertex>
#include <uv_pars_vertex>
#include <displacementmap_pars_vertex>
#include <color_pars_vertex>
#include <fog_pars_vertex>
#include <normal_pars_vertex>
#include <morphtarget_pars_vertex>
#include <skinning_pars_vertex>
#include <shadowmap_pars_vertex>
#include <logdepthbuf_pars_vertex>
#include <clipping_planes_pars_vertex>
void main() {
	#include <uv_vertex>
	#include <color_vertex>
	#include <morphinstance_vertex>
	#include <morphcolor_vertex>
	#include <batching_vertex>
	#include <beginnormal_vertex>
	#include <morphnormal_vertex>
	#include <skinbase_vertex>
	#include <skinnormal_vertex>
	#include <defaultnormal_vertex>
	#include <normal_vertex>
	#include <begin_vertex>
	#include <morphtarget_vertex>
	#include <skinning_vertex>
	#include <displacementmap_vertex>
	#include <project_vertex>
	#include <logdepthbuf_vertex>
	#include <clipping_planes_vertex>
	vViewPosition = - mvPosition.xyz;
	#include <worldpos_vertex>
	#include <shadowmap_vertex>
	#include <fog_vertex>
}`,x0=`#define TOON
uniform vec3 diffuse;
uniform vec3 emissive;
uniform float opacity;
#include <common>
#include <dithering_pars_fragment>
#include <color_pars_fragment>
#include <uv_pars_fragment>
#include <map_pars_fragment>
#include <alphamap_pars_fragment>
#include <alphatest_pars_fragment>
#include <alphahash_pars_fragment>
#include <aomap_pars_fragment>
#include <lightmap_pars_fragment>
#include <emissivemap_pars_fragment>
#include <gradientmap_pars_fragment>
#include <fog_pars_fragment>
#include <bsdfs>
#include <lights_pars_begin>
#include <normal_pars_fragment>
#include <lights_toon_pars_fragment>
#include <shadowmap_pars_fragment>
#include <bumpmap_pars_fragment>
#include <normalmap_pars_fragment>
#include <logdepthbuf_pars_fragment>
#include <clipping_planes_pars_fragment>
void main() {
	vec4 diffuseColor = vec4( diffuse, opacity );
	#include <clipping_planes_fragment>
	ReflectedLight reflectedLight = ReflectedLight( vec3( 0.0 ), vec3( 0.0 ), vec3( 0.0 ), vec3( 0.0 ) );
	vec3 totalEmissiveRadiance = emissive;
	#include <logdepthbuf_fragment>
	#include <map_fragment>
	#include <color_fragment>
	#include <alphamap_fragment>
	#include <alphatest_fragment>
	#include <alphahash_fragment>
	#include <normal_fragment_begin>
	#include <normal_fragment_maps>
	#include <emissivemap_fragment>
	#include <lights_toon_fragment>
	#include <lights_fragment_begin>
	#include <lights_fragment_maps>
	#include <lights_fragment_end>
	#include <aomap_fragment>
	vec3 outgoingLight = reflectedLight.directDiffuse + reflectedLight.indirectDiffuse + totalEmissiveRadiance;
	#include <opaque_fragment>
	#include <tonemapping_fragment>
	#include <colorspace_fragment>
	#include <fog_fragment>
	#include <premultiplied_alpha_fragment>
	#include <dithering_fragment>
}`,y0=`uniform float size;
uniform float scale;
#include <common>
#include <color_pars_vertex>
#include <fog_pars_vertex>
#include <morphtarget_pars_vertex>
#include <logdepthbuf_pars_vertex>
#include <clipping_planes_pars_vertex>
#ifdef USE_POINTS_UV
	varying vec2 vUv;
	uniform mat3 uvTransform;
#endif
void main() {
	#ifdef USE_POINTS_UV
		vUv = ( uvTransform * vec3( uv, 1 ) ).xy;
	#endif
	#include <color_vertex>
	#include <morphinstance_vertex>
	#include <morphcolor_vertex>
	#include <begin_vertex>
	#include <morphtarget_vertex>
	#include <project_vertex>
	gl_PointSize = size;
	#ifdef USE_SIZEATTENUATION
		bool isPerspective = isPerspectiveMatrix( projectionMatrix );
		if ( isPerspective ) gl_PointSize *= ( scale / - mvPosition.z );
	#endif
	#include <logdepthbuf_vertex>
	#include <clipping_planes_vertex>
	#include <worldpos_vertex>
	#include <fog_vertex>
}`,v0=`uniform vec3 diffuse;
uniform float opacity;
#include <common>
#include <color_pars_fragment>
#include <map_particle_pars_fragment>
#include <alphatest_pars_fragment>
#include <alphahash_pars_fragment>
#include <fog_pars_fragment>
#include <logdepthbuf_pars_fragment>
#include <clipping_planes_pars_fragment>
void main() {
	vec4 diffuseColor = vec4( diffuse, opacity );
	#include <clipping_planes_fragment>
	vec3 outgoingLight = vec3( 0.0 );
	#include <logdepthbuf_fragment>
	#include <map_particle_fragment>
	#include <color_fragment>
	#include <alphatest_fragment>
	#include <alphahash_fragment>
	outgoingLight = diffuseColor.rgb;
	#include <opaque_fragment>
	#include <tonemapping_fragment>
	#include <colorspace_fragment>
	#include <fog_fragment>
	#include <premultiplied_alpha_fragment>
}`,S0=`#include <common>
#include <batching_pars_vertex>
#include <fog_pars_vertex>
#include <morphtarget_pars_vertex>
#include <skinning_pars_vertex>
#include <logdepthbuf_pars_vertex>
#include <shadowmap_pars_vertex>
void main() {
	#include <batching_vertex>
	#include <beginnormal_vertex>
	#include <morphinstance_vertex>
	#include <morphnormal_vertex>
	#include <skinbase_vertex>
	#include <skinnormal_vertex>
	#include <defaultnormal_vertex>
	#include <begin_vertex>
	#include <morphtarget_vertex>
	#include <skinning_vertex>
	#include <project_vertex>
	#include <logdepthbuf_vertex>
	#include <worldpos_vertex>
	#include <shadowmap_vertex>
	#include <fog_vertex>
}`,M0=`uniform vec3 color;
uniform float opacity;
#include <common>
#include <fog_pars_fragment>
#include <bsdfs>
#include <lights_pars_begin>
#include <logdepthbuf_pars_fragment>
#include <shadowmap_pars_fragment>
#include <shadowmask_pars_fragment>
void main() {
	#include <logdepthbuf_fragment>
	gl_FragColor = vec4( color, opacity * ( 1.0 - getShadowMask() ) );
	#include <tonemapping_fragment>
	#include <colorspace_fragment>
	#include <fog_fragment>
	#include <premultiplied_alpha_fragment>
}`,b0=`uniform float rotation;
uniform vec2 center;
#include <common>
#include <uv_pars_vertex>
#include <fog_pars_vertex>
#include <logdepthbuf_pars_vertex>
#include <clipping_planes_pars_vertex>
void main() {
	#include <uv_vertex>
	vec4 mvPosition = modelViewMatrix[ 3 ];
	vec2 scale = vec2( length( modelMatrix[ 0 ].xyz ), length( modelMatrix[ 1 ].xyz ) );
	#ifndef USE_SIZEATTENUATION
		bool isPerspective = isPerspectiveMatrix( projectionMatrix );
		if ( isPerspective ) scale *= - mvPosition.z;
	#endif
	vec2 alignedPosition = ( position.xy - ( center - vec2( 0.5 ) ) ) * scale;
	vec2 rotatedPosition;
	rotatedPosition.x = cos( rotation ) * alignedPosition.x - sin( rotation ) * alignedPosition.y;
	rotatedPosition.y = sin( rotation ) * alignedPosition.x + cos( rotation ) * alignedPosition.y;
	mvPosition.xy += rotatedPosition;
	gl_Position = projectionMatrix * mvPosition;
	#include <logdepthbuf_vertex>
	#include <clipping_planes_vertex>
	#include <fog_vertex>
}`,T0=`uniform vec3 diffuse;
uniform float opacity;
#include <common>
#include <uv_pars_fragment>
#include <map_pars_fragment>
#include <alphamap_pars_fragment>
#include <alphatest_pars_fragment>
#include <alphahash_pars_fragment>
#include <fog_pars_fragment>
#include <logdepthbuf_pars_fragment>
#include <clipping_planes_pars_fragment>
void main() {
	vec4 diffuseColor = vec4( diffuse, opacity );
	#include <clipping_planes_fragment>
	vec3 outgoingLight = vec3( 0.0 );
	#include <logdepthbuf_fragment>
	#include <map_fragment>
	#include <alphamap_fragment>
	#include <alphatest_fragment>
	#include <alphahash_fragment>
	outgoingLight = diffuseColor.rgb;
	#include <opaque_fragment>
	#include <tonemapping_fragment>
	#include <colorspace_fragment>
	#include <fog_fragment>
}`,J={alphahash_fragment:qp,alphahash_pars_fragment:Yp,alphamap_fragment:Zp,alphamap_pars_fragment:$p,alphatest_fragment:Jp,alphatest_pars_fragment:Kp,aomap_fragment:jp,aomap_pars_fragment:Qp,batching_pars_vertex:em,batching_vertex:tm,begin_vertex:nm,beginnormal_vertex:im,bsdfs:sm,iridescence_fragment:rm,bumpmap_pars_fragment:om,clipping_planes_fragment:am,clipping_planes_pars_fragment:lm,clipping_planes_pars_vertex:cm,clipping_planes_vertex:um,color_fragment:hm,color_pars_fragment:fm,color_pars_vertex:dm,color_vertex:pm,common:mm,defaultnormal_vertex:gm,displacementmap_pars_vertex:_m,displacementmap_vertex:xm,emissivemap_fragment:ym,emissivemap_pars_fragment:vm,colorspace_fragment:Sm,colorspace_pars_fragment:Mm,envmap_fragment:bm,envmap_common_pars_fragment:Tm,envmap_pars_fragment:Em,envmap_pars_vertex:wm,envmap_physical_pars_fragment:Fm,envmap_vertex:Am,fog_vertex:Rm,fog_pars_vertex:Cm,fog_fragment:Pm,fog_pars_fragment:Im,gradientmap_pars_fragment:Nm,lightmap_pars_fragment:Lm,lights_lambert_fragment:Dm,lights_lambert_pars_fragment:Um,lights_pars_begin:Om,lights_toon_fragment:Bm,lights_toon_pars_fragment:km,lights_phong_fragment:zm,lights_phong_pars_fragment:Vm,lights_physical_fragment:Hm,lights_physical_pars_fragment:Gm,lights_fragment_begin:Wm,lights_fragment_maps:Xm,lights_fragment_end:qm,lightprobes_pars_fragment:Ym,logdepthbuf_fragment:Zm,logdepthbuf_pars_fragment:$m,logdepthbuf_pars_vertex:Jm,logdepthbuf_vertex:Km,map_fragment:jm,map_pars_fragment:Qm,map_particle_fragment:eg,map_particle_pars_fragment:tg,metalnessmap_fragment:ng,metalnessmap_pars_fragment:ig,morphinstance_vertex:sg,morphcolor_vertex:rg,morphnormal_vertex:og,morphtarget_pars_vertex:ag,morphtarget_vertex:lg,normal_fragment_begin:cg,normal_fragment_maps:ug,normal_pars_fragment:hg,normal_pars_vertex:fg,normal_vertex:dg,normalmap_pars_fragment:pg,clearcoat_normal_fragment_begin:mg,clearcoat_normal_fragment_maps:gg,clearcoat_pars_fragment:_g,iridescence_pars_fragment:xg,opaque_fragment:yg,packing:vg,premultiplied_alpha_fragment:Sg,project_vertex:Mg,dithering_fragment:bg,dithering_pars_fragment:Tg,roughnessmap_fragment:Eg,roughnessmap_pars_fragment:wg,shadowmap_pars_fragment:Ag,shadowmap_pars_vertex:Rg,shadowmap_vertex:Cg,shadowmask_pars_fragment:Pg,skinbase_vertex:Ig,skinning_pars_vertex:Ng,skinning_vertex:Lg,skinnormal_vertex:Dg,specularmap_fragment:Ug,specularmap_pars_fragment:Og,tonemapping_fragment:Fg,tonemapping_pars_fragment:Bg,transmission_fragment:kg,transmission_pars_fragment:zg,uv_pars_fragment:Vg,uv_pars_vertex:Hg,uv_vertex:Gg,worldpos_vertex:Wg,background_vert:Xg,background_frag:qg,backgroundCube_vert:Yg,backgroundCube_frag:Zg,cube_vert:$g,cube_frag:Jg,depth_vert:Kg,depth_frag:jg,distance_vert:Qg,distance_frag:e0,equirect_vert:t0,equirect_frag:n0,linedashed_vert:i0,linedashed_frag:s0,meshbasic_vert:r0,meshbasic_frag:o0,meshlambert_vert:a0,meshlambert_frag:l0,meshmatcap_vert:c0,meshmatcap_frag:u0,meshnormal_vert:h0,meshnormal_frag:f0,meshphong_vert:d0,meshphong_frag:p0,meshphysical_vert:m0,meshphysical_frag:g0,meshtoon_vert:_0,meshtoon_frag:x0,points_vert:y0,points_frag:v0,shadow_vert:S0,shadow_frag:M0,sprite_vert:b0,sprite_frag:T0},k={common:{diffuse:{value:new Ae(16777215)},opacity:{value:1},map:{value:null},mapTransform:{value:new q},alphaMap:{value:null},alphaMapTransform:{value:new q},alphaTest:{value:0}},specularmap:{specularMap:{value:null},specularMapTransform:{value:new q}},envmap:{envMap:{value:null},envMapRotation:{value:new q},reflectivity:{value:1},ior:{value:1.5},refractionRatio:{value:.98},dfgLUT:{value:null}},aomap:{aoMap:{value:null},aoMapIntensity:{value:1},aoMapTransform:{value:new q}},lightmap:{lightMap:{value:null},lightMapIntensity:{value:1},lightMapTransform:{value:new q}},bumpmap:{bumpMap:{value:null},bumpMapTransform:{value:new q},bumpScale:{value:1}},normalmap:{normalMap:{value:null},normalMapTransform:{value:new q},normalScale:{value:new oe(1,1)}},displacementmap:{displacementMap:{value:null},displacementMapTransform:{value:new q},displacementScale:{value:1},displacementBias:{value:0}},emissivemap:{emissiveMap:{value:null},emissiveMapTransform:{value:new q}},metalnessmap:{metalnessMap:{value:null},metalnessMapTransform:{value:new q}},roughnessmap:{roughnessMap:{value:null},roughnessMapTransform:{value:new q}},gradientmap:{gradientMap:{value:null}},fog:{fogDensity:{value:25e-5},fogNear:{value:1},fogFar:{value:2e3},fogColor:{value:new Ae(16777215)}},lights:{ambientLightColor:{value:[]},lightProbe:{value:[]},sunLights:{value:[],properties:{direction:{},color:{}}},sunLightShadows:{value:[],properties:{shadowIntensity:1,shadowBias:{},shadowNormalBias:{},shadowRadius:{},shadowMapSize:{}}},sunShadowMatrix:{value:[]},sunShadowCascade:{value:[]},directionalLights:{value:[],properties:{direction:{},color:{}}},directionalLightShadows:{value:[],properties:{shadowIntensity:1,shadowBias:{},shadowNormalBias:{},shadowRadius:{},shadowMapSize:{}}},directionalShadowMatrix:{value:[]},spotLights:{value:[],properties:{color:{},position:{},direction:{},distance:{},coneCos:{},penumbraCos:{},decay:{}}},spotLightShadows:{value:[],properties:{shadowIntensity:1,shadowBias:{},shadowNormalBias:{},shadowRadius:{},shadowMapSize:{}}},spotLightMap:{value:[]},spotLightMatrix:{value:[]},pointLights:{value:[],properties:{color:{},position:{},decay:{},distance:{}}},pointLightShadows:{value:[],properties:{shadowIntensity:1,shadowBias:{},shadowNormalBias:{},shadowRadius:{},shadowMapSize:{},shadowCameraNear:{},shadowCameraFar:{}}},pointShadowMatrix:{value:[]},hemisphereLights:{value:[],properties:{direction:{},skyColor:{},groundColor:{}}},rectAreaLights:{value:[],properties:{color:{},position:{},width:{},height:{}}},ltc_1:{value:null},ltc_2:{value:null},probesSH:{value:[]},probesMin:{value:[]},probesMax:{value:[]},probesResolution:{value:[]}},points:{diffuse:{value:new Ae(16777215)},opacity:{value:1},size:{value:1},scale:{value:1},map:{value:null},alphaMap:{value:null},alphaMapTransform:{value:new q},alphaTest:{value:0},uvTransform:{value:new q}},sprite:{diffuse:{value:new Ae(16777215)},opacity:{value:1},center:{value:new oe(.5,.5)},rotation:{value:0},map:{value:null},mapTransform:{value:new q},alphaMap:{value:null},alphaMapTransform:{value:new q},alphaTest:{value:0}}},Mu={basic:{uniforms:ze([k.common,k.specularmap,k.envmap,k.aomap,k.lightmap,k.fog]),vertexShader:J.meshbasic_vert,fragmentShader:J.meshbasic_frag},lambert:{uniforms:ze([k.common,k.specularmap,k.envmap,k.aomap,k.lightmap,k.emissivemap,k.bumpmap,k.normalmap,k.displacementmap,k.fog,k.lights,{emissive:{value:new Ae(0)},envMapIntensity:{value:1}}]),vertexShader:J.meshlambert_vert,fragmentShader:J.meshlambert_frag},phong:{uniforms:ze([k.common,k.specularmap,k.envmap,k.aomap,k.lightmap,k.emissivemap,k.bumpmap,k.normalmap,k.displacementmap,k.fog,k.lights,{emissive:{value:new Ae(0)},specular:{value:new Ae(1118481)},shininess:{value:30},envMapIntensity:{value:1}}]),vertexShader:J.meshphong_vert,fragmentShader:J.meshphong_frag},standard:{uniforms:ze([k.common,k.envmap,k.aomap,k.lightmap,k.emissivemap,k.bumpmap,k.normalmap,k.displacementmap,k.roughnessmap,k.metalnessmap,k.fog,k.lights,{emissive:{value:new Ae(0)},roughness:{value:1},metalness:{value:0},envMapIntensity:{value:1}}]),vertexShader:J.meshphysical_vert,fragmentShader:J.meshphysical_frag},toon:{uniforms:ze([k.common,k.aomap,k.lightmap,k.emissivemap,k.bumpmap,k.normalmap,k.displacementmap,k.gradientmap,k.fog,k.lights,{emissive:{value:new Ae(0)}}]),vertexShader:J.meshtoon_vert,fragmentShader:J.meshtoon_frag},matcap:{uniforms:ze([k.common,k.bumpmap,k.normalmap,k.displacementmap,k.fog,{matcap:{value:null}}]),vertexShader:J.meshmatcap_vert,fragmentShader:J.meshmatcap_frag},points:{uniforms:ze([k.points,k.fog]),vertexShader:J.points_vert,fragmentShader:J.points_frag},dashed:{uniforms:ze([k.common,k.fog,{scale:{value:1},dashSize:{value:1},totalSize:{value:2}}]),vertexShader:J.linedashed_vert,fragmentShader:J.linedashed_frag},depth:{uniforms:ze([k.common,k.displacementmap]),vertexShader:J.depth_vert,fragmentShader:J.depth_frag},normal:{uniforms:ze([k.common,k.bumpmap,k.normalmap,k.displacementmap,{opacity:{value:1}}]),vertexShader:J.meshnormal_vert,fragmentShader:J.meshnormal_frag},sprite:{uniforms:ze([k.sprite,k.fog]),vertexShader:J.sprite_vert,fragmentShader:J.sprite_frag},background:{uniforms:{uvTransform:{value:new q},t2D:{value:null},backgroundIntensity:{value:1}},vertexShader:J.background_vert,fragmentShader:J.background_frag},backgroundCube:{uniforms:{envMap:{value:null},backgroundBlurriness:{value:0},backgroundIntensity:{value:1},backgroundRotation:{value:new q}},vertexShader:J.backgroundCube_vert,fragmentShader:J.backgroundCube_frag},cube:{uniforms:{tCube:{value:null},tFlip:{value:-1},opacity:{value:1}},vertexShader:J.cube_vert,fragmentShader:J.cube_frag},equirect:{uniforms:{tEquirect:{value:null}},vertexShader:J.equirect_vert,fragmentShader:J.equirect_frag},distance:{uniforms:ze([k.common,k.displacementmap,{referencePosition:{value:new b},nearDistance:{value:1},farDistance:{value:1e3}}]),vertexShader:J.distance_vert,fragmentShader:J.distance_frag},shadow:{uniforms:ze([k.lights,k.fog,{color:{value:new Ae(0)},opacity:{value:1}}]),vertexShader:J.shadow_vert,fragmentShader:J.shadow_frag}};Mu.physical={uniforms:ze([Mu.standard.uniforms,{clearcoat:{value:0},clearcoatMap:{value:null},clearcoatMapTransform:{value:new q},clearcoatNormalMap:{value:null},clearcoatNormalMapTransform:{value:new q},clearcoatNormalScale:{value:new oe(1,1)},clearcoatRoughness:{value:0},clearcoatRoughnessMap:{value:null},clearcoatRoughnessMapTransform:{value:new q},diffuseRoughness:{value:0},diffuseRoughnessMap:{value:null},diffuseRoughnessMapTransform:{value:new q},dispersion:{value:0},retroreflectivity:{value:0},iridescence:{value:0},iridescenceMap:{value:null},iridescenceMapTransform:{value:new q},iridescenceIOR:{value:1.3},iridescenceThicknessMinimum:{value:100},iridescenceThicknessMaximum:{value:400},iridescenceThicknessMap:{value:null},iridescenceThicknessMapTransform:{value:new q},sheen:{value:0},sheenColor:{value:new Ae(0)},sheenColorMap:{value:null},sheenColorMapTransform:{value:new q},sheenRoughness:{value:1},sheenRoughnessMap:{value:null},sheenRoughnessMapTransform:{value:new q},transmission:{value:0},transmissionMap:{value:null},transmissionMapTransform:{value:new q},transmissionSamplerSize:{value:new oe},transmissionSamplerMap:{value:null},thickness:{value:0},thicknessMap:{value:null},thicknessMapTransform:{value:new q},attenuationDistance:{value:0},attenuationColor:{value:new Ae(0)},specularColor:{value:new Ae(1,1,1)},specularColorMap:{value:null},specularColorMapTransform:{value:new q},specularIntensity:{value:1},specularIntensityMap:{value:null},specularIntensityMapTransform:{value:new q},anisotropyVector:{value:new oe},anisotropyMap:{value:null},anisotropyMapTransform:{value:new q}}]),vertexShader:J.meshphysical_vert,fragmentShader:J.meshphysical_frag};var E0=new q;E0.set(-1,0,0,0,1,0,0,0,1);var JT={[_a]:"LINEAR_TONE_MAPPING",[xa]:"REINHARD_TONE_MAPPING",[ya]:"CINEON_TONE_MAPPING",[va]:"ACES_FILMIC_TONE_MAPPING",[Ma]:"AGX_TONE_MAPPING",[ba]:"NEUTRAL_TONE_MAPPING",[Sa]:"CUSTOM_TONE_MAPPING"};var KT=new Float32Array(16),jT=new Float32Array(9),QT=new Float32Array(4);var e1={[_a]:"Linear",[xa]:"Reinhard",[ya]:"Cineon",[va]:"ACESFilmic",[Ma]:"AgX",[ba]:"Neutral",[Sa]:"Custom"};var t1={[tu]:"SHADOWMAP_TYPE_PCF",[nu]:"SHADOWMAP_TYPE_VSM"};var n1={[ou]:"ENVMAP_MODE_REFRACTION"};var i1={[iu]:"ENVMAP_BLENDING_MULTIPLY",[su]:"ENVMAP_BLENDING_MIX",[ru]:"ENVMAP_BLENDING_ADD"};var w0=new q;w0.set(-1,0,0,0,1,0,0,0,1);var s1=new Uint16Array([12469,15057,12620,14925,13266,14620,13807,14376,14323,13990,14545,13625,14713,13328,14840,12882,14931,12528,14996,12233,15039,11829,15066,11525,15080,11295,15085,10976,15082,10705,15073,10495,13880,14564,13898,14542,13977,14430,14158,14124,14393,13732,14556,13410,14702,12996,14814,12596,14891,12291,14937,11834,14957,11489,14958,11194,14943,10803,14921,10506,14893,10278,14858,9960,14484,14039,14487,14025,14499,13941,14524,13740,14574,13468,14654,13106,14743,12678,14818,12344,14867,11893,14889,11509,14893,11180,14881,10751,14852,10428,14812,10128,14765,9754,14712,9466,14764,13480,14764,13475,14766,13440,14766,13347,14769,13070,14786,12713,14816,12387,14844,11957,14860,11549,14868,11215,14855,10751,14825,10403,14782,10044,14729,9651,14666,9352,14599,9029,14967,12835,14966,12831,14963,12804,14954,12723,14936,12564,14917,12347,14900,11958,14886,11569,14878,11247,14859,10765,14828,10401,14784,10011,14727,9600,14660,9289,14586,8893,14508,8533,15111,12234,15110,12234,15104,12216,15092,12156,15067,12010,15028,11776,14981,11500,14942,11205,14902,10752,14861,10393,14812,9991,14752,9570,14682,9252,14603,8808,14519,8445,14431,8145,15209,11449,15208,11451,15202,11451,15190,11438,15163,11384,15117,11274,15055,10979,14994,10648,14932,10343,14871,9936,14803,9532,14729,9218,14645,8742,14556,8381,14461,8020,14365,7603,15273,10603,15272,10607,15267,10619,15256,10631,15231,10614,15182,10535,15118,10389,15042,10167,14963,9787,14883,9447,14800,9115,14710,8665,14615,8318,14514,7911,14411,7507,14279,7198,15314,9675,15313,9683,15309,9712,15298,9759,15277,9797,15229,9773,15166,9668,15084,9487,14995,9274,14898,8910,14800,8539,14697,8234,14590,7790,14479,7409,14367,7067,14178,6621,15337,8619,15337,8631,15333,8677,15325,8769,15305,8871,15264,8940,15202,8909,15119,8775,15022,8565,14916,8328,14804,8009,14688,7614,14569,7287,14448,6888,14321,6483,14088,6171,15350,7402,15350,7419,15347,7480,15340,7613,15322,7804,15287,7973,15229,8057,15148,8012,15046,7846,14933,7611,14810,7357,14682,7069,14552,6656,14421,6316,14251,5948,14007,5528,15356,5942,15356,5977,15353,6119,15348,6294,15332,6551,15302,6824,15249,7044,15171,7122,15070,7050,14949,6861,14818,6611,14679,6349,14538,6067,14398,5651,14189,5311,13935,4958,15359,4123,15359,4153,15356,4296,15353,4646,15338,5160,15311,5508,15263,5829,15188,6042,15088,6094,14966,6001,14826,5796,14678,5543,14527,5287,14377,4985,14133,4586,13869,4257,15360,1563,15360,1642,15358,2076,15354,2636,15341,3350,15317,4019,15273,4429,15203,4732,15105,4911,14981,4932,14836,4818,14679,4621,14517,4386,14359,4156,14083,3795,13808,3437,15360,122,15360,137,15358,285,15355,636,15344,1274,15322,2177,15281,2765,15215,3223,15120,3451,14995,3569,14846,3567,14681,3466,14511,3305,14344,3121,14037,2800,13753,2467,15360,0,15360,1,15359,21,15355,89,15346,253,15325,479,15287,796,15225,1148,15133,1492,15008,1749,14856,1882,14685,1886,14506,1783,14324,1608,13996,1398,13702,1183]);var an=Math.PI*2,ln=(i,e,t)=>i<e?e:i>t?t:i,xt=(i,e,t)=>i+(e-i)*t,Ve=(i=1,e)=>e===void 0?Math.random()*i:i+Math.random()*(e-i),Ht=i=>i[Math.random()*i.length|0],wt=(i,e)=>{let t=(e-i)%an;return t>Math.PI&&(t-=an),t<-Math.PI&&(t+=an),t},Tr=i=>(i=Math.max(0,Math.ceil(i)),(i/60|0)+":"+String(i%60).padStart(2,"0")),_e=(i,e)=>Math.sqrt(i*i+e*e);var Er={N:10,C:12,H:4.2,T:1,CEIL:10,OUTER:1,P:4.8};function bu(i,e,t,n,s,r){let o=new nn(n,s,r);o.translate(i,e+s/2,t);let a=o.index.array,l=[],c=[];for(let d of o.groups){if(d.materialIndex===3)continue;let p=d.materialIndex===2?c:l;for(let m=d.start;m<d.start+d.count;m++)p.push(a[m])}let u=d=>{let p=o.clone();return p.setIndex(d),p.clearGroups(),p.toNonIndexed()},f=u(l),h=u(c);return o.dispose(),{side:f,top:h}}function Na(i,e){let t=i.attributes.position,n=i.attributes.normal,s=i.attributes.uv,r=new Float32Array(t.count*3);for(let o=0;o<t.count;o++){let a=t.getX(o),l=t.getY(o),c=t.getZ(o),u=Math.abs(n.getX(o)),f=Math.abs(n.getZ(o)),h=1;if(e==="side"){s.setXY(o,(u>f?c:a)/2.25,l/2.25);let d=Math.min(1,Math.max(0,l/3.4));h=.62+.38*d*d*(3-2*d)}else if(e==="paper"){s.setXY(o,(u>f?c:a)/3.7,l/3.48);let d=Math.min(1,Math.max(0,l/4));h=.7+.3*d*d*(3-2*d)}else e==="top"?(s.setXY(o,a/2,c/2),h=.9):e==="floor"?s.setXY(o,(a-Er.P/2)/Er.P+.5,(c-Er.P/2)/Er.P+.5):(s.setXY(o,(u>f?c:a)/1.2,l/1.2),h=.8+.2*Math.min(1,l/2));r[o*3]=r[o*3+1]=r[o*3+2]=h}return i.setAttribute("color",new Pe(r,3)),i}var at=(i=0,e=0,t=0)=>new b(i,e,t),Pn={W:96,D:72,H:11.6,OFF:37,T:1,WALL:5.5,CEIL:14.5},A0=[[-48,19.8,-35,21],[-24,18.5,-22.8,36],[-12,22.8,-1,24],[-4,13.5,-1.3,22.8],[10,21,11.3,36],[24,22.75,36,24],[34.75,13.5,36,22.75],[-36,7.7,-22,9],[-36,-7.5,-34.65,7.7],[-23,.3,-22,7.7],[-11,.9,-7.4,4.5],[6,-.3,9.6,3.3],[19.5,-1.5,22.5,12],[22.5,-1.5,35.5,1.5],[-48,-19.4,-33,-18],[-22.5,-14.25,-19.75,-11.5],[-21.1,-25,-19.75,-14.25],[-9.5,-13.5,6,-11.5],[-9.5,-24,-7.5,-13.5],[15.75,-24,18.75,-11.5],[18.75,-13,24,-11.5],[35.25,-14.25,48,-13],[35.25,-26,36.5,-14.25],[-35.5,-36,-34,-29.5],[2,-36,3.25,-25]],Rn=[{x:0,z:-Pn.OFF,rot:0},{x:0,z:Pn.OFF,rot:Math.PI}],Cn=(i,e,t)=>i.rot?[i.x-e,i.z-t]:[i.x+e,i.z+t],R0=[["pod",-27,-5,2.8],["stack",14,-6],["pod",-8,30,3],["stack",3,31],["loft",22,30],["stack",-42,-27],["pod",-28,-28,2.7],["stack",9,-30],["pod",42,5,3.1],["loft",27,-20],["stack",-30,14],["stack",-42,8],["tower",-14,-30],["stack",42,30],["pod",-42,-6,2.9]],Tu=[-.7,2.2],C0=[[-44,30],[44,-32]],P0=[[-30,-32],[31,5],[-16,12],[14,16],[40,-20]];function Eu(){let{T:i}=Pn,e=Pn.W/2,t=Pn.OFF*2,n=Pn.CEIL,s=Pn.WALL,r={},o={},a=[],l=[],c=[],u={monkey:[],monster:[],gun:[],coin:[],task:[],exit:[]},f=(L,U,F)=>(L[U]=L[U]||[]).push(F);function h(L,U,F,D,O,B,z="l0paper",W={}){if(D<=.01||B<=.01||O<=.01)return;if(W.collide!==!1){let bt=new nn(D,O,B).toNonIndexed();bt.translate(L,U+O/2,F);let Tt=new _t;Tt.setAttribute("position",bt.attributes.position),a.push(Tt)}if(W.visual===!1)return;let le=W.bag||r,{side:te,top:Be}=bu(L,U,F,D,O,B);if(f(le,z,Na(te,z==="carpet"?"floor":z==="cardboard"?"prop":z==="l0paper"?"paper":z==="l0base"?"prop":"side")),W.noTop){Be.dispose();return}let Ce=W.top||(z==="carpet"?"carpet":z==="cardboard"?"cardboard":"wallTop");f(le,Ce,Na(Be,Ce==="carpet"?"floor":Ce==="cardboard"?"prop":"top"))}let d=(L,U,F,D,O=0,B=n)=>{h(L,O,U,F,B,D,"l0paper",{noTop:!0}),O<.01&&h(L,0,U,F+.06,.16,D+.06,"l0base",{collide:!1,noTop:!0})},p=[];for(let L of Rn)for(let[U,F,D,O]of A0){let[B,z]=Cn(L,U,F),[W,le]=Cn(L,D,O),te=Math.min(B,W),Be=Math.max(B,W),ht=Math.min(z,le),Ce=Math.max(z,le);h((te+Be)/2,0,(ht+Ce)/2,Be-te,s,Ce-ht,"l0paper",{bag:o,noTop:!0}),h((te+Be)/2,s-.12,(ht+Ce)/2,Be-te+.1,.12,Ce-ht+.1,"l0base",{collide:!1,top:"wallCap"}),p.push([te,ht,Be,Ce])}let m=4.8,g=4.4,_=i,x=[{side:"n",x:20},{side:"s",x:-20}];d(-e-_/2,0,_,2*t+2*_),d(e+_/2,0,_,2*t+2*_);for(let L of x){let U=L.side==="n"?-1:1,F=U*(t+_/2),D=L.x,O=(W,le,te=0,Be=n)=>d((W+le)/2,F,le-W,_,te,Be);O(-e,D-g/2),O(D+g/2,e),O(D-g/2,D+g/2,m,n-m);let B=at(0,0,U);u.exit.push({p:at(D,0,F),out:B,w:g});let z=F+U*(_/2+3);h(D-g/2-.5,0,z,1,n,6,"exitWall",{noTop:!0}),h(D+g/2+.5,0,z,1,n,6,"exitWall",{noTop:!0}),h(D,0,F+U*(_/2+6.5),g+2,n,1,"exitWall",{noTop:!0}),h(D,-1,z,g+2,1,7,"carpet",{collide:!1}),l.push({type:"exitLight",p:at(D,n-.05,z)}),c.push([D-g/2-1,z-3.5,D+g/2+1,z+3.5,n])}let v=[-38,-17,3,30],y=7,S=(L,U)=>{d(L,0,U,2,0,s),h(L,s-.12,0,U+.1,.12,2.1,"l0base",{collide:!1,top:"wallCap"})},A=-e;for(let L of v)S((A+L-y/2)/2,L-y/2-A),A=L+y/2;S((A+e)/2,e-A),h(0,-1,0,2*e,1,2,"carpet",{collide:!1}),c.push([-e,-1,e,1,n]),h(0,n,0,2*e+2*_,.5,2*t+2*_,"carpet",{visual:!1}),h(0,-1,0,2*e+2*_,1,2*t+2*_,"carpet",{visual:!1}),h(0,-1,0,2*e,1,2*t,"carpet",{collide:!1,bag:o});let T=(L,U,F,D,O=1)=>p.every(([B,z,W,le])=>Math.max(B-(L+F/2),L-F/2-W,z-(U+D/2),U-D/2-le)>=O)&&Math.abs(L)+F/2<=e-O&&Math.abs(U)+D/2<=t-O&&Math.abs(U)-D/2>=1+O,M=(L,U,F,D,O,B,z)=>{h(L,U,F,D,O,B,z),U<.1&&p.push([L-D/2,F-B/2,L+D/2,F+B/2])},E=[];for(let L of Rn)for(let[U,F,D,O]of R0){let[B,z]=Cn(L,F,D),W=L.rot?-1:1;if(U==="pod"){if(!T(B-W*.65,z,4,2.6)){E.push(U+"@"+F+","+D);continue}M(B,0,z,2.6,O,2.6,"partition"),M(B-W*1.95,0,z,1.3,1.3,1.3,"cardboard")}else if(U==="loft"){if(!T(B-W*.6,z,6.2,5)){E.push(U+"@"+F+","+D);continue}M(B,0,z,5,3.5,5,"partition"),M(B-W*3.15,0,z,1.3,1.2,1.3,"cardboard"),h(B-W*3.05,1.2,z,1.1,.9,1.1,"cardboard"),u.gun.push(at(B,3.55,z))}else if(U==="tower"){if(!T(B-W*.7,z,4.4,3)){E.push(U+"@"+F+","+D);continue}M(B,0,z,3,5.2,3,"partition"),M(B-W*2.2,0,z,1.4,1.6,1.4,"cardboard"),h(B-W*2.1,1.6,z,1.2,1.4,1.2,"cardboard")}else{if(!T(B+W*.4,z,3,1.6)){E.push(U+"@"+F+","+D);continue}M(B,0,z,1.4,1.1,1.4,"cardboard"),h(B+.08,1.1,z-.06,1.1,.9,1.1,"cardboard"),M(B+W*1.1,0,z,.8,.8,.8,"cardboard")}}let[w,P]=Cn(Rn[0],...Tu);for(let L=0;L<10;L++){let U=L/10*Math.PI*2;u.monkey.push(at(w+Math.cos(U)*2.6,.1,P+Math.sin(U)*2.6))}let[R,C]=Cn(Rn[1],...Tu);u.monster.push(at(R,.1,C));for(let L of Rn)for(let[U,F]of C0){let[D,O]=Cn(L,U,F);u.task.push(at(D,0,O))}for(let L of Rn)for(let[U,F]of P0){let[D,O]=Cn(L,U,F);u.gun.push(at(D,0,O))}let N=t+8,I=e+8;return{parts:r,fallback:o,coll:a,markers:u,deco:l,panels:[],ceilRects:c,ceil:n,look:"backrooms",name:"T\u1EA7ng 0",l0:{copies:Rn,skipped:E,wall:s},climbMax:8,play:new K(at(-I,-1,-N),at(I,n+1,N)),bounds:new K(at(-I,-1,-N),at(I,n+.5,N))}}var fi=Math.pow(2,-24),ls=Symbol("SKIP_GENERATION"),wr={strategy:0,maxDepth:40,targetLeafSize:10,useSharedArrayBuffer:!1,setBoundingBox:!0,onProgress:null,indirect:!1,verbose:!0,range:null,[ls]:!1};function se(i,e,t){return t.min.x=e[i],t.min.y=e[i+1],t.min.z=e[i+2],t.max.x=e[i+3],t.max.y=e[i+4],t.max.z=e[i+5],t}function cs(i){let e=-1,t=-1/0;for(let n=0;n<3;n++){let s=i[n+3]-i[n];s>t&&(t=s,e=n)}return e}function La(i,e,t){for(let n=0;n<3;n++){let s=e[i+2*n],r=e[i+2*n+1],o=s-r,a=s+r;o<t[n]&&(t[n]=o),a>t[n+3]&&(t[n+3]=a)}}function Ar(i){let e=i[3]-i[0],t=i[4]-i[1],n=i[5]-i[2];return 2*(e*t+t*n+n*e)}function j(i,e){return e[i+15]===65535}function ne(i,e){return e[i+6]}function ie(i,e){return e[i+14]}function Q(i){return i+8}function ee(i,e){let t=e[i+6];return i+t*8}function di(i,e){return e[i+7]}function Rr(i,e,t,n,s){let r=1/0,o=1/0,a=1/0,l=-1/0,c=-1/0,u=-1/0,f=1/0,h=1/0,d=1/0,p=-1/0,m=-1/0,g=-1/0,_=i.offset||0;for(let x=(e-_)*6,v=(e+t-_)*6;x<v;x+=6){let y=i[x+0],S=i[x+1],A=y-S,T=y+S;A<r&&(r=A),T>l&&(l=T),y<f&&(f=y),y>p&&(p=y);let M=i[x+2],E=i[x+3],w=M-E,P=M+E;w<o&&(o=w),P>c&&(c=P),M<h&&(h=M),M>m&&(m=M);let R=i[x+4],C=i[x+5],N=R-C,I=R+C;N<a&&(a=N),I>u&&(u=I),R<d&&(d=R),R>g&&(g=R)}n[0]=r,n[1]=o,n[2]=a,n[3]=l,n[4]=c,n[5]=u,s[0]=f,s[1]=h,s[2]=d,s[3]=p,s[4]=m,s[5]=g}var Rt=8,Ua=8,Da=new Int32Array(Rt),At=new Float32Array(Rt*6),pi=new Float32Array(Rt*6),yt=new Float32Array(6),Cr=new Float32Array(6),cn=new Int32Array(Ua),Au=new Float32Array(Ua*6);function L0(i,e,t,n){for(let s=0;s<3;s++){let r=e[i+2*s],o=e[i+2*s+1],a=r-o,l=r+o;a<t[n+s]&&(t[n+s]=a),l>t[n+s+3]&&(t[n+s+3]=l)}}function Ru(i,e){let t=i[e+3]-i[e],n=i[e+4]-i[e+1],s=i[e+5]-i[e+2];return 2*(t*n+n*s+s*t)}function Cu(i,e,t,n,s,r){let o=-1,a=0;if(r===0)o=cs(e),o!==-1&&(a=(e[o]+e[o+3])/2);else if(r===1)o=cs(i),o!==-1&&(a=D0(t,n,s,o));else if(r===2){let l=Ar(i),c=1.25*s,u=t.offset||0,f=(n-u)*6,h=(n+s-u)*6;for(let d=0;d<3;d++){let p=e[d],_=(e[d+3]-p)/Rt;if(s<Ua){for(let x=0;x<s;x++){let v=f+x*6,y=t[v+2*d],S=x;for(;S>0&&t[cn[S-1]+2*d]>y;)cn[S]=cn[S-1],S--;cn[S]=v}for(let x=0;x<3;x++)yt[x]=1/0,yt[x+3]=-1/0,Cr[x]=1/0,Cr[x+3]=-1/0;for(let x=s-1;x>=0;x--)La(cn[x],t,Cr),Au.set(Cr,x*6);for(let x=0;x<s-1;x++){La(cn[x],t,yt);let v=t[cn[x+1]+2*d];if(t[cn[x]+2*d]===v)continue;let y=x+1,S=s-y,A=Ar(yt)/l,T=Ru(Au,y*6)/l,M=1+1.25*(A*y+T*S);M<c&&(o=d,c=M,a=v)}}else{for(let y=0;y<Rt;y++){Da[y]=0;for(let S=0;S<3;S++)At[y*6+S]=1/0,At[y*6+S+3]=-1/0}for(let y=f;y<h;y+=6){let T=~~((t[y+2*d]-p)/_);T>=Rt&&(T=Rt-1),Da[T]++,L0(y,t,At,T*6)}let x=(Rt-1)*6;for(let y=0;y<6;y++)pi[x+y]=At[x+y];for(let y=Rt-2;y>=0;y--){let S=y*6,A=S+6;for(let T=0;T<3;T++)pi[S+T]=Math.min(At[S+T],pi[A+T]),pi[S+T+3]=Math.max(At[S+T+3],pi[A+T+3])}let v=0;for(let y=0;y<Rt-1;y++){let S=y*6,A=Da[y];if(A!==0)for(let P=0;P<3;P++)v===0?(yt[P]=At[S+P],yt[P+3]=At[S+P+3]):(yt[P]=Math.min(yt[P],At[S+P]),yt[P+3]=Math.max(yt[P+3],At[S+P+3]));v+=A;let T=0,M=0;v!==0&&(T=Ar(yt)/l);let E=s-v;E!==0&&(M=Ru(pi,S+6)/l);let w=1+1.25*(T*v+M*E);w<c&&(o=d,c=w,a=p+_+y*_)}}}}else typeof r=="function"?{axis:o,pos:a}=r(i,e,t,n,s,t.offset):console.warn(`BVH: Invalid build strategy value ${r} used.`);return{axis:o,pos:a}}function D0(i,e,t,n){let s=0,r=i.offset;for(let o=e,a=e+t;o<a;o++)s+=i[(o-r)*6+n*2];return s/t}function Pu(i,e,t,n,s,r){let o=n,a=n+s-1,l=r.pos,c=r.axis*2,u=t.offset||0;for(;;){for(;o<=a&&t[(o-u)*6+c]<l;)o++;for(;o<=a&&t[(a-u)*6+c]>=l;)a--;if(o<a){for(let f=0;f<e;f++){let h=i[o*e+f];i[o*e+f]=i[a*e+f],i[a*e+f]=h}for(let f=0;f<6;f++){let h=o-u,d=a-u,p=t[h*6+f];t[h*6+f]=t[d*6+f],t[d*6+f]=p}o++,a--}else return o}}var U0=Math.pow(2,32),mi=new Float32Array(6),Pr=new Float32Array(6);function O0(i,e,t,n,s,r){let{maxDepth:o,verbose:a,targetLeafSize:l,_strictLeafSize:c=1/0,strategy:u,onProgress:f,useSharedArrayBuffer:h=!1}=s,d=i.primitiveBuffer,p=i.primitiveBufferStride,m=h?SharedArrayBuffer:ArrayBuffer,g=new m(32*Math.max(1,2*Math.ceil(n)-1)),_=new Float32Array(g),x=new Uint32Array(g),v=new Uint16Array(g),y=0,S=!1;return Rr(e,t,n,mi,Pr),M(t,n,0),g.slice(0,y*32);function A(E){f&&f((E-r.offset)/r.count)}function T(E,w,P){let R=E*2;x[E+6]=w,v[R+14]=P,v[R+15]=65535,A(w+P)}function M(E,w,P){let R=y++,C=R*8;_.set(mi,C),!S&&P>=o&&(S=!0,a&&console.warn(`BVH: Max depth of ${o} reached when generating BVH. Consider increasing maxDepth.`));let N=w>c;if(w<=l&&!N||P>=o){T(C,E,w);return}let I=Cu(mi,Pr,e,E,w,u),L=I.axis===-1?-1:Pu(d,p,e,E,w,I);if(I.axis===-1||L===E||L===E+w){if(!N){T(C,E,w);return}I.axis=Math.max(0,cs(mi)),L=E+Math.max(1,Math.floor(w/2))}x[C+7]=I.axis;let U=L-E;Rr(e,E,U,mi,Pr),M(E,U,P+1);let F=y-R;if(F>U0)throw new Error("MeshBVH: Cannot store relative child node offset greater than 32 bits.");x[C+6]=F;let D=w-U;Rr(e,L,D,mi,Pr),M(L,D,P+1)}}function Iu(i,e){let t=i.getRootRanges(e.range),n=t[0],s=t[t.length-1],r={offset:n.offset,count:s.offset+s.count-n.offset},o=new Float32Array(6*r.count);o.offset=r.offset,i.computePrimitiveBounds(r.offset,r.count,o),i._roots=t.map(a=>O0(i,o,a.offset,a.count,e,r))}var un=class{constructor(e){this._getNewPrimitive=e,this._primitives=[]}getPrimitive(){let e=this._primitives;return e.length===0?this._getNewPrimitive():e.pop()}releasePrimitive(e){this._primitives.push(e)}};var Oa=class{constructor(){this.float32Array=null,this.uint16Array=null,this.uint32Array=null;let e=[],t=null;this.setBuffer=n=>{t&&e.push(t),t=n,this.float32Array=new Float32Array(n),this.uint16Array=new Uint16Array(n),this.uint32Array=new Uint32Array(n)},this.clearBuffer=()=>{t=null,this.float32Array=null,this.uint16Array=null,this.uint32Array=null,e.length!==0&&this.setBuffer(e.pop())}}},$=new Oa;var hn,_i,gi=[],Ir=new un(()=>new K);function Nu(i,e,t,n,s,r){hn=Ir.getPrimitive(),_i=Ir.getPrimitive(),gi.push(hn,_i),$.setBuffer(i._roots[e]);let o=Fa(0,i.geometry,t,n,s,r);$.clearBuffer(),Ir.releasePrimitive(hn),Ir.releasePrimitive(_i),gi.pop(),gi.pop();let a=gi.length;return a>0&&(_i=gi[a-1],hn=gi[a-2]),o}function Fa(i,e,t,n,s=null,r=0,o=0){let{float32Array:a,uint16Array:l,uint32Array:c}=$,u=i*2;if(j(u,l)){let h=ne(i,c),d=ie(u,l);return se(i,a,hn),n(h,d,!1,o,r+i/8,hn)}else{let w=function(R){let{uint16Array:C,uint32Array:N}=$,I=R*2;for(;!j(I,C);)R=Q(R),I=R*2;return ne(R,N)},P=function(R){let{uint16Array:C,uint32Array:N}=$,I=R*2;for(;!j(I,C);)R=ee(R,N),I=R*2;return ne(R,N)+ie(I,C)},h=Q(i),d=ee(i,c),p=h,m=d,g,_,x,v;if(s&&(x=hn,v=_i,se(p,a,x),se(m,a,v),g=s(x),_=s(v),_<g)){p=d,m=h;let R=g;g=_,_=R,x=v}x||(x=hn,se(p,a,x));let y=j(p*2,l),S=t(x,y,g,o+1,r+p/8),A;if(S===2){let R=w(p),N=P(p)-R;A=n(R,N,!0,o+1,r+p/8,x)}else A=S&&Fa(p,e,t,n,s,r,o+1);if(A)return!0;v=_i,se(m,a,v);let T=j(m*2,l),M=t(v,T,_,o+1,r+m/8),E;if(M===2){let R=w(m),N=P(m)-R;E=n(R,N,!0,o+1,r+m/8,v)}else E=M&&Fa(m,e,t,n,s,r,o+1);return!!E}}var us=new $.constructor,Nr=new $.constructor,fn=new un(()=>new K),xi=new K,yi=new K,ka=new K,za=new K,Va=!1;function Lu(i,e,t,n){if(Va)throw new Error("MeshBVH: Recursive calls to bvhcast not supported.");Va=!0;let s=i._roots,r=e._roots,o,a=0,l=0,c=new he().copy(t).invert();for(let u=0,f=s.length;u<f;u++){us.setBuffer(s[u]),l=0;let h=fn.getPrimitive();se(0,us.float32Array,h),h.applyMatrix4(c);for(let d=0,p=r.length;d<p&&(Nr.setBuffer(r[d]),o=vt(0,0,t,c,n,a,l,0,0,h),Nr.clearBuffer(),l+=r[d].byteLength/32,!o);d++);if(fn.releasePrimitive(h),us.clearBuffer(),a+=s[u].byteLength/32,o)break}return Va=!1,o}function vt(i,e,t,n,s,r=0,o=0,a=0,l=0,c=null,u=!1){let f,h;u?(f=Nr,h=us):(f=us,h=Nr);let d=f.float32Array,p=f.uint32Array,m=f.uint16Array,g=h.float32Array,_=h.uint32Array,x=h.uint16Array,v=i*2,y=e*2,S=j(v,m),A=j(y,x),T=!1;if(A&&S)u?T=s(ne(e,_),ie(e*2,x),ne(i,p),ie(i*2,m),l,o+e/8,a,r+i/8):T=s(ne(i,p),ie(i*2,m),ne(e,_),ie(e*2,x),a,r+i/8,l,o+e/8);else if(A){let M=fn.getPrimitive();se(e,g,M),M.applyMatrix4(t);let E=Q(i),w=ee(i,p);se(E,d,xi),se(w,d,yi);let P=M.intersectsBox(xi),R=M.intersectsBox(yi);T=P&&vt(e,E,n,t,s,o,r,l,a+1,M,!u)||R&&vt(e,w,n,t,s,o,r,l,a+1,M,!u),fn.releasePrimitive(M)}else{let M=Q(e),E=ee(e,_);se(M,g,ka),se(E,g,za);let w=c.intersectsBox(ka),P=c.intersectsBox(za);if(w&&P)T=vt(i,M,t,n,s,r,o,a,l+1,c,u)||vt(i,E,t,n,s,r,o,a,l+1,c,u);else if(w)if(S)T=vt(i,M,t,n,s,r,o,a,l+1,c,u);else{let R=fn.getPrimitive();R.copy(ka).applyMatrix4(t);let C=Q(i),N=ee(i,p);se(C,d,xi),se(N,d,yi);let I=R.intersectsBox(xi),L=R.intersectsBox(yi);T=I&&vt(M,C,n,t,s,o,r,l,a+1,R,!u)||L&&vt(M,N,n,t,s,o,r,l,a+1,R,!u),fn.releasePrimitive(R)}else if(P)if(S)T=vt(i,E,t,n,s,r,o,a,l+1,c,u);else{let R=fn.getPrimitive();R.copy(za).applyMatrix4(t);let C=Q(i),N=ee(i,p);se(C,d,xi),se(N,d,yi);let I=R.intersectsBox(xi),L=R.intersectsBox(yi);T=I&&vt(E,C,n,t,s,o,r,l,a+1,R,!u)||L&&vt(E,N,n,t,s,o,r,l,a+1,R,!u),fn.releasePrimitive(R)}}return T}var Lr=new class{constructor(){let i=null,e=null,t=null,n=!1;this.root=null,this.buffer=null,this.uint32Array=null,this.uint16Array=null,this.setBVH=(r,o)=>{if(n)throw new Error("BVHTraversalHelper: cannot call setBVH during an active traversal.");this.root=o,this.buffer=i=r._roots[o],this.uint16Array=t=new Uint16Array(i),this.uint32Array=e=new Uint32Array(i)},this.reset=()=>{this.root=null,this.buffer=i=null,this.uint16Array=t=null,this.uint32Array=e=null},this.getRangeStart=r=>{let o=r*2;for(;!j(o,t);)r=Q(r),o=r*2;return ne(r,e)},this.getRangeEnd=r=>{let o=r*2;for(;!j(o,t);)r=ee(r,e),o=r*2;return ne(r,e)+ie(o,t)};let s=(r,o,a)=>{let l=o*2,c=j(l,t);if(!r(a,c,o)&&!c){let f=Q(o),h=ee(o,e);s(r,f,a+1),s(r,h,a+1)}};this.traverseBuffer=r=>{if(n)throw new Error("BVHTraversalHelper: cannot start a traversal during an active traversal.");n=!0;try{s(r,0,0)}finally{n=!1}},this.traverse=r=>{this.traverseBuffer((o,a,l)=>{if(a){let c=l*2,u=e[l+6],f=t[c+14];return r(o,a,new Float32Array(i,l*4,6),u,f)}else{let c=di(l,e);return r(o,a,new Float32Array(i,l*4,6),c)}})}}};var Du="0.10.1";var Uu=new K,vi=new Float32Array(6);typeof window<"u"&&(window.__THREE_MESH_BVH__?console.warn("three-mesh-bvh: Multiple instances of three-mesh-bvh being imported."):window.__THREE_MESH_BVH__=Du);var Dr=class{constructor(){this._roots=null,this.primitiveBuffer=null,this.primitiveBufferStride=null}init(e){e={...wr,...e},Iu(this,e)}getRootRanges(){throw new Error("BVH: getRootRanges() not implemented")}writePrimitiveBounds(){throw new Error("BVH: writePrimitiveBounds() not implemented")}writePrimitiveRangeBounds(e,t,n,s){let r=1/0,o=1/0,a=1/0,l=-1/0,c=-1/0,u=-1/0;for(let f=e,h=e+t;f<h;f++){this.writePrimitiveBounds(f,vi,0);let[d,p,m,g,_,x]=vi;d<r&&(r=d),g>l&&(l=g),p<o&&(o=p),_>c&&(c=_),m<a&&(a=m),x>u&&(u=x)}return n[s+0]=r,n[s+1]=o,n[s+2]=a,n[s+3]=l,n[s+4]=c,n[s+5]=u,n}computePrimitiveBounds(e,t,n){let s=n.offset||0;for(let r=e,o=e+t;r<o;r++){this.writePrimitiveBounds(r,vi,0);let[a,l,c,u,f,h]=vi,d=(a+u)/2,p=(l+f)/2,m=(c+h)/2,g=(u-a)/2,_=(f-l)/2,x=(h-c)/2,v=(r-s)*6;n[v+0]=d,n[v+1]=g+(Math.abs(d)+g)*fi,n[v+2]=p,n[v+3]=_+(Math.abs(p)+_)*fi,n[v+4]=m,n[v+5]=x+(Math.abs(m)+x)*fi}return n}shiftPrimitiveOffsets(e){let t=this._indirectBuffer;if(t){if(t.BYTES_PER_ELEMENT===2&&t.some(n=>n+e>=2**16)){let n=t.buffer.constructor;t=new Uint32Array(new n(4*t.length)),t.set(this._indirectBuffer),this._indirectBuffer=t}for(let n=0,s=t.length;n<s;n++)t[n]+=e}else{let n=this._roots;for(let s=0;s<n.length;s++){let r=n[s],o=new Uint32Array(r),a=new Uint16Array(r),l=r.byteLength/32;for(let c=0;c<l;c++){let u=8*c,f=2*u;j(f,a)&&(o[u+6]+=e)}}}}traverse(e,t=0){Lr.setBVH(this,t),Lr.traverse(e),Lr.reset()}refit(){let e=this._roots;for(let t=0,n=e.length;t<n;t++){let s=e[t],r=new Uint32Array(s),o=new Uint16Array(s),a=new Float32Array(s),l=s.byteLength/32;for(let c=l-1;c>=0;c--){let u=c*8,f=u*2;if(j(f,o)){let d=ne(u,r),p=ie(f,o);this.writePrimitiveRangeBounds(d,p,vi,0),a.set(vi,u)}else{let d=Q(u),p=ee(u,r);for(let m=0;m<3;m++){let g=a[d+m],_=a[d+m+3],x=a[p+m],v=a[p+m+3];a[u+m]=g<x?g:x,a[u+m+3]=_>v?_:v}}}}}getBoundingBox(e){return e.makeEmpty(),this._roots.forEach(n=>{se(0,new Float32Array(n),Uu),e.union(Uu)}),e}shapecast(e){let{boundsTraverseOrder:t,intersectsBounds:n,intersectsRange:s,intersectsPrimitive:r,scratchPrimitive:o,iterate:a}=e;if(s&&r){let f=s;s=(h,d,p,m,g)=>f(h,d,p,m,g)?!0:a(h,d,this,r,p,m,o)}else s||(r?s=(f,h,d,p)=>a(f,h,this,r,d,p,o):s=(f,h,d)=>d);let l=!1,c=0,u=this._roots;for(let f=0,h=u.length;f<h;f++){let d=u[f];if(l=Nu(this,f,n,s,t,c),l)break;c+=d.byteLength/32}return l}bvhcast(e,t,n){let{intersectsRanges:s}=n;return Lu(this,e,t,s)}};function Ou(){return typeof SharedArrayBuffer<"u"}function Ha(i){return i.index?i.index.count:i.attributes.position.count}function dn(i){return Ha(i)/3}function B0(i,e=ArrayBuffer){return i>65535?new Uint32Array(new e(4*i)):new Uint16Array(new e(2*i))}function Fu(i,e){if(!i.index){let t=i.attributes.position.count,n=e.useSharedArrayBuffer?SharedArrayBuffer:ArrayBuffer,s=B0(t,n);i.setIndex(new Pe(s,1));for(let r=0;r<t;r++)s[r]=r}}function k0(i,e,t){let n=Ha(i)/t,s=e||i.drawRange,r=s.start/t,o=(s.start+s.count)/t,a=Math.max(0,r),l=Math.min(n,o)-a;return{offset:Math.floor(a),count:Math.floor(l)}}function z0(i,e){return i.groups.map(t=>({offset:t.start/e,count:t.count/e}))}function Ga(i,e,t){let n=k0(i,e,t),s=z0(i,t);if(!s.length)return[n];let r=[],o=n.offset,a=n.offset+n.count,l=Ha(i)/t,c=[];for(let h of s){let{offset:d,count:p}=h,m=d,g=isFinite(p)?p:l-d,_=d+g;m<a&&_>o&&(c.push({pos:Math.max(o,m),isStart:!0}),c.push({pos:Math.min(a,_),isStart:!1}))}c.sort((h,d)=>h.pos!==d.pos?h.pos-d.pos:h.type==="end"?-1:1);let u=0,f=null;for(let h of c){let d=h.pos;u!==0&&d!==f&&r.push({offset:f,count:d-f}),u+=h.isStart?1:-1,f=d}return r}function V0(i,e){let t=i[i.length-1],n=t.offset+t.count>2**16,s=i.reduce((c,u)=>c+u.count,0),r=n?4:2,o=e?new SharedArrayBuffer(s*r):new ArrayBuffer(s*r),a=n?new Uint32Array(o):new Uint16Array(o),l=0;for(let c=0;c<i.length;c++){let{offset:u,count:f}=i[c];for(let h=0;h<f;h++)a[l+h]=u+h;l+=f}return a}var Ur=class extends Dr{get indirect(){return!!this._indirectBuffer}get primitiveStride(){return null}get primitiveBufferStride(){return this.indirect?1:this.primitiveStride}set primitiveBufferStride(e){}get primitiveBuffer(){return this.indirect?this._indirectBuffer:this.geometry.index.array}set primitiveBuffer(e){}constructor(e,t={}){if(e.isBufferGeometry){if(e.index&&e.index.isInterleavedBufferAttribute)throw new Error("BVH: InterleavedBufferAttribute is not supported for the index attribute.")}else throw new Error("BVH: Only BufferGeometries are supported.");if(t.useSharedArrayBuffer&&!Ou())throw new Error("BVH: SharedArrayBuffer is not available.");super(),this.geometry=e,this.resolvePrimitiveIndex=t.indirect?n=>this._indirectBuffer[n]:n=>n,this.primitiveBuffer=null,this.primitiveBufferStride=null,this._indirectBuffer=null,t={...wr,...t},t[ls]||this.init(t)}init(e){let{geometry:t,primitiveStride:n}=this;if(e.indirect){let s=Ga(t,e.range,n),r=V0(s,e.useSharedArrayBuffer);this._indirectBuffer=r}else Fu(t,e);super.init(e),!t.boundingBox&&e.setBoundingBox&&(t.boundingBox=this.getBoundingBox(new K))}getRootRanges(e){return this.indirect?[{offset:0,count:this._indirectBuffer.length}]:Ga(this.geometry,e,this.primitiveStride)}raycastObject3D(){throw new Error("BVH: raycastObject3D() not implemented")}};var je=class{constructor(){this.min=1/0,this.max=-1/0}setFromPointsField(e,t){let n=1/0,s=-1/0;for(let r=0,o=e.length;r<o;r++){let l=e[r][t];n=l<n?l:n,s=l>s?l:s}this.min=n,this.max=s}setFromPoints(e,t){let n=1/0,s=-1/0;for(let r=0,o=t.length;r<o;r++){let a=t[r],l=e.dot(a);n=l<n?l:n,s=l>s?l:s}this.min=n,this.max=s}isSeparated(e){return this.min>e.max||e.min>this.max}};je.prototype.setFromBox=(function(){let i=new b;return function(t,n){let s=n.min,r=n.max,o=1/0,a=-1/0;for(let l=0;l<=1;l++)for(let c=0;c<=1;c++)for(let u=0;u<=1;u++){i.x=s.x*l+r.x*(1-l),i.y=s.y*c+r.y*(1-c),i.z=s.z*u+r.z*(1-u);let f=t.dot(i);o=Math.min(f,o),a=Math.max(f,a)}this.min=o,this.max=a}})();var H0=(function(){let i=new b,e=new b,t=new b;return function(s,r,o){let a=s.start,l=i,c=r.start,u=e;t.subVectors(a,c),i.subVectors(s.end,s.start),e.subVectors(r.end,r.start);let f=t.dot(u),h=u.dot(l),d=u.dot(u),p=t.dot(l),g=l.dot(l)*d-h*h,_,x;g!==0?_=(f*h-p*d)/g:_=0,x=(f+_*h)/d,o.x=_,o.y=x}})(),hs=(function(){let i=new oe,e=new b,t=new b;return function(s,r,o,a){H0(s,r,i);let l=i.x,c=i.y;if(l>=0&&l<=1&&c>=0&&c<=1){s.at(l,o),r.at(c,a);return}else if(l>=0&&l<=1){c<0?r.at(0,a):r.at(1,a),s.closestPointToPoint(a,!0,o);return}else if(c>=0&&c<=1){l<0?s.at(0,o):s.at(1,o),r.closestPointToPoint(o,!0,a);return}else{let u;l<0?u=s.start:u=s.end;let f;c<0?f=r.start:f=r.end;let h=e,d=t;if(s.closestPointToPoint(f,!0,e),r.closestPointToPoint(u,!0,t),h.distanceToSquared(f)<=d.distanceToSquared(u)){o.copy(h),a.copy(f);return}else{o.copy(u),a.copy(d);return}}}})(),Bu=(function(){let i=new b,e=new b,t=new wn,n=new Ie;return function(r,o){let{radius:a,center:l}=r,{a:c,b:u,c:f}=o;if(n.start=c,n.end=u,n.closestPointToPoint(l,!0,i).distanceTo(l)<=a||(n.start=c,n.end=f,n.closestPointToPoint(l,!0,i).distanceTo(l)<=a)||(n.start=u,n.end=f,n.closestPointToPoint(l,!0,i).distanceTo(l)<=a))return!0;let m=o.getPlane(t);if(Math.abs(m.distanceToPoint(l))<=a){let _=m.projectPoint(l,e);if(o.containsPoint(_))return!0}return!1}})();var G0=["x","y","z"],Gt=1e-15,ku=Gt*Gt;function lt(i){return Math.abs(i)<Gt}var Ne=class extends gt{constructor(...e){super(...e),this.isExtendedTriangle=!0,this.satAxes=new Array(4).fill().map(()=>new b),this.satBounds=new Array(4).fill().map(()=>new je),this.points=[this.a,this.b,this.c],this.plane=new wn,this.isDegenerateIntoSegment=!1,this.isDegenerateIntoPoint=!1,this.degenerateSegment=new Ie,this.needsUpdate=!0}intersectsSphere(e){return Bu(e,this)}update(){let e=this.a,t=this.b,n=this.c,s=this.points,r=this.satAxes,o=this.satBounds,a=r[0],l=o[0];this.getNormal(a),l.setFromPoints(a,s);let c=r[1],u=o[1];c.subVectors(e,t),u.setFromPoints(c,s);let f=r[2],h=o[2];f.subVectors(t,n),h.setFromPoints(f,s);let d=r[3],p=o[3];d.subVectors(n,e),p.setFromPoints(d,s);let m=c.length(),g=f.length(),_=d.length();this.isDegenerateIntoPoint=!1,this.isDegenerateIntoSegment=!1,m<Gt?g<Gt||_<Gt?this.isDegenerateIntoPoint=!0:(this.isDegenerateIntoSegment=!0,this.degenerateSegment.start.copy(e),this.degenerateSegment.end.copy(n)):g<Gt?_<Gt?this.isDegenerateIntoPoint=!0:(this.isDegenerateIntoSegment=!0,this.degenerateSegment.start.copy(t),this.degenerateSegment.end.copy(e)):_<Gt&&(this.isDegenerateIntoSegment=!0,this.degenerateSegment.start.copy(n),this.degenerateSegment.end.copy(t)),this.plane.setFromNormalAndCoplanarPoint(a,e),this.needsUpdate=!1}};Ne.prototype.closestPointToSegment=(function(){let i=new b,e=new b,t=new Ie;return function(s,r=null,o=null){this.needsUpdate&&this.update();let{start:a,end:l}=s,c=this.points,u,f=1/0,h=this.plane.distanceToPoint(a),d=this.plane.distanceToPoint(l);if(h*d<0&&this.plane.intersectLine(s,i)!==null&&this.containsPoint(i))return r&&r.copy(i),o&&o.copy(i),0;for(let p=0;p<3;p++){let m=(p+1)%3;t.start.copy(c[p]),t.end.copy(c[m]),hs(t,s,i,e),u=i.distanceToSquared(e),u<f&&(f=u,r&&r.copy(i),o&&o.copy(e))}return this.closestPointToPoint(a,i),u=a.distanceToSquared(i),u<f&&(f=u,r&&r.copy(i),o&&o.copy(a)),this.closestPointToPoint(l,i),u=l.distanceToSquared(i),u<f&&(f=u,r&&r.copy(i),o&&o.copy(l)),Math.sqrt(f)}})();Ne.prototype.intersectsTriangle=(function(){let i=new Ne,e=new je,t=new je,n=new b,s=new b,r=new b,o=new b,a=new Ie,l=new Ie,c=new b,u=new oe,f=new oe;function h(v,y,S,A){let T=n;!v.isDegenerateIntoPoint&&!v.isDegenerateIntoSegment?T.copy(v.plane.normal):T.copy(y.plane.normal);let M=v.satBounds,E=v.satAxes;for(let R=1;R<4;R++){let C=M[R],N=E[R];if(e.setFromPoints(N,y.points),C.isSeparated(e)||(o.copy(T).cross(N),e.setFromPoints(o,v.points),t.setFromPoints(o,y.points),e.isSeparated(t)))return!1}let w=y.satBounds,P=y.satAxes;for(let R=1;R<4;R++){let C=w[R],N=P[R];if(e.setFromPoints(N,v.points),C.isSeparated(e)||(o.crossVectors(T,N),e.setFromPoints(o,v.points),t.setFromPoints(o,y.points),e.isSeparated(t)))return!1}return S&&(A||console.warn("ExtendedTriangle.intersectsTriangle: Triangles are coplanar which does not support an output edge. Setting edge to 0, 0, 0."),S.start.set(0,0,0),S.end.set(0,0,0)),!0}function d(v,y,S,A,T,M,E,w,P,R,C){let N=E/(E-w);R.x=A+(T-A)*N,C.start.subVectors(y,v).multiplyScalar(N).add(v),N=E/(E-P),R.y=A+(M-A)*N,C.end.subVectors(S,v).multiplyScalar(N).add(v)}function p(v,y,S,A,T,M,E,w,P,R,C){if(T>0)d(v.c,v.a,v.b,A,y,S,P,E,w,R,C);else if(M>0)d(v.b,v.a,v.c,S,y,A,w,E,P,R,C);else if(w*P>0||E!=0)d(v.a,v.b,v.c,y,S,A,E,w,P,R,C);else if(w!=0)d(v.b,v.a,v.c,S,y,A,w,E,P,R,C);else if(P!=0)d(v.c,v.a,v.b,A,y,S,P,E,w,R,C);else return!0;return!1}function m(v,y,S,A){let T=y.degenerateSegment,M=v.plane.distanceToPoint(T.start),E=v.plane.distanceToPoint(T.end);return lt(M)?lt(E)?h(v,y,S,A):(S&&(S.start.copy(T.start),S.end.copy(T.start)),v.containsPoint(T.start)):lt(E)?(S&&(S.start.copy(T.end),S.end.copy(T.end)),v.containsPoint(T.end)):v.plane.intersectLine(T,n)!=null?(S&&(S.start.copy(n),S.end.copy(n)),v.containsPoint(n)):!1}function g(v,y,S){let A=y.a;return lt(v.plane.distanceToPoint(A))&&v.containsPoint(A)?(S&&(S.start.copy(A),S.end.copy(A)),!0):!1}function _(v,y,S){let A=v.degenerateSegment,T=y.a;return A.closestPointToPoint(T,!0,n),T.distanceToSquared(n)<ku?(S&&(S.start.copy(T),S.end.copy(T)),!0):!1}function x(v,y,S,A){if(v.isDegenerateIntoSegment)if(y.isDegenerateIntoSegment){let T=v.degenerateSegment,M=y.degenerateSegment,E=s,w=r;T.delta(E),M.delta(w);let P=n.subVectors(M.start,T.start),R=E.x*w.y-E.y*w.x;if(lt(R))return!1;let C=(P.x*w.y-P.y*w.x)/R,N=-(E.x*P.y-E.y*P.x)/R;if(C<0||C>1||N<0||N>1)return!1;let I=T.start.z+E.z*C,L=M.start.z+w.z*N;return lt(I-L)?(S&&(S.start.copy(T.start).addScaledVector(E,C),S.end.copy(T.start).addScaledVector(E,C)),!0):!1}else return y.isDegenerateIntoPoint?_(v,y,S):m(y,v,S,A);else{if(v.isDegenerateIntoPoint)return y.isDegenerateIntoPoint?y.a.distanceToSquared(v.a)<ku?(S&&(S.start.copy(v.a),S.end.copy(v.a)),!0):!1:y.isDegenerateIntoSegment?_(y,v,S):g(y,v,S);if(y.isDegenerateIntoPoint)return g(v,y,S);if(y.isDegenerateIntoSegment)return m(v,y,S,A)}}return function(y,S=null,A=!1){this.needsUpdate&&this.update(),y.isExtendedTriangle?y.needsUpdate&&y.update():(i.copy(y),i.update(),y=i);let T=x(this,y,S,A);if(T!==void 0)return T;let M=this.plane,E=y.plane,w=E.distanceToPoint(this.a),P=E.distanceToPoint(this.b),R=E.distanceToPoint(this.c);lt(w)&&(w=0),lt(P)&&(P=0),lt(R)&&(R=0);let C=w*P,N=w*R;if(C>0&&N>0)return!1;let I=M.distanceToPoint(y.a),L=M.distanceToPoint(y.b),U=M.distanceToPoint(y.c);lt(I)&&(I=0),lt(L)&&(L=0),lt(U)&&(U=0);let F=I*L,D=I*U;if(F>0&&D>0)return!1;s.copy(M.normal),r.copy(E.normal);let O=s.cross(r),B=0,z=Math.abs(O.x),W=Math.abs(O.y);W>z&&(z=W,B=1),Math.abs(O.z)>z&&(B=2);let te=G0[B],Be=this.a[te],ht=this.b[te],Ce=this.c[te],bt=y.a[te],Tt=y.b[te],Fi=y.c[te];if(p(this,Be,ht,Ce,C,N,w,P,R,u,a))return h(this,y,S,A);if(p(y,bt,Tt,Fi,F,D,I,L,U,f,l))return h(this,y,S,A);if(u.y<u.x){let gn=u.y;u.y=u.x,u.x=gn,c.copy(a.start),a.start.copy(a.end),a.end.copy(c)}if(f.y<f.x){let gn=f.y;f.y=f.x,f.x=gn,c.copy(l.start),l.start.copy(l.end),l.end.copy(c)}return u.y<f.x||f.y<u.x?!1:(S&&(f.x>u.x?S.start.copy(l.start):S.start.copy(a.start),f.y<u.y?S.end.copy(l.end):S.end.copy(a.end)),!0)}})();Ne.prototype.distanceToPoint=(function(){let i=new b;return function(t){return this.closestPointToPoint(t,i),t.distanceTo(i)}})();Ne.prototype.distanceToTriangle=(function(){let i=new b,e=new b,t=["a","b","c"],n=new Ie,s=new Ie;return function(o,a=null,l=null){let c=a||l?n:null;if(this.intersectsTriangle(o,c,!0))return(a||l)&&(a&&c.getCenter(a),l&&c.getCenter(l)),0;let u=1/0;for(let f=0;f<3;f++){let h,d=t[f],p=o[d];this.closestPointToPoint(p,i),h=p.distanceToSquared(i),h<u&&(u=h,a&&a.copy(i),l&&l.copy(p));let m=this[d];o.closestPointToPoint(m,i),h=m.distanceToSquared(i),h<u&&(u=h,a&&a.copy(m),l&&l.copy(i))}for(let f=0;f<3;f++){let h=t[f],d=t[(f+1)%3];n.set(this[h],this[d]);for(let p=0;p<3;p++){let m=t[p],g=t[(p+1)%3];s.set(o[m],o[g]),hs(n,s,i,e);let _=i.distanceToSquared(e);_<u&&(u=_,a&&a.copy(i),l&&l.copy(e))}}return Math.sqrt(u)}})();var xe=class{constructor(e,t,n){this.isOrientedBox=!0,this.min=new b,this.max=new b,this.matrix=new he,this.invMatrix=new he,this.points=new Array(8).fill().map(()=>new b),this.satAxes=new Array(3).fill().map(()=>new b),this.satBounds=new Array(3).fill().map(()=>new je),this.alignedSatBounds=new Array(3).fill().map(()=>new je),this.needsUpdate=!1,e&&this.min.copy(e),t&&this.max.copy(t),n&&this.matrix.copy(n)}set(e,t,n){this.min.copy(e),this.max.copy(t),this.matrix.copy(n),this.needsUpdate=!0}copy(e){this.min.copy(e.min),this.max.copy(e.max),this.matrix.copy(e.matrix),this.needsUpdate=!0}};xe.prototype.update=(function(){return function(){let e=this.matrix,t=this.min,n=this.max,s=this.points;for(let c=0;c<=1;c++)for(let u=0;u<=1;u++)for(let f=0;f<=1;f++){let h=1*c|2*u|4*f,d=s[h];d.x=c?n.x:t.x,d.y=u?n.y:t.y,d.z=f?n.z:t.z,d.applyMatrix4(e)}let r=this.satBounds,o=this.satAxes,a=s[0];for(let c=0;c<3;c++){let u=o[c],f=r[c],h=1<<c,d=s[h];u.subVectors(a,d),f.setFromPoints(u,s)}let l=this.alignedSatBounds;l[0].setFromPointsField(s,"x"),l[1].setFromPointsField(s,"y"),l[2].setFromPointsField(s,"z"),this.invMatrix.copy(this.matrix).invert(),this.needsUpdate=!1}})();xe.prototype.intersectsBox=(function(){let i=new je;return function(t){this.needsUpdate&&this.update();let n=t.min,s=t.max,r=this.satBounds,o=this.satAxes,a=this.alignedSatBounds;if(i.min=n.x,i.max=s.x,a[0].isSeparated(i)||(i.min=n.y,i.max=s.y,a[1].isSeparated(i))||(i.min=n.z,i.max=s.z,a[2].isSeparated(i)))return!1;for(let l=0;l<3;l++){let c=o[l],u=r[l];if(i.setFromBox(c,t),u.isSeparated(i))return!1}return!0}})();xe.prototype.intersectsTriangle=(function(){let i=new Ne,e=new Array(3),t=new je,n=new je,s=new b;return function(o){this.needsUpdate&&this.update(),o.isExtendedTriangle?o.needsUpdate&&o.update():(i.copy(o),i.update(),o=i);let a=this.satBounds,l=this.satAxes;e[0]=o.a,e[1]=o.b,e[2]=o.c;for(let h=0;h<3;h++){let d=a[h],p=l[h];if(t.setFromPoints(p,e),d.isSeparated(t))return!1}let c=o.satBounds,u=o.satAxes,f=this.points;for(let h=0;h<3;h++){let d=c[h],p=u[h];if(t.setFromPoints(p,f),d.isSeparated(t))return!1}for(let h=0;h<3;h++){let d=l[h];for(let p=0;p<4;p++){let m=u[p];if(s.crossVectors(d,m),t.setFromPoints(s,e),n.setFromPoints(s,f),t.isSeparated(n))return!1}}return!0}})();xe.prototype.closestPointToPoint=(function(){return function(e,t){return this.needsUpdate&&this.update(),t.copy(e).applyMatrix4(this.invMatrix).clamp(this.min,this.max).applyMatrix4(this.matrix),t}})();xe.prototype.distanceToPoint=(function(){let i=new b;return function(t){return this.closestPointToPoint(t,i),t.distanceTo(i)}})();xe.prototype.distanceToBox=(function(){let i=["x","y","z"],e=new Array(12).fill().map(()=>new Ie),t=new Array(12).fill().map(()=>new Ie),n=new b,s=new b;return function(o,a=0,l=null,c=null){if(this.needsUpdate&&this.update(),this.intersectsBox(o))return(l||c)&&(o.getCenter(s),this.closestPointToPoint(s,n),o.clampPoint(n,s),l&&l.copy(n),c&&c.copy(s)),0;let u=a*a,f=o.min,h=o.max,d=this.points,p=1/0;for(let g=0;g<8;g++){let _=d[g];s.copy(_).clamp(f,h);let x=_.distanceToSquared(s);if(x<p&&(p=x,l&&l.copy(_),c&&c.copy(s),x<u))return Math.sqrt(x)}let m=0;for(let g=0;g<3;g++)for(let _=0;_<=1;_++)for(let x=0;x<=1;x++){let v=(g+1)%3,y=(g+2)%3,S=_<<v|x<<y,A=1<<g|_<<v|x<<y,T=d[S],M=d[A];e[m].set(T,M);let w=i[g],P=i[v],R=i[y],C=t[m],N=C.start,I=C.end;N[w]=f[w],N[P]=_?f[P]:h[P],N[R]=x?f[R]:h[R],I[w]=h[w],I[P]=_?f[P]:h[P],I[R]=x?f[R]:h[R],m++}for(let g=0;g<=1;g++)for(let _=0;_<=1;_++)for(let x=0;x<=1;x++){s.x=g?h.x:f.x,s.y=_?h.y:f.y,s.z=x?h.z:f.z,this.closestPointToPoint(s,n);let v=s.distanceToSquared(n);if(v<p&&(p=v,l&&l.copy(n),c&&c.copy(s),v<u))return Math.sqrt(v)}for(let g=0;g<12;g++){let _=e[g];for(let x=0;x<12;x++){let v=t[x];hs(_,v,n,s);let y=n.distanceToSquared(s);if(y<p&&(p=y,l&&l.copy(n),c&&c.copy(s),y<u))return Math.sqrt(y)}}return Math.sqrt(p)}})();var Wa=class extends un{constructor(){super(()=>new Ne)}},He=new Wa;var fs=new b,Xa=new b;function zu(i,e,t={},n=0,s=1/0){let r=n*n,o=s*s,a=1/0,l=null;if(i.shapecast({boundsTraverseOrder:u=>(fs.copy(e).clamp(u.min,u.max),fs.distanceToSquared(e)),intersectsBounds:(u,f,h)=>h<a&&h<o,intersectsTriangle:(u,f)=>{u.closestPointToPoint(e,fs);let h=e.distanceToSquared(fs);return h<a&&(Xa.copy(fs),a=h,l=f),h<r}}),a===1/0)return null;let c=Math.sqrt(a);return t.point?t.point.copy(Xa):t.point=Xa.clone(),t.distance=c,t.faceIndex=l,t}var Or=parseInt("187")>=169,W0=parseInt("187")<=161,In=new b,Nn=new b,Ln=new b,Fr=new oe,Br=new oe,kr=new oe,Vu=new b,Hu=new b,Gu=new b,ds=new b;function X0(i,e,t,n,s,r,o,a){let l;if(r===ga?l=i.intersectTriangle(n,t,e,!0,s):l=i.intersectTriangle(e,t,n,r!==Re,s),l===null)return null;let c=i.origin.distanceTo(s);return c<o||c>a?null:{distance:c,point:s.clone()}}function Wu(i,e,t,n,s,r,o,a,l,c,u){In.fromBufferAttribute(e,r),Nn.fromBufferAttribute(e,o),Ln.fromBufferAttribute(e,a);let f=X0(i,In,Nn,Ln,ds,l,c,u);if(f){if(n){Fr.fromBufferAttribute(n,r),Br.fromBufferAttribute(n,o),kr.fromBufferAttribute(n,a),f.uv=new oe;let d=gt.getInterpolation(ds,In,Nn,Ln,Fr,Br,kr,f.uv);Or||(f.uv=d)}if(s){Fr.fromBufferAttribute(s,r),Br.fromBufferAttribute(s,o),kr.fromBufferAttribute(s,a),f.uv1=new oe;let d=gt.getInterpolation(ds,In,Nn,Ln,Fr,Br,kr,f.uv1);Or||(f.uv1=d),W0&&(f.uv2=f.uv1)}if(t){Vu.fromBufferAttribute(t,r),Hu.fromBufferAttribute(t,o),Gu.fromBufferAttribute(t,a),f.normal=new b;let d=gt.getInterpolation(ds,In,Nn,Ln,Vu,Hu,Gu,f.normal);f.normal.dot(i.direction)>0&&f.normal.multiplyScalar(-1),Or||(f.normal=d)}let h={a:r,b:o,c:a,normal:new b,materialIndex:0};if(gt.getNormal(In,Nn,Ln,h.normal),f.face=h,f.faceIndex=r,Or){let d=new b;gt.getBarycoord(ds,In,Nn,Ln,d),f.barycoord=d}}return f}function Xu(i){return i&&i.isMaterial?i.side:i}function Si(i,e,t,n,s,r,o){let a=n*3,l=a+0,c=a+1,u=a+2,{index:f,groups:h}=i;i.index&&(l=f.getX(l),c=f.getX(c),u=f.getX(u));let{position:d,normal:p,uv:m,uv1:g}=i.attributes;if(Array.isArray(e)){let _=n*3;for(let x=0,v=h.length;x<v;x++){let{start:y,count:S,materialIndex:A}=h[x];if(_>=y&&_<y+S){let T=Xu(e[A]),M=Wu(t,d,p,m,g,l,c,u,T,r,o);if(M)if(M.faceIndex=n,M.face.materialIndex=A,s)s.push(M);else return M}}}else{let _=Xu(e),x=Wu(t,d,p,m,g,l,c,u,_,r,o);if(x)if(x.faceIndex=n,x.face.materialIndex=0,s)s.push(x);else return x}return null}function fe(i,e,t,n){let s=i.a,r=i.b,o=i.c,a=e,l=e+1,c=e+2;t&&(a=t.getX(a),l=t.getX(l),c=t.getX(c)),s.x=n.getX(a),s.y=n.getY(a),s.z=n.getZ(a),r.x=n.getX(l),r.y=n.getY(l),r.z=n.getZ(l),o.x=n.getX(c),o.y=n.getY(c),o.z=n.getZ(c)}function qu(i,e,t,n,s,r,o,a){let{geometry:l,_indirectBuffer:c}=i;for(let u=n,f=n+s;u<f;u++)Si(l,e,t,u,r,o,a)}function Yu(i,e,t,n,s,r,o){let{geometry:a,_indirectBuffer:l}=i,c=1/0,u=null;for(let f=n,h=n+s;f<h;f++){let d;d=Si(a,e,t,f,null,r,o),d&&d.distance<c&&(u=d,c=d.distance)}return u}function Zu(i,e,t,n,s,r,o){let{geometry:a}=t,{index:l}=a,c=a.attributes.position;for(let u=i,f=e+i;u<f;u++){let h;if(h=u,fe(o,h*3,l,c),o.needsUpdate=!0,n(o,h,s,r))return!0}return!1}function $u(i,e=null){e&&Array.isArray(e)&&(e=new Set(e));let t=i.geometry,n=t.index?t.index.array:null,s=t.attributes.position,r,o,a,l,c=0,u=i._roots;for(let h=0,d=u.length;h<d;h++)r=u[h],o=new Uint32Array(r),a=new Uint16Array(r),l=new Float32Array(r),f(0,c),c+=r.byteLength;function f(h,d,p=!1){let m=h*2;if(j(m,a)){let g=ne(h,o),_=ie(m,a),x=1/0,v=1/0,y=1/0,S=-1/0,A=-1/0,T=-1/0;for(let M=3*g,E=3*(g+_);M<E;M++){let w=n[M],P=s.getX(w),R=s.getY(w),C=s.getZ(w);P<x&&(x=P),P>S&&(S=P),R<v&&(v=R),R>A&&(A=R),C<y&&(y=C),C>T&&(T=C)}return l[h+0]!==x||l[h+1]!==v||l[h+2]!==y||l[h+3]!==S||l[h+4]!==A||l[h+5]!==T?(l[h+0]=x,l[h+1]=v,l[h+2]=y,l[h+3]=S,l[h+4]=A,l[h+5]=T,!0):!1}else{let g=Q(h),_=ee(h,o),x=p,v=!1,y=!1;if(e){if(!x){let w=g/8+d/32,P=_/8+d/32;v=e.has(w),y=e.has(P),x=!v&&!y}}else v=!0,y=!0;let S=x||v,A=x||y,T=!1;S&&(T=f(g,d,x));let M=!1;A&&(M=f(_,d,x));let E=T||M;if(E)for(let w=0;w<3;w++){let P=g+w,R=_+w,C=l[P],N=l[P+3],I=l[R],L=l[R+3];l[h+w]=C<I?C:I,l[h+w+3]=N>L?N:L}return E}}}function Oe(i,e,t,n,s){let r,o,a,l,c,u,f=1/t.direction.x,h=1/t.direction.y,d=1/t.direction.z,p=t.origin.x,m=t.origin.y,g=t.origin.z,_=e[i],x=e[i+3],v=e[i+1],y=e[i+3+1],S=e[i+2],A=e[i+3+2];return f>=0?(r=(_-p)*f,o=(x-p)*f):(r=(x-p)*f,o=(_-p)*f),h>=0?(a=(v-m)*h,l=(y-m)*h):(a=(y-m)*h,l=(v-m)*h),r>l||a>o||((a>r||isNaN(r))&&(r=a),(l<o||isNaN(o))&&(o=l),d>=0?(c=(S-g)*d,u=(A-g)*d):(c=(A-g)*d,u=(S-g)*d),r>u||c>o)?!1:((c>r||r!==r)&&(r=c),(u<o||o!==o)&&(o=u),r<=s&&o>=n)}function Ju(i,e,t,n,s,r,o,a){let{geometry:l,_indirectBuffer:c}=i;for(let u=n,f=n+s;u<f;u++){let h=c?c[u]:u;Si(l,e,t,h,r,o,a)}}function Ku(i,e,t,n,s,r,o){let{geometry:a,_indirectBuffer:l}=i,c=1/0,u=null;for(let f=n,h=n+s;f<h;f++){let d;d=Si(a,e,t,l?l[f]:f,null,r,o),d&&d.distance<c&&(u=d,c=d.distance)}return u}function ju(i,e,t,n,s,r,o){let{geometry:a}=t,{index:l}=a,c=a.attributes.position;for(let u=i,f=e+i;u<f;u++){let h;if(h=t.resolveTriangleIndex(u),fe(o,h*3,l,c),o.needsUpdate=!0,n(o,h,s,r))return!0}return!1}function Qu(i,e,t,n,s,r,o){$.setBuffer(i._roots[e]),Oe(0,$.float32Array,n,r,o)&&qa(0,i,t,n,s,r,o),$.clearBuffer()}function qa(i,e,t,n,s,r,o){let{float32Array:a,uint16Array:l,uint32Array:c}=$,u=i*2;if(j(u,l)){let h=ne(i,c),d=ie(u,l);qu(e,t,n,h,d,s,r,o)}else{let h=Q(i);Oe(h,a,n,r,o)&&qa(h,e,t,n,s,r,o);let d=ee(i,c);Oe(d,a,n,r,o)&&qa(d,e,t,n,s,r,o)}}var q0=["x","y","z"];function eh(i,e,t,n,s,r){$.setBuffer(i._roots[e]);let o=null;return Oe(0,$.float32Array,n,s,r)&&(o=Ya(0,i,t,n,s,r)),$.clearBuffer(),o}function Ya(i,e,t,n,s,r){let{float32Array:o,uint16Array:a,uint32Array:l}=$,c=i*2;if(j(c,a)){let f=ne(i,l),h=ie(c,a);return Yu(e,t,n,f,h,s,r)}else{let f=di(i,l),h=q0[f],p=n.direction[h]>=0,m,g;p?(m=Q(i),g=ee(i,l)):(m=ee(i,l),g=Q(i));let x=Oe(m,o,n,s,r)?Ya(m,e,t,n,s,r):null;if(x){let S=x.point[h];if(p?S<=o[g+f]:S>=o[g+f+3])return x}let y=Oe(g,o,n,s,r)?Ya(g,e,t,n,s,r):null;return x&&y?x.distance<=y.distance?x:y:x||y||null}}var zr=new K,Mi=new Ne,bi=new Ne,ps=new he,th=new xe,Vr=new xe;function nh(i,e,t,n){$.setBuffer(i._roots[e]);let s=Za(0,i,t,n);return $.clearBuffer(),s}function Za(i,e,t,n,s=null){let{float32Array:r,uint16Array:o,uint32Array:a}=$,l=i*2;if(s===null&&(t.boundingBox||t.computeBoundingBox(),th.set(t.boundingBox.min,t.boundingBox.max,n),s=th),j(l,o)){let u=e.geometry,f=u.index,h=u.attributes.position,d=t.index,p=t.attributes.position,m=ne(i,a),g=ie(l,o);if(ps.copy(n).invert(),t.boundsTree)return se(i,r,Vr),Vr.matrix.copy(ps),Vr.needsUpdate=!0,t.boundsTree.shapecast({intersectsBounds:x=>Vr.intersectsBox(x),intersectsTriangle:x=>{x.a.applyMatrix4(n),x.b.applyMatrix4(n),x.c.applyMatrix4(n),x.needsUpdate=!0;for(let v=m*3,y=(g+m)*3;v<y;v+=3)if(fe(bi,v,f,h),bi.needsUpdate=!0,x.intersectsTriangle(bi))return!0;return!1}});{let _=dn(t);for(let x=m*3,v=(g+m)*3;x<v;x+=3){fe(Mi,x,f,h),Mi.a.applyMatrix4(ps),Mi.b.applyMatrix4(ps),Mi.c.applyMatrix4(ps),Mi.needsUpdate=!0;for(let y=0,S=_*3;y<S;y+=3)if(fe(bi,y,d,p),bi.needsUpdate=!0,Mi.intersectsTriangle(bi))return!0}}}else{let u=Q(i),f=ee(i,a);return se(u,r,zr),!!(s.intersectsBox(zr)&&Za(u,e,t,n,s)||(se(f,r,zr),s.intersectsBox(zr)&&Za(f,e,t,n,s)))}}var Hr=new he,$a=new xe,ms=new xe,Y0=new b,Z0=new b,$0=new b,J0=new b;function ih(i,e,t,n={},s={},r=0,o=1/0){e.boundingBox||e.computeBoundingBox(),$a.set(e.boundingBox.min,e.boundingBox.max,t),$a.needsUpdate=!0;let a=i.geometry,l=a.attributes.position,c=a.index,u=e.attributes.position,f=e.index,h=He.getPrimitive(),d=He.getPrimitive(),p=Y0,m=Z0,g=null,_=null;s&&(g=$0,_=J0);let x=1/0,v=null,y=null;return Hr.copy(t).invert(),ms.matrix.copy(Hr),i.shapecast({boundsTraverseOrder:S=>$a.distanceToBox(S),intersectsBounds:(S,A,T)=>T<x&&T<o?(A&&(ms.min.copy(S.min),ms.max.copy(S.max),ms.needsUpdate=!0),!0):!1,intersectsRange:(S,A)=>{if(e.boundsTree)return e.boundsTree.shapecast({boundsTraverseOrder:M=>ms.distanceToBox(M),intersectsBounds:(M,E,w)=>w<x&&w<o,intersectsRange:(M,E)=>{for(let w=M,P=M+E;w<P;w++){fe(d,3*w,f,u),d.a.applyMatrix4(t),d.b.applyMatrix4(t),d.c.applyMatrix4(t),d.needsUpdate=!0;for(let R=S,C=S+A;R<C;R++){fe(h,3*R,c,l),h.needsUpdate=!0;let N=h.distanceToTriangle(d,p,g);if(N<x&&(m.copy(p),_&&_.copy(g),x=N,v=R,y=w),N<r)return!0}}}});{let T=dn(e);for(let M=0,E=T;M<E;M++){fe(d,3*M,f,u),d.a.applyMatrix4(t),d.b.applyMatrix4(t),d.c.applyMatrix4(t),d.needsUpdate=!0;for(let w=S,P=S+A;w<P;w++){fe(h,3*w,c,l),h.needsUpdate=!0;let R=h.distanceToTriangle(d,p,g);if(R<x&&(m.copy(p),_&&_.copy(g),x=R,v=w,y=M),R<r)return!0}}}}}),He.releasePrimitive(h),He.releasePrimitive(d),x===1/0?null:(n.point?n.point.copy(m):n.point=m.clone(),n.distance=x,n.faceIndex=v,s&&(s.point?s.point.copy(_):s.point=_.clone(),s.point.applyMatrix4(Hr),m.applyMatrix4(Hr),s.distance=m.sub(s.point).length(),s.faceIndex=y),n)}function sh(i,e=null){e&&Array.isArray(e)&&(e=new Set(e));let t=i.geometry,n=t.index?t.index.array:null,s=t.attributes.position,r,o,a,l,c=0,u=i._roots;for(let h=0,d=u.length;h<d;h++)r=u[h],o=new Uint32Array(r),a=new Uint16Array(r),l=new Float32Array(r),f(0,c),c+=r.byteLength;function f(h,d,p=!1){let m=h*2;if(j(m,a)){let g=ne(h,o),_=ie(m,a),x=1/0,v=1/0,y=1/0,S=-1/0,A=-1/0,T=-1/0;for(let M=g,E=g+_;M<E;M++){let w=3*i.resolveTriangleIndex(M);for(let P=0;P<3;P++){let R=w+P;R=n?n[R]:R;let C=s.getX(R),N=s.getY(R),I=s.getZ(R);C<x&&(x=C),C>S&&(S=C),N<v&&(v=N),N>A&&(A=N),I<y&&(y=I),I>T&&(T=I)}}return l[h+0]!==x||l[h+1]!==v||l[h+2]!==y||l[h+3]!==S||l[h+4]!==A||l[h+5]!==T?(l[h+0]=x,l[h+1]=v,l[h+2]=y,l[h+3]=S,l[h+4]=A,l[h+5]=T,!0):!1}else{let g=Q(h),_=ee(h,o),x=p,v=!1,y=!1;if(e){if(!x){let w=g/8+d/32,P=_/8+d/32;v=e.has(w),y=e.has(P),x=!v&&!y}}else v=!0,y=!0;let S=x||v,A=x||y,T=!1;S&&(T=f(g,d,x));let M=!1;A&&(M=f(_,d,x));let E=T||M;if(E)for(let w=0;w<3;w++){let P=g+w,R=_+w,C=l[P],N=l[P+3],I=l[R],L=l[R+3];l[h+w]=C<I?C:I,l[h+w+3]=N>L?N:L}return E}}}function rh(i,e,t,n,s,r,o){$.setBuffer(i._roots[e]),Oe(0,$.float32Array,n,r,o)&&Ja(0,i,t,n,s,r,o),$.clearBuffer()}function Ja(i,e,t,n,s,r,o){let{float32Array:a,uint16Array:l,uint32Array:c}=$,u=i*2;if(j(u,l)){let h=ne(i,c),d=ie(u,l);Ju(e,t,n,h,d,s,r,o)}else{let h=Q(i);Oe(h,a,n,r,o)&&Ja(h,e,t,n,s,r,o);let d=ee(i,c);Oe(d,a,n,r,o)&&Ja(d,e,t,n,s,r,o)}}var K0=["x","y","z"];function oh(i,e,t,n,s,r){$.setBuffer(i._roots[e]);let o=null;return Oe(0,$.float32Array,n,s,r)&&(o=Ka(0,i,t,n,s,r)),$.clearBuffer(),o}function Ka(i,e,t,n,s,r){let{float32Array:o,uint16Array:a,uint32Array:l}=$,c=i*2;if(j(c,a)){let f=ne(i,l),h=ie(c,a);return Ku(e,t,n,f,h,s,r)}else{let f=di(i,l),h=K0[f],p=n.direction[h]>=0,m,g;p?(m=Q(i),g=ee(i,l)):(m=ee(i,l),g=Q(i));let x=Oe(m,o,n,s,r)?Ka(m,e,t,n,s,r):null;if(x){let S=x.point[h];if(p?S<=o[g+f]:S>=o[g+f+3])return x}let y=Oe(g,o,n,s,r)?Ka(g,e,t,n,s,r):null;return x&&y?x.distance<=y.distance?x:y:x||y||null}}var Gr=new K,Ti=new Ne,Ei=new Ne,gs=new he,ah=new xe,Wr=new xe;function lh(i,e,t,n){$.setBuffer(i._roots[e]);let s=ja(0,i,t,n);return $.clearBuffer(),s}function ja(i,e,t,n,s=null){let{float32Array:r,uint16Array:o,uint32Array:a}=$,l=i*2;if(s===null&&(t.boundingBox||t.computeBoundingBox(),ah.set(t.boundingBox.min,t.boundingBox.max,n),s=ah),j(l,o)){let u=e.geometry,f=u.index,h=u.attributes.position,d=t.index,p=t.attributes.position,m=ne(i,a),g=ie(l,o);if(gs.copy(n).invert(),t.boundsTree)return se(i,r,Wr),Wr.matrix.copy(gs),Wr.needsUpdate=!0,t.boundsTree.shapecast({intersectsBounds:x=>Wr.intersectsBox(x),intersectsTriangle:x=>{x.a.applyMatrix4(n),x.b.applyMatrix4(n),x.c.applyMatrix4(n),x.needsUpdate=!0;for(let v=m,y=g+m;v<y;v++)if(fe(Ei,3*e.resolveTriangleIndex(v),f,h),Ei.needsUpdate=!0,x.intersectsTriangle(Ei))return!0;return!1}});{let _=dn(t);for(let x=m,v=g+m;x<v;x++){let y=e.resolveTriangleIndex(x);fe(Ti,3*y,f,h),Ti.a.applyMatrix4(gs),Ti.b.applyMatrix4(gs),Ti.c.applyMatrix4(gs),Ti.needsUpdate=!0;for(let S=0,A=_*3;S<A;S+=3)if(fe(Ei,S,d,p),Ei.needsUpdate=!0,Ti.intersectsTriangle(Ei))return!0}}}else{let u=Q(i),f=ee(i,a);return se(u,r,Gr),!!(s.intersectsBox(Gr)&&ja(u,e,t,n,s)||(se(f,r,Gr),s.intersectsBox(Gr)&&ja(f,e,t,n,s)))}}var Xr=new he,Qa=new xe,_s=new xe,j0=new b,Q0=new b,e_=new b,t_=new b;function ch(i,e,t,n={},s={},r=0,o=1/0){e.boundingBox||e.computeBoundingBox(),Qa.set(e.boundingBox.min,e.boundingBox.max,t),Qa.needsUpdate=!0;let a=i.geometry,l=a.attributes.position,c=a.index,u=e.attributes.position,f=e.index,h=He.getPrimitive(),d=He.getPrimitive(),p=j0,m=Q0,g=null,_=null;s&&(g=e_,_=t_);let x=1/0,v=null,y=null;return Xr.copy(t).invert(),_s.matrix.copy(Xr),i.shapecast({boundsTraverseOrder:S=>Qa.distanceToBox(S),intersectsBounds:(S,A,T)=>T<x&&T<o?(A&&(_s.min.copy(S.min),_s.max.copy(S.max),_s.needsUpdate=!0),!0):!1,intersectsRange:(S,A)=>{if(e.boundsTree){let T=e.boundsTree;return T.shapecast({boundsTraverseOrder:M=>_s.distanceToBox(M),intersectsBounds:(M,E,w)=>w<x&&w<o,intersectsRange:(M,E)=>{for(let w=M,P=M+E;w<P;w++){let R=T.resolveTriangleIndex(w);fe(d,3*R,f,u),d.a.applyMatrix4(t),d.b.applyMatrix4(t),d.c.applyMatrix4(t),d.needsUpdate=!0;for(let C=S,N=S+A;C<N;C++){let I=i.resolveTriangleIndex(C);fe(h,3*I,c,l),h.needsUpdate=!0;let L=h.distanceToTriangle(d,p,g);if(L<x&&(m.copy(p),_&&_.copy(g),x=L,v=C,y=w),L<r)return!0}}}})}else{let T=dn(e);for(let M=0,E=T;M<E;M++){fe(d,3*M,f,u),d.a.applyMatrix4(t),d.b.applyMatrix4(t),d.c.applyMatrix4(t),d.needsUpdate=!0;for(let w=S,P=S+A;w<P;w++){let R=i.resolveTriangleIndex(w);fe(h,3*R,c,l),h.needsUpdate=!0;let C=h.distanceToTriangle(d,p,g);if(C<x&&(m.copy(p),_&&_.copy(g),x=C,v=w,y=M),C<r)return!0}}}}}),He.releasePrimitive(h),He.releasePrimitive(d),x===1/0?null:(n.point?n.point.copy(m):n.point=m.clone(),n.distance=x,n.faceIndex=v,s&&(s.point?s.point.copy(_):s.point=_.clone(),s.point.applyMatrix4(Xr),m.applyMatrix4(Xr),s.distance=m.sub(s.point).length(),s.faceIndex=y),n)}function el(i,e,t){return i===null?null:(i.point.applyMatrix4(e.matrixWorld),i.distance=i.point.distanceTo(t.ray.origin),i.object=e,i)}var qr=new xe,Yr=new ot,uh=new b,hh=new he,fh=new b,tl=["getX","getY","getZ"],Zr=class i extends Ur{static serialize(e,t={}){t={cloneBuffers:!0,...t};let n=e.geometry,s=e._roots,r=e._indirectBuffer,o=n.getIndex(),a={version:1,roots:null,index:null,indirectBuffer:null};return t.cloneBuffers?(a.roots=s.map(l=>l.slice()),a.index=o?o.array.slice():null,a.indirectBuffer=r?r.slice():null):(a.roots=s,a.index=o?o.array:null,a.indirectBuffer=r),a}static deserialize(e,t,n={}){n={setIndex:!0,indirect:!!e.indirectBuffer,...n};let{index:s,roots:r,indirectBuffer:o}=e;e.version||(console.warn("MeshBVH.deserialize: Serialization format has been changed and will be fixed up. It is recommended to regenerate any stored serialized data."),l(r));let a=new i(t,{...n,[ls]:!0});if(a._roots=r,a._indirectBuffer=o||null,n.setIndex){let c=t.getIndex();if(c===null){let u=new Pe(e.index,1,!1);t.setIndex(u)}else c.array!==s&&(c.array.set(s),c.needsUpdate=!0)}return a;function l(c){for(let u=0;u<c.length;u++){let f=c[u],h=new Uint32Array(f),d=new Uint16Array(f);for(let p=0,m=f.byteLength/32;p<m;p++){let g=8*p,_=2*g;j(_,d)||(h[g+6]=h[g+6]/8-p)}}}}get primitiveStride(){return 3}get resolveTriangleIndex(){return this.resolvePrimitiveIndex}shiftTriangleOffsets(e){return super.shiftPrimitiveOffsets(e)}writePrimitiveBounds(e,t,n){let s=this.geometry,r=this._indirectBuffer,o=s.attributes.position,a=s.index?s.index.array:null,c=(r?r[e]:e)*3,u=c+0,f=c+1,h=c+2;a&&(u=a[u],f=a[f],h=a[h]);for(let d=0;d<3;d++){let p=o[tl[d]](u),m=o[tl[d]](f),g=o[tl[d]](h),_=p;m<_&&(_=m),g<_&&(_=g);let x=p;m>x&&(x=m),g>x&&(x=g),t[n+d]=_,t[n+d+3]=x}return t}computePrimitiveBounds(e,t,n){let s=this.geometry,r=this._indirectBuffer,o=s.attributes.position,a=s.index?s.index.array:null,l=o.normalized;if(e<0||t+e-n.offset>n.length/6)throw new Error("MeshBVH: compute triangle bounds range is invalid.");let c=o.array,u=o.offset||0,f=3;o.isInterleavedBufferAttribute&&(f=o.data.stride);let h=["getX","getY","getZ"],d=n.offset;for(let p=e,m=e+t;p<m;p++){let _=(r?r[p]:p)*3,x=(p-d)*6,v=_+0,y=_+1,S=_+2;a&&(v=a[v],y=a[y],S=a[S]),l||(v=v*f+u,y=y*f+u,S=S*f+u);for(let A=0;A<3;A++){let T,M,E;l?(T=o[h[A]](v),M=o[h[A]](y),E=o[h[A]](S)):(T=c[v+A],M=c[y+A],E=c[S+A]);let w=T;M<w&&(w=M),E<w&&(w=E);let P=T;M>P&&(P=M),E>P&&(P=E);let R=(P-w)/2,C=A*2;n[x+C+0]=w+R,n[x+C+1]=R+(Math.abs(w)+R)*fi}}return n}raycastObject3D(e,t,n=[]){let{material:s}=e;if(s===void 0)return;hh.copy(e.matrixWorld).invert(),Yr.copy(t.ray).applyMatrix4(hh),fh.setFromMatrixScale(e.matrixWorld),uh.copy(Yr.direction).multiply(fh);let r=uh.length(),o=t.near/r,a=t.far/r;if(t.firstHitOnly===!0){let l=this.raycastFirst(Yr,s,o,a);l=el(l,e,t),l&&n.push(l)}else{let l=this.raycast(Yr,s,o,a);for(let c=0,u=l.length;c<u;c++){let f=el(l[c],e,t);f&&n.push(f)}}return n}refit(e=null){return(this.indirect?sh:$u)(this,e)}raycast(e,t=Mr,n=0,s=1/0){let r=this._roots,o=[],a=this.indirect?rh:Qu;for(let l=0,c=r.length;l<c;l++)a(this,l,t,e,o,n,s);return o}raycastFirst(e,t=Mr,n=0,s=1/0){let r=this._roots,o=null,a=this.indirect?oh:eh;for(let l=0,c=r.length;l<c;l++){let u=a(this,l,t,e,n,s);u!=null&&(o==null||u.distance<o.distance)&&(o=u)}return o}intersectsGeometry(e,t){let n=!1,s=this._roots,r=this.indirect?lh:nh;for(let o=0,a=s.length;o<a&&(n=r(this,o,e,t),!n);o++);return n}shapecast(e){let t=He.getPrimitive(),n=super.shapecast({...e,intersectsPrimitive:e.intersectsTriangle,scratchPrimitive:t,iterate:this.indirect?ju:Zu});return He.releasePrimitive(t),n}bvhcast(e,t,n){let{intersectsRanges:s,intersectsTriangles:r}=n,o=He.getPrimitive(),a=this.geometry.index,l=this.geometry.attributes.position,c=He.getPrimitive(),u=e.geometry.index,f=e.geometry.attributes.position;if(r){if(!(e instanceof i))throw new Error('MeshBVH: "intersectsTriangles" callback can only be used with another MeshBVH.');let h=(d,p,m,g,_,x,v,y)=>{for(let S=m,A=m+g;S<A;S++){let T=e.resolveTriangleIndex(S);fe(c,T*3,u,f),c.a.applyMatrix4(t),c.b.applyMatrix4(t),c.c.applyMatrix4(t),c.needsUpdate=!0;for(let M=d,E=d+p;M<E;M++){let w=this.resolveTriangleIndex(M);if(fe(o,w*3,a,l),o.needsUpdate=!0,r(o,c,w,T,_,x,v,y))return!0}}return!1};if(s){let d=s;s=function(p,m,g,_,x,v,y,S){return d(p,m,g,_,x,v,y,S)?!0:h(p,m,g,_,x,v,y,S)}}else s=h}return super.bvhcast(e,t,{intersectsRanges:s})}intersectsBox(e,t){return qr.set(e.min,e.max,t),qr.needsUpdate=!0,this.shapecast({intersectsBounds:n=>qr.intersectsBox(n),intersectsTriangle:n=>qr.intersectsTriangle(n)})}intersectsSphere(e){return this.shapecast({intersectsBounds:t=>e.intersectsBox(t),intersectsTriangle:t=>t.intersectsSphere(e)})}closestPointToGeometry(e,t,n={},s={},r=0,o=1/0){return(this.indirect?ch:ih)(this,e,t,n,s,r,o)}closestPointToPoint(e,t={},n=0,s=1/0){return zu(this,e,t,n,s)}};function ph(i,e=!1){let t=i[0].index!==null,n=new Set(Object.keys(i[0].attributes)),s=new Set(Object.keys(i[0].morphAttributes)),r={},o={},a=i[0].morphTargetsRelative,l=new _t;l.morphTargetsRelative=a;let c=0;for(let u=0;u<i.length;++u){let f=i[u],h=0,d=0;if(t!==(f.index!==null))return console.error("THREE.BufferGeometryUtils: .mergeGeometries() failed with geometry at index "+u+". All geometries must have compatible attributes; make sure index attribute exists among all geometries, or in none of them."),null;for(let p in f.attributes){if(!n.has(p))return console.error("THREE.BufferGeometryUtils: .mergeGeometries() failed with geometry at index "+u+'. All geometries must have compatible attributes; make sure "'+p+'" attribute exists among all geometries, or in none of them.'),null;r[p]===void 0&&(r[p]=[]),r[p].push(f.attributes[p]),h++}if(h!==n.size)return console.error("THREE.BufferGeometryUtils: .mergeGeometries() failed with geometry at index "+u+". Make sure all geometries have the same number of attributes."),null;if(a!==f.morphTargetsRelative)return console.error("THREE.BufferGeometryUtils: .mergeGeometries() failed with geometry at index "+u+". .morphTargetsRelative must be consistent throughout all geometries."),null;for(let p in f.morphAttributes){if(!s.has(p))return console.error("THREE.BufferGeometryUtils: .mergeGeometries() failed with geometry at index "+u+".  .morphAttributes must be consistent throughout all geometries."),null;if(f.morphAttributes[p].length!==i[0].morphAttributes[p].length)return console.error("THREE.BufferGeometryUtils: .mergeGeometries() failed with geometry at index "+u+'. All geometries must have the same number of morph targets for the "'+p+'" morph attribute.'),null;o[p]===void 0&&(o[p]=[]),o[p].push(f.morphAttributes[p]),d++}if(d!==s.size)return console.error("THREE.BufferGeometryUtils: .mergeGeometries() failed with geometry at index "+u+". Make sure all geometries have the same number of morph attributes."),null;if(e){let p;if(t)p=f.index.count;else if(f.attributes.position!==void 0)p=f.attributes.position.count;else return console.error("THREE.BufferGeometryUtils: .mergeGeometries() failed with geometry at index "+u+". The geometry must have either an index or a position attribute"),null;l.addGroup(c,p,u),c+=p}}if(t){let u=0,f=[];for(let h=0;h<i.length;++h){let d=i[h].index;for(let p=0;p<d.count;++p)f.push(d.getX(p)+u);u+=i[h].attributes.position.count}l.setIndex(f)}for(let u in r){let f=dh(r[u]);if(!f)return console.error("THREE.BufferGeometryUtils: .mergeGeometries() failed while trying to merge the "+u+" attribute."),null;l.setAttribute(u,f)}for(let u in o){let f=o[u][0].length;if(f!==0){l.morphAttributes=l.morphAttributes||{},l.morphAttributes[u]=[];for(let h=0;h<f;++h){let d=[];for(let m=0;m<o[u].length;++m)d.push(o[u][m][h]);let p=dh(d);if(!p)return console.error("THREE.BufferGeometryUtils: .mergeGeometries() failed while trying to merge the "+u+" morphAttribute."),null;l.morphAttributes[u].push(p)}}}return l}function dh(i){let e,t,n,s=-1,r=0;for(let c=0;c<i.length;++c){let u=i[c];if(e===void 0&&(e=u.array.constructor),e!==u.array.constructor)return console.error("THREE.BufferGeometryUtils: .mergeAttributes() failed. BufferAttribute.array must be of consistent array types across matching attributes."),null;if(t===void 0&&(t=u.itemSize),t!==u.itemSize)return console.error("THREE.BufferGeometryUtils: .mergeAttributes() failed. BufferAttribute.itemSize must be consistent across matching attributes."),null;if(n===void 0&&(n=u.normalized),n!==u.normalized)return console.error("THREE.BufferGeometryUtils: .mergeAttributes() failed. BufferAttribute.normalized must be consistent across matching attributes."),null;if(s===-1&&(s=u.gpuType),s!==u.gpuType)return console.error("THREE.BufferGeometryUtils: .mergeAttributes() failed. BufferAttribute.gpuType must be consistent across matching attributes."),null;r+=u.count*t}let o=new e(r),a=new Pe(o,t,n),l=0;for(let c=0;c<i.length;++c){let u=i[c];if(u.isInterleavedBufferAttribute){let f=l/t;for(let h=0,d=u.count;h<d;h++)for(let p=0;p<t;p++){let m=u.getComponent(h,p);a.setComponent(h+f,p,m)}}else o.set(u.array,l);l+=u.count*t}return s!==void 0&&(a.gpuType=s),a}function mh(i){let e=ph(i.coll.map(n=>{let s=new _t;return s.setAttribute("position",n.attributes.position),s}),!1),t=new Zr(e,{maxLeafTris:8});return e.boundsTree=t,{geo:e,bvh:t}}var St={monkey:{climb:!0,drop:6.5,head:1.25},monkeyNoArm:{climb:!1,drop:6.5,head:1.25},monster:{climb:!0,drop:6.5,head:2.35,clear:0}},Dn=.55,n_=6;function gh(i,e,t=.5,n=1/0){let s=e.min.x,r=e.min.z,o=Math.ceil((e.max.x-s)/t),a=Math.ceil((e.max.z-r)/t),l=e.max.y+2,c=new ot(new b,new b(0,-1,0)),u=[],f=[],h=[],d=[],p=[],m=new Array(o*a);for(let C=0;C<a;C++)for(let N=0;N<o;N++){let I=s+(N+.5)*t,L=r+(C+.5)*t;c.origin.set(I,l,L);let U=i.raycast(c,Re).sort((D,O)=>D.distance-O.distance),F=[];for(let D of U){let O=D.point.y;if(D.face.normal.y<=.7||O>n)continue;let B=1/0;for(let W of U){if(W===D)continue;let le=W.point.y-O;(le>.02||le>-.02&&W.face.normal.y<-.5)&&(B=Math.min(B,Math.max(0,le)))}if(B<1.2||F.some(W=>Math.abs(f[W]-O)<.05))continue;let z=u.length;u.push(I),f.push(O),h.push(L),d.push(Math.min(B,99)),p.push(C*o+N),F.push(z)}F.sort((D,O)=>f[O]-f[D]),m[C*o+N]=F}let g=u.length,_={x:Float32Array.from(u),y:Float32Array.from(f),z:Float32Array.from(h),head:Float32Array.from(d),ci:Int32Array.from(p)},x=new Array(g),v=new Float32Array(g),y=new Uint8Array(g),S=[[1,0],[-1,0],[0,1],[0,-1],[1,1],[1,-1],[-1,1],[-1,-1]],A=(C,N,I)=>{let L=m[C];if(!L)return-1;let U=-1,F=I;for(let D of L){let O=Math.abs(_.y[D]-N);O<=F&&(F=O,U=D)}return U};for(let C=0;C<g;C++){let N=_.ci[C],I=N%o,L=N/o|0,U=_.y[C],F=0,D=0;for(let O=0;O<4;O++){let B=I+S[O][0],z=L+S[O][1];if(B<0||z<0||B>=o||z>=a)continue;let W=z*o+B;A(W,U,Dn)>=0&&F++,A(W,U,Dn)<0&&D++}y[C]=F>=3?1:0,v[C]=D}let T=v.slice();for(let C=0;C<g;C++){if(!y[C])continue;let N=_.ci[C],I=N%o,L=N/o|0,U=0;for(let[F,D]of S){let O=I+F,B=L+D;if(O<0||B<0||O>=o||B>=a)continue;let z=A(B*o+O,_.y[C],Dn);z>=0&&(U=Math.max(U,v[z]))}T[C]=v[C]*1.2+U*.4}let M=new ot(new b,new b);function E(C,N){let I=_.x[N]-_.x[C],L=_.z[N]-_.z[C],U=Math.hypot(I,L);M.direction.set(I/U,0,L/U);for(let F of[.35,.8]){let D=_.y[C]+Math.min(F*(_.y[N]-_.y[C]),_.y[N]-_.y[C]-.15);M.origin.set(_.x[C],D,_.z[C]);let O=i.raycastFirst(M,Re);if(!O||O.distance>U+.05||Math.abs(O.face.normal.y)>.5)return!1}return!0}for(let C=0;C<g;C++){let N=[];if(y[C]){let I=_.ci[C],L=I%o,U=I/o|0,F=_.y[C];for(let D=0;D<8;D++){let O=L+S[D][0],B=U+S[D][1];if(O<0||B<0||O>=o||B>=a)continue;let z=m[B*o+O];if(z)for(let W of z){if(!y[W])continue;let le=_.y[W]-F,te=-1;Math.abs(le)<=Dn?te=0:le>0&&le<=n_?te=1:le<0&&(te=2),!(te<0)&&(te===1&&(A(B*o+O,F,Dn)>=0||!E(C,W))||D>=4&&(te!==0||A(U*o+O,F,Dn)<0||A(B*o+L,F,Dn)<0)||N.push(W,te))}}}x[C]=N}let w=new Uint8Array(g).fill(9),P=[];for(let C=0;C<g;C++)(!y[C]||v[C]>0)&&(w[C]=0,P.push(C));for(let C=0;C<P.length;C++){let N=P[C];if(w[N]>=3)continue;let I=x[N];for(let L=0;L<I.length;L+=2){let U=I[L];I[L+1]===0&&w[U]>w[N]+1&&(w[U]=w[N]+1,P.push(U))}}return{W:o,H:a,x0:s,z0:r,cell:t,nodes:_,adj:x,pen:T,ok:y,cellNodes:m,N:g,blocked:new Uint8Array(g),clear:w}}var nl=(i,e,t)=>i===0||i===1&&t.climb||i===2&&-e<=t.drop;function Le(i,e,t=4){let{W:n,H:s,x0:r,z0:o,cell:a,cellNodes:l,nodes:c,ok:u}=i,f=Math.floor((e.x-r)/a),h=Math.floor((e.z-o)/a),d=-1,p=1/0,m=Math.ceil(t/a);for(let g=0;g<=m;g++){for(let _=h-g;_<=h+g;_++)for(let x=f-g;x<=f+g;x++){if(Math.max(Math.abs(x-f),Math.abs(_-h))!==g||x<0||_<0||x>=n||_>=s)continue;let v=l[_*n+x];if(v)for(let y of v){if(!u[y]||i.blocked[y])continue;let S=c.y[y]-e.y;if(S>1)continue;let A=c.x[y]-e.x,T=c.z[y]-e.z,M=A*A+T*T+(S<0?S*S*4:0);M<p&&(p=M,d=y)}}if(d>=0&&g*a>Math.sqrt(p)+a)break}return d}var $r=class{constructor(e=1024){this.k=new Float64Array(e),this.v=new Int32Array(e),this.size=0}clear(){this.size=0}push(e,t){if(this.size>=this.k.length){let o=new Float64Array(this.k.length*2),a=new Int32Array(this.k.length*2);o.set(this.k),a.set(this.v),this.k=o,this.v=a}let n=this.k,s=this.v,r=this.size++;for(;r>0;){let o=r-1>>1;if(n[o]<=e)break;n[r]=n[o],s[r]=s[o],r=o}n[r]=e,s[r]=t}pop(){let e=this.k,t=this.v,n=t[0],s=--this.size;if(s>0){let r=e[s],o=t[s],a=0;for(;;){let l=2*a+1;if(l>=s||(l+1<s&&e[l+1]<e[l]&&l++,e[l]>=r))break;e[a]=e[l],t[a]=t[l],a=l}e[a]=r,t[a]=o}return n}},_h=(i,e,t,n,s)=>{let r=i.x[t]-i.x[e],o=i.z[t]-i.z[e],a=i.y[t]-i.y[e];return Math.sqrt(r*r+o*o)+(n===1?1.5+a*.6:n===2?.6:0)+s[t]*.35};function xh(i,e,t,n,s=24e3,r=1){if(i.lastIters=0,e<0||t<0)return null;if(e===t)return[t];let{nodes:o,adj:a,pen:l}=i,c=i.N,u=i._g||(i._g=new Float32Array(c)),f=i._f||(i._f=new Int32Array(c)),h=i._s||(i._s=new Uint32Array(c)),d=i._c||(i._c=new Uint32Array(c));i._stamp=(i._stamp||0)+1;let p=i._stamp,m=o.x[t],g=o.y[t],_=o.z[t],x=Math.hypot(o.x[e]-m,o.z[e]-_);x>18&&(r=Math.max(r,x>45?1.9:1.5));let v=o.x,y=o.y,S=o.z,A=o.head,T=i.blocked,M=i.clear,E=n.clear||0,w=n.head,P=I=>{let L=v[I]-m,U=S[I]-_,F=y[I]-g;return(Math.sqrt(L*L+U*U)+(F<0?-F:F)*.5)*r},R=i._heap||(i._heap=new $r(4096));R.clear(),h[e]=p,u[e]=0,f[e]=-1,R.push(P(e),e);let C=0;for(;R.size&&C<s;){let I=R.pop();if(d[I]===p)continue;if(d[I]=p,C++,I===t)break;let L=a[I],U=u[I];for(let F=0;F<L.length;F+=2){let D=L[F],O=L[F+1];if(d[D]===p||T[D]||A[D]<w||M[D]<E)continue;let B=y[D]-y[I];if(!nl(O,B,n))continue;let z=U+_h(o,I,D,O,l);(h[D]!==p||z<u[D])&&(h[D]=p,u[D]=z,f[D]=I,R.push(z+P(D),D))}}if(i.lastIters=C,d[t]!==p)return null;let N=[];for(let I=t;I>=0;I=f[I])N.push(I);return N.reverse()}function il(i,e,t,n=40,s=4e3){let{nodes:r,adj:o,pen:a}=i,l=i.N,c=i._fd||(i._fd=new Float32Array(l)),u=i._ff||(i._ff=new Int32Array(l)),f=i._fs||(i._fs=new Uint32Array(l)),h=i._fc||(i._fc=new Uint32Array(l));i._fstamp=(i._fstamp||0)+1;let d=i._fstamp,p=[],m={list:p,d:c,f:u,st:d,seen:f};if(e<0)return m;let g=i._fheap||(i._fheap=new $r(4096));g.clear(),f[e]=d,c[e]=0,u[e]=-1,g.push(0,e);let _=r.y,x=r.head,v=i.blocked,y=i.clear,S=t.clear||0,A=t.head;for(;g.size&&p.length<s;){let T=g.pop();if(h[T]===d)continue;let M=c[T];if(M>n)break;h[T]=d,p.push(T);let E=o[T];for(let w=0;w<E.length;w+=2){let P=E[w],R=E[w+1];if(h[P]===d||v[P]||x[P]<A||y[P]<S||!nl(R,_[P]-_[T],t))continue;let C=M+_h(r,T,P,R,a);(f[P]!==d||C<c[P])&&(f[P]=d,c[P]=C,u[P]=T,g.push(C,P))}}return m}function sl(i,e){let t=[];if(i.seen[e]!==i.st)return t;for(let n=e;n>=0;n=i.f[n])t.push(n);return t.reverse()}function Jr(i,e,t,n){if(n=n||new Uint8Array(i.N),n.fill(0),e<0)return n;let{nodes:s,adj:r}=i,o=[e];for(n[e]=1;o.length;){let a=o.pop(),l=r[a];for(let c=0;c<l.length;c+=2){let u=l[c],f=l[c+1];n[u]||i.blocked[u]||s.head[u]<t.head||i.clear[u]<(t.clear||0)||nl(f,s.y[u]-s.y[a],t)&&(n[u]=1,o.push(u))}}return n}var Fe=new Ie,wi=new K,yh=new b,vh=new b,me=new b,ge=new ot(new b,new b),Ai=new b,Kr=new b;function rl(i,e){let t=i.bvh;Fe.start.set(e.pos.x,e.pos.y+e.r,e.pos.z),Fe.end.set(e.pos.x,e.pos.y+e.r+e.h,e.pos.z);let n=!1,s=0,r=0,o=0,a=0,l=!1;for(let c=0;c<3;c++){let u=!1;wi.makeEmpty(),wi.expandByPoint(Fe.start),wi.expandByPoint(Fe.end),wi.min.addScalar(-e.r),wi.max.addScalar(e.r),t.shapecast({intersectsBounds:f=>f.intersectsBox(wi),intersectsTriangle:f=>{let h=f.closestPointToSegment(Fe,yh,vh);if(h<e.r){h<1e-5?(me.copy(f.getNormal(Ai)),me.y<0&&Math.abs(me.y)>.7&&me.negate()):me.copy(vh).sub(yh).divideScalar(h);let d=e.r-h;Fe.start.addScaledVector(me,d),Fe.end.addScaledVector(me,d),me.y>.45?(n=!0,s=Math.max(s,me.y)):me.y<-.6?l=!0:Math.abs(me.y)<.45&&(r+=me.x,o+=me.z,a++),u=!0}}});for(let f of i.blockers){if(!f.on)continue;let h=br.clamp((f.box.min.y+f.box.max.y)/2,Fe.start.y,Fe.end.y);Kr.set(Fe.start.x,h,Fe.start.z),f.box.clampPoint(Kr,Ai);let d=Kr.distanceTo(Ai);if(d<e.r&&d>1e-5){me.copy(Kr).sub(Ai).divideScalar(d);let p=e.r-d;Fe.start.addScaledVector(me,p),Fe.end.addScaledVector(me,p),Math.abs(me.y)<.5?(r+=me.x,o+=me.z,a++):me.y>.55&&(n=!0),u=!0}}if(!u)break}if(e.pos.set(Fe.start.x,Fe.start.y-e.r,Fe.start.z),e.ground=n,n&&e.vel.y<0&&(e.vel.y=0),l&&e.vel.y>0&&(e.vel.y=0),a){let c=Math.hypot(r,o)||1;r/=c,o/=c,e.wallN=e.wallN||new b,e.wallN.set(r,0,o);let u=e.vel.x*r+e.vel.z*o;u<0&&(e.vel.x-=r*u,e.vel.z-=o*u)}else e.wallN=null}function Sh(i,e,t,n,s){let r=Math.hypot(t,n);if(r<.01)return!1;ge.origin.set(e.pos.x+t/r*(e.r+.18),e.pos.y+s+.05,e.pos.z+n/r*(e.r+.18)),ge.direction.set(0,-1,0);let o=i.bvh.raycastFirst(ge,Re);if(!o||o.distance>s+.04||o.face.normal.y<.7)return!1;let a=o.point.y;if(a-e.pos.y<.06)return!1;ge.origin.set(ge.origin.x,a+.05,ge.origin.z),ge.direction.set(0,1,0);let l=i.bvh.raycastFirst(ge,Re);return l&&l.distance<e.h+e.r*2?!1:(e.pos.y=a+.02,e.vel.y<0&&(e.vel.y=0),!0)}function Ct(i,e,t){me.subVectors(t,e);let n=me.length();if(n<.01)return!0;ge.origin.copy(e),ge.direction.copy(me).divideScalar(n);let s=i.bvh.raycastFirst(ge,Re);if(s&&s.distance<n-.05)return!1;for(let r of i.blockers)if(r.on&&ge.intersectsBox(r.box)&&ge.origin.distanceTo(ge.intersectBox(r.box,Ai))<n)return!1;return!0}function Pt(i,e,t,n){ge.origin.copy(e),ge.direction.copy(t);let s=i.bvh.raycastFirst(ge,Re),r=s&&s.distance<n?s.distance:n;for(let o of i.blockers)if(o.on){let a=ge.intersectBox(o.box,Ai);a&&(r=Math.min(r,e.distanceTo(a)))}return r}function Mh(i,e){ge.origin.copy(e),ge.direction.set(0,1,0);let t=i.bvh.raycastFirst(ge,Re);if(!t||t.face.normal.y<=.5)return!1;ge.direction.set(0,-1,0);let n=i.bvh.raycastFirst(ge,Re);return!!n&&n.face.normal.y<-.5}var Qr={song:{name:"S\u1ED1ng s\xF3t",time:210,door:75,desc:"Tr\u1ED1n Qu\xE1i Kh\u1EC9 cho t\u1EDBi khi c\u1EEDa tho\xE1t m\u1EDF, r\u1ED3i ch\u1EA1y ra c\u1EEDa. B\u1ECB b\u1EAFt l\xE0 b\u1ECB lo\u1EA1i."},nhiem:{name:"L\xE2y nhi\u1EC5m",time:180,desc:"Kh\u1EC9 b\u1ECB b\u1EAFt ho\xE1 th\xE0nh qu\xE1i v\xE0 \u0111i s\u0103n c\xF9ng. C\xF2n m\u1ED9t con s\u1ED1ng \u0111\u1EBFn h\u1EBFt gi\u1EDD l\xE0 th\u1EAFng."},thoat:{name:"Ch\u1EA1y tr\u1ED1n",time:270,desc:"C\xF9ng nhau s\u1EEDa 4 tr\u1EA1m \u0111i\u1EC7n \u0111\u1EC3 m\u1EDF 2 c\u1ED5ng, r\u1ED3i ch\u1EA1y ra ngo\xE0i."}},On="Qu\xE1i Kh\u1EC9",bh={de:{name:"D\u1EC5",walk:6.8,run:10,climb:3.9,react:.45,lungeP:.25,atk:1.5,vision:22,hear:7,mash:5,aim:.13,flee:10,think:.35},vua:{name:"V\u1EEBa",walk:7.3,run:10.7,climb:4.4,react:.25,lungeP:.5,atk:1.15,vision:30,hear:9,mash:7,aim:.07,flee:14,think:.25},kho:{name:"Kh\xF3",walk:7.8,run:11.4,climb:4.9,react:.1,lungeP:.8,atk:.85,vision:38,hear:11,mash:9,aim:.035,flee:18,think:.18}},jr={walk:7.4,run:11.2,climb:4.8,climbRun:6},Ri={v:15,t:.26,cd:5,safe:.35},Wt={max:2,re:16,stun:1.8,imm:4,life:75,r:1.15},pn={ammo:3,cd:1.1,stun:1.8,imm:9,respawn:60,max:3},Rh={n:3,r:1.7},ol={every:30,show:5},i_=["M\xEDt","\u1ED4i","Na","S\u1EA5u","B\u01B0\u1EDFi","Ch\xF4m","V\u1EA3i","Nh\xE3n","D\u1EEBa","Kh\u1EBF","M\u1EADn","Xo\xE0i","C\xF3c","L\u1EF1u"];var Th=["cocoa","black","honey","ivory","lagoon","cocoa","honey","black","lagoon","ivory","cocoa"],Mt=()=>new b,V=Mt(),Z=Mt(),Se=Mt(),Xt=Mt(),Ge=new ot;function Ch(i,e,t){let n={src:i,bvh:e.bvh,nav:t,blockers:[],markers:i.markers,climbMax:i.climbMax??1/0,play:i.play||i.bounds.clone().expandByScalar(1.5)};for(let s of i.markers.exit){let r=new b(-s.out.z,0,s.out.x),o=new b(Math.abs(r.x)*s.w/2+Math.abs(s.out.x)*.45,2.4,Math.abs(r.z)*s.w/2+Math.abs(s.out.z)*.45),a=s.p.clone();a.y+=2.4;let l=new K(a.clone().sub(o),a.clone().add(o));n.blockers.push({box:l,on:!0,exit:s})}return hl(n),n}function hl(i){let e=i.nav;e.blocked.fill(0),e.blockVer=(e.blockVer||0)+1;let t=new K;for(let n of i.blockers)if(n.on){t.copy(n.box).expandByScalar(.35);for(let s=0;s<e.N;s++){let r=e.nodes.x[s],o=e.nodes.z[s],a=e.nodes.y[s];r>=t.min.x&&r<=t.max.x&&o>=t.min.z&&o<=t.max.z&&a>=t.min.y-1&&a<=t.max.y&&(e.blocked[s]=1)}}}function xs(i,e,t,n,s){let r=[];for(let a=0;a<i.N;a++)e[a]&&(!s||s(a))&&r.push(a);for(let a=r.length-1;a>0;a--){let l=Math.random()*(a+1)|0;[r[a],r[l]]=[r[l],r[a]]}let o=[];for(let a of r){if(o.length>=t)break;let l=i.nodes.x[a],c=i.nodes.y[a],u=i.nodes.z[a];o.every(f=>Math.hypot(f.x-l,f.z-u,(f.y-c)*2)>=n)&&o.push(new b(l,c,u))}return o}function Ph(i,e){let t=i.nav,n=i.markers,s=e.mode||"song",r=bh[e.diff||"vua"],o=bh.vua,a=e.humans||null,l=a?e.monsterIdx??-1:-1,c=a?"monkey":e.role==="random"?Math.random()<1/Math.max(2,e.players||10)*2?"monster":"monkey":e.role||"monkey",u={world:i,mode:s,role:c,diff:e.diff||"vua",t:0,left:Qr[s].time,releaseT:7,phase:"play",over:null,chars:[],ev:[],peelsOut:[],peelId:0,pickups:[],coins:[],tasks:[],bins:[],exitsOpen:!1,openIdx:[],door:-1,escaped:0,noise:[],reachUnion:new Uint8Array(t.N),reachT:0,player:null};i.blockers.forEach(M=>M.on=!0),hl(i);let f=ln(e.players||10,4,12);s==="song"&&n.exit.length&&(u.door=Math.random()*n.exit.length|0);let h=(n.monster[0]||n.monkey[0]||new b).clone(),d=Eh(u,"monster",a?l>=0:c==="monster",On);a&&l>=0&&(d.uid=a[l].uid,d.name=a[l].name,d.skin=a[l].skin||"maw",d.weap=a[l].weap||"saw");let p=a?a.filter((M,E)=>E!==l):null;d.pos.copy(h),d.yaw=Math.atan2(-h.x,-h.z);let m=Le(t,(n.monkey[0]||new b).clone().setY(.5),8),g=Jr(t,m,St.monkey),_=n.monkey.length>=f-1?n.monkey:n.monkey.concat(xs(t,g,f,2,M=>t.nodes.y[M]<.5)),x=i_.slice().sort(()=>Math.random()-.5),v=0;for(let M=0;M<f-1;M++){let E=p?p[M]:null,w=p?!!E:c==="monkey"&&M===0,P=!w&&e.bots?e.bots[v++]:null,R=Eh(u,"monkey",w,E?E.name:w?"B\u1EA1n":P?P.name:x[M]),C=E||e;R.fur=w?C.fur||"cocoa":P?P.fur:Th[(M+(Math.random()*5|0))%Th.length],R.hat=w?C.hat!==!1:Math.random()<.7,R.scarf=w?C.scarf!==!1:Math.random()<.7,E&&(R.uid=E.uid),R.pos.copy(_[M%_.length]),R.pos.x+=M>=_.length?Ve(-1,1):0,R.yaw=Ve(an)}if(c==="monster"&&(d.name="B\u1EA1n"),a&&l>=0||(d.skin=c==="monster"?e.skin||"maw":Ht(["maw","maw","hollow","hollow","black","umber","sulfur","ivory"]),d.weap=c==="monster"?e.weap||"saw":Ht(["saw","saw","cleaver","cleaver","talons"])),u.player=a?null:u.chars.find(M=>M.isPlayer),e.allBots)for(let M of u.chars)M.bot=!0;let y=(n.gun.length?n.gun:xs(t,g,pn.max,22)).slice(0,pn.max);for(let M of y)u.pickups.push({p:M.clone(),on:!0,ammo:pn.ammo,t:0,temp:!1});for(let M of xs(t,g,Rh.n,26,E=>t.nodes.y[E]<.5&&t.nodes.head[E]>2.4))u.bins.push({p:M.clone(),pulse:0});let S=(i.play.max.x-i.play.min.x)*(i.play.max.z-i.play.min.z),A=ln(Math.round(S/95),46,120),T=n.coin.length>=15?n.coin:n.coin.concat(xs(t,g,A-n.coin.length,3.2));for(let M of T)u.coins.push({p:M.clone().setY(M.y+.6),on:!0,t:0});if(s==="thoat"){let M=Jr(t,Le(t,h.clone().setY(.5),8),St.monster),E=n.task.slice(0,4);E.length<4&&(E=E.concat(xs(t,M,4-E.length,14,w=>g[w])));for(let w of E)u.tasks.push({p:w.clone(),prog:0,done:!1,who:0})}for(let M of u.chars){let E=Le(t,M.pos.clone().setY(M.pos.y+.5),6);E>=0&&(M.pos.y=Math.max(M.pos.y,t.nodes.y[E]+.02))}return u.D=r,u.ND=o,u.diffFor=M=>M.kind==="monkey"==(c==="monkey")?o:r,u.step=M=>s_(u,M),u.fire=(M,E)=>Fh(u,M,E),u.openExits=()=>{for(let M of u.tasks)M.done=!0,M.prog=1;pl(u,u.door>=0?[u.door]:null)},u.feed=(M,E)=>u.ev.push({t:"feed",text:M,cls:E}),u.feed(Qr[s].name+": "+Qr[s].desc,"sys"),Ih(u),u}function Eh(i,e,t,n){let s={id:i.chars.length,kind:e,infected:!1,isPlayer:t,bot:!t,name:n,fur:9067059,pos:Mt(),vel:Mt(),yaw:0,r:e==="monkey"?.38:.48,h:e==="monkey"?.45:1.35,ground:!1,wallN:null,lastN:Mt(),climbing:!1,climbCd:0,gait:0,stride:0,landT:0,landV:0,stamina:100,arms:2,health:100,alive:!0,escaped:!1,grabbedBy:null,holding:null,escapeBar:0,mashAcc:0,stunT:0,stunImm:0,emoteT:0,slashT:0,slashCd:0,slashPend:0,ripT:0,wallJumpT:0,dashT:0,dashCd:0,peels:Wt.max,peelRe:0,carry:0,lungeT:0,lungeCd:2,grabCd:0,attackCd:0,roarCd:6,fireCd:0,invulnT:0,gun:null,leapT:0,hand2:!1,killK:0,killT:0,killD:0,limb:0,ripCd:0,thrown:null,inp:{x:0,z:0,sprint:!1,jump:!1,fire:!1,grab:!1,lunge:!1,roar:!1,use:!1,mash:0,drop:!1,aim:null,emote:!1,slash:!1,peel:!1},ai:{bad:new Map,unreach:new Map,pBest:1e9,pT:0,pk:-1,t:Ve(.3),path:null,pi:0,mode:"wander",goalP:null,stuckT:0,lastP:Mt(),chkT:0,idleT:0,target:null,mem:new Map,grabT:0,atkT:.6,reach:null,reachT:0,fireT:.4,strafe:Ve()<.5?1:-1},st:{alive:0,coins:0,freed:0,catches:0,hits:0,tasks:0}};return i.chars.push(s),s}var ct=(i,e)=>e.set(i.pos.x,i.pos.y+i.r+i.h*.5,i.pos.z),Ii=(i,e)=>e.set(i.pos.x,i.pos.y+i.r*2+i.h*.85,i.pos.z),qt=(i,e)=>e.set(Math.sin(i.yaw),0,Math.cos(i.yaw)),Ni=i=>i.alive&&i.kind==="monster",We=i=>i.alive&&!i.escaped&&i.kind==="monkey"&&!i.thrown,H=(i,e,t)=>i.ev.push({t:"sfx",n:e,x:t?t.x:null,y:t?t.y:null,z:t?t.z:null});function Ih(i){let e=i.world.nav;(!i.reachCache||i.reachCache.ver!==e.blockVer)&&(i.reachCache={ver:e.blockVer,sets:[]});let t=i.reachCache.sets,n=[];for(let s of i.chars){if(!Ni(s))continue;let r=Le(e,V.copy(s.pos).setY(s.pos.y+.4),4);if(r<0)continue;let o=t.find(a=>a[r]);o||(o=Jr(e,r,St.monster),t.push(o),t.length>6&&t.shift()),s.ai.reach=o,n.includes(o)||n.push(o)}if(n.length===1){i.reachUnion.set(n[0]);return}i.reachUnion.fill(0);for(let s of n)for(let r=0;r<e.N;r++)s[r]&&(i.reachUnion[r]=1)}function s_(i,e){if(i.over){i.t+=e;return}i.t+=e,i.left-=e,i.frame=(i.frame||0)+1,i.thinks=0,i.pathIt=0;for(let t of i.chars)t.prev||(t.prev=Mt()),t.prev.copy(t.pos),t.pyaw=t.yaw,t.pgait=t.gait;if(i.mode==="song"&&!i.exitsOpen&&i.door>=0&&i.left<=Qr.song.door&&pl(i,[i.door]),i.releaseT>0&&(i.releaseT-=e,i.releaseT<=0&&(i.ev.push({t:"banner",text:On.toUpperCase()+" \u0110\xC3 \u0110\u01AF\u1EE2C TH\u1EA2!"}),H(i,"roar",i.chars[0].pos))),i.reachT-=e,i.reachT<=0&&(i.reachT=1,Ih(i)),i.bellT==null&&(i.bellT=ol.every),i.revealT>0&&(i.revealT-=e),i.bellT-=e,i.bellT<=0){i.bellT=ol.every,i.revealT=ol.show,H(i,"bell"),i.ev.push({t:"bell"});for(let t of i.chars)t.isPlayer&&t.alive&&!t.escaped&&i.ev.push({t:"banner",to:t.id,text:t.kind==="monster"?"CHU\xD4NG! TH\u1EA4Y KH\u1EC8 XUY\xCAN T\u01AF\u1EDCNG":"CHU\xD4NG! QU\xC1I \u0110ANG TH\u1EA4Y B\u1EA0N"})}R_(i,e);for(let t of i.chars)!t.alive||t.escaped||t.thrown||t.bot&&(t.kind==="monkey"?P_:D_)(i,t,e);for(let t of i.chars)if(!(!t.alive||t.escaped)){t.st.alive+=e;for(let n of["stunT","stunImm","lungeT","lungeCd","grabCd","attackCd","roarCd","fireCd","invulnT","climbCd","leapT","mantleT","emoteT","ripT","slashT","slashCd","wallJumpT","vaultT","dashT","dashCd","flipT","tauntCd","climbBoostT","glideT","ripCd"])t[n]>0&&(t[n]-=e);t.grabbedBy||t.thrown||(t.kind==="monkey"?a_(i,t,e):l_(i,t,e),t.inp.slash&&t.slashCd<=0&&!t.holding&&t.stunT<=0&&!(t.ripT>0)&&!(t.kind==="monster"&&!t.infected&&i.releaseT>0)&&u_(i,t),t.slashPend>0&&(t.slashPend-=e,t.slashPend<=0&&h_(i,t)),t.inp.fire&&t.gun&&Fh(i,t,t.inp.aim),t.inp.drop&&t.gun&&Ss(i,t),t.inp.emote&&t.ground&&!t.holding&&(t.emoteT=t.emoteT>0?0:3,t.emoteT&&H(i,"emote",t.pos)),t.emoteT>0&&(_e(t.vel.x,t.vel.z)>1.2||!t.ground)&&(t.emoteT=0))}for(let t of i.chars){if(!t.alive||t.escaped||t.grabbedBy||t.thrown)continue;t.climbing||(t.vel.y-=22*e*(t.glideT>0?.35:1)),t.vel.y<-20&&(t.vel.y=-20);let n=Math.min(4,Math.ceil(t.vel.length()*e/(t.r*.7)));if(n>1)for(let s=1;s<n;s++)t.pos.addScaledVector(t.vel,e/n),rl(i.world,t);t.pos.addScaledVector(t.vel,n>1?e/n:e)}o_(i);for(let t of i.chars){if(!t.alive||t.escaped||t.grabbedBy||t.thrown)continue;let n=t.ground,s=t.vel.y;rl(i.world,t),!n&&t.ground&&s<-3&&(t.landT=.22,t.landV=Math.min(1,-s/14),t.kind==="monster"&&s<-7&&H(i,"thud",t.pos)),t.ground&&(t.airCap=0),t.landT>0&&(t.landT-=e),t.stride=(t.stride||0)+_e(t.vel.x,t.vel.z)*e,t.wallN&&t.ground&&!t.climbing&&_e(t.vel.x,t.vel.z)>.3&&Sh(i.world,t,t.vel.x,t.vel.z,.6),(i.frame+t.id)%20===0&&Mh(i.world,ct(t,V))&&r_(i,t);let r=i.world.play;(t.pos.y<r.min.y-6||t.pos.x<r.min.x||t.pos.x>r.max.x||t.pos.z<r.min.z||t.pos.z>r.max.z)&&Nh(i,t)}w_(i,e),x_(i,e),v_(i,e),A_(i,e),d_(i,e);for(let t of i.chars){let n=t.inp;n.jump=n.fire=n.grab=n.lunge=n.roar=n.drop=n.emote=n.slash=n.peel=!1,n.mash=0}C_(i)}function r_(i,e){let t=i.world.nav,n=Le(t,Z.copy(e.pos).setY(e.pos.y+.3),6);if(n<0)return Nh(i,e);e.pos.set(t.nodes.x[n],t.nodes.y[n]+.05,t.nodes.z[n]),e.vel.set(0,0,0),e.climbing=!1}function Nh(i,e){let t=i.world.nav,n=i.world.markers,s=e.kind==="monkey"?Ht(n.monkey):n.monster[0]||n.monkey[0],r=Le(t,V.copy(s).setY(s.y+.4),10);r>=0?e.pos.set(t.nodes.x[r],t.nodes.y[r]+.05,t.nodes.z[r]):e.pos.copy(s),e.vel.set(0,0,0),e.climbing=!1,e.ai.path=null}function o_(i){let e=i.chars;for(let t=0;t<e.length;t++){let n=e[t];if(!(!n.alive||n.escaped||n.grabbedBy||n.thrown))for(let s=t+1;s<e.length;s++){let r=e[s];if(!r.alive||r.escaped||r.grabbedBy||r.thrown||n.holding===r||r.holding===n)continue;let o=r.pos.x-n.pos.x,a=r.pos.z-n.pos.z,l=n.r+r.r;if(Math.abs(o)>l||Math.abs(a)>l)continue;let c=n.pos.y+n.r*2+n.h,u=r.pos.y+r.r*2+r.h;if(n.pos.y>u-.2||r.pos.y>c-.2)continue;let f=Math.hypot(o,a);if(f>=l)continue;let h,d;if(f<1e-4){let v=Ve(an);h=Math.cos(v),d=Math.sin(v),f=0}else h=o/f,d=a/f;let p=n.kind==="monster"?3:1,m=r.kind==="monster"?3:1,g=l-f,_=m/(p+m),x=p/(p+m);n.pos.x-=h*g*_,n.pos.z-=d*g*_,r.pos.x+=h*g*x,r.pos.z+=d*g*x}}}var Lh=new b(0,-1,0);function Dh(i,e,t,n,s){let r=e.pos.x-t.x*(e.r+.22),o=e.pos.z-t.z*(e.r+.22),a=-1;for(let u of[.8,1.3,n]){Ge.origin.set(r,e.pos.y+u+.25,o),Ge.direction.copy(Lh);let f=i.world.bvh.raycastFirst(Ge,Re);if(!f||f.face.normal.y<.7)continue;let h=f.point.y-e.pos.y;if(h<.25||h>Math.min(u+.05,n))continue;Ge.origin.set(r,f.point.y+.05,o),Ge.direction.set(0,1,0);let d=i.world.bvh.raycastFirst(Ge,Re);if(!(d&&d.distance<1)){a=h;break}}if(a<0)return!1;e.vel.y=Math.sqrt(44*(a+.35));let l=-(e.vel.x*t.x+e.vel.z*t.z),c=Math.max(l,s);return e.vel.x=-t.x*c,e.vel.z=-t.z*c,e.climbing=!1,e.ground=!1,e.mantleT=.3,e.climbCd=.3,e.vaultT=.6,e.vaultX=-t.x,e.vaultZ=-t.z,e.vaultF=c,H(i,"climb",e.pos),!0}function Uh(i){if(!(i.vaultT>0)||i.ground||i.climbing)return;let e=i.vel.x*i.vaultX+i.vel.z*i.vaultZ;e<i.vaultF&&(i.vel.x+=i.vaultX*(i.vaultF-e),i.vel.z+=i.vaultZ*(i.vaultF-e))}var Qe={walk:5.6,sprint:8.6,accel:18,turnAccel:30,brake:12,airAccel:9,airCap:13,jump:8.8,coyote:.14,buffer:.16,push:1.1};function a_(i,e,t){let n=e.inp,s=n.x,r=n.z,o=_e(s,r),a=Math.min(1,o);o>.001&&(s/=o,r/=o);let l=[.55,.8,1][e.arms];if(e.jumpBuf=Math.max(0,(e.jumpBuf||0)-t),e.coyote=Math.max(0,(e.coyote||0)-t),e.kickCd=Math.max(0,(e.kickCd||0)-t),n.jump&&(e.jumpBuf=Qe.buffer),e.ground&&(e.coyote=Qe.coyote),e.stunT>0){if(e.ground){let g=Math.exp(-5*t);e.vel.x*=g,e.vel.z*=g}e.climbing=!1;return}if(e.peels<Wt.max&&(e.peelRe+=t,e.peelRe>=Wt.re&&(e.peelRe=0,e.peels++)),n.peel&&e.peels>0&&!e.climbing&&f_(i,e),n.lunge&&e.dashCd<=0&&!e.climbing){let g=s,_=r;a<.1&&(qt(e,V),g=V.x,_=V.z),e.dashT=Ri.t,e.dashCd=Ri.cd,e.invulnT=Math.max(e.invulnT,Ri.safe),e.vel.x=g*Ri.v,e.vel.z=_*Ri.v,e.ground||(e.vel.y=Math.max(e.vel.y,1.5)),e.airCap=Ri.v,e.emoteT=0,H(i,"leap",e.pos),i.ev.push({t:"dash",id:e.id})}if(e.dashT>0){e.stamina=Math.min(100,e.stamina+10*t);return}let c=n.sprint&&e.stamina>4&&a>.1;c?e.stamina=Math.max(0,e.stamina-22*t):e.stamina=Math.min(100,e.stamina+(n.sprint?6:16)*t),a>.1&&!(e.isPlayer&&n.face!=null&&(e.gun||n.fp))&&(e.yaw+=wt(e.yaw,Math.atan2(s,r))*Math.min(1,12*t)),e.isPlayer&&(e.gun||n.fp)&&n.face!=null&&(e.yaw+=wt(e.yaw,n.face)*Math.min(1,16*t));let u=e.wallN,f=u?-(s*u.x+r*u.z):0;if(Uh(e),u&&e.arms>0&&(e.ground||e.coyote>0||e.vaultT>0)&&!e.climbing&&a>.1&&f>.5&&e.climbCd<=0&&Dh(i,e,u,1.75,4.6))return;let h=e.arms>0&&u&&a>.1&&f>.5&&e.climbCd<=0&&(!e.bot||n.climb)&&e.pos.y<i.world.climbMax,d=e.climbing&&e.isPlayer&&n.kf!=null&&u&&e.arms>0;if(d&&!(n.kf<-.1&&e.ground)&&(h=!0),!h&&e.wallJumpT>0&&e.arms>0&&u&&!e.ground&&e.climbCd<=0&&e.bounceDir&&-(e.bounceDir.x*u.x+e.bounceDir.z*u.z)>.45&&e.pos.y<i.world.climbMax&&(h=!0,e.climbing||(e.autoGrip=!0)),e.climbing&&e.autoGrip&&u&&f>-.5&&(h=!0),h&&!e.climbing){let g=!1;for(let _ of[.3,.75]){Ge.origin.set(e.pos.x,e.pos.y+_,e.pos.z),Ge.direction.set(-u.x,0,-u.z);let x=i.world.bvh.raycastFirst(Ge,Re);x&&x.distance<e.r+.35&&Math.abs(x.face.normal.y)<.5&&(g=!0)}g&&(e.climbing=!0,e.vel.y=Math.max(e.vel.y,0))}if(e.climbing)if(!u)e.vel.y=e.climbBoostT>0?Math.min(Math.max(e.vel.y,4.8),5.2):Math.max(e.vel.y,4.8),e.climbBoostT=0,e.vel.x=-e.lastN.x*3.4,e.vel.z=-e.lastN.z*3.4,e.climbing=!1,e.climbCd=.25,e.mantleT=.35;else if(e.pos.y>=i.world.climbMax)e.climbing=!1,e.climbCd=1.2,e.vel.set(u.x*2,0,u.z*2);else if(!h&&e.jumpBuf<=0)e.climbing=!1,e.autoGrip=!1;else{e.lastN.copy(u);let g=e.gait||0;e.gait=g+t*(c?2.5:1.9)*((d?Math.abs(n.kf||0)<.1&&Math.abs(n.ks||0)<.1:e.autoGrip&&f<=.5)?.15:1),Math.floor(e.gait*2)!==Math.floor(g*2)&&H(i,"climb",e.pos),f>.5&&(e.autoGrip=!1);let x=(d?Math.abs(n.kf)<.1:e.autoGrip&&f<=.5)?-.25:(c?4.7:3.5)*l*(.82+.18*Math.cos(e.gait*an*2)),v=-s*u.z+r*u.x;d&&(v=-(n.ks||0),n.kf<-.1&&(x=-3.2)),e.climbBoostT>0&&(x=vs.cub*l);let y=Math.min(1,14*t);if(e.vel.x+=(-u.x*1.2-u.z*v*1.8-e.vel.x)*y,e.vel.z+=(-u.z*1.2+u.x*v*1.8-e.vel.z)*y,e.vel.y+=(x-e.vel.y)*y,e.jumpBuf>0){Oh(i,e,u,n)||wh(i,e,u,s,r,a);return}return}let p=(c?Qe.sprint:Qe.walk)*l,m=_e(e.vel.x,e.vel.z);if(e.ground)if(a>.1){let g=e.gait||0;if(e.gait=g+t*(1.2+m*.36),Math.floor(e.gait*2)!==Math.floor(g*2)&&(H(i,"push",e.pos),m>1.5&&m<p*1.12)){e.vel.x+=s*Qe.push*a,e.vel.z+=r*Qe.push*a;let M=_e(e.vel.x,e.vel.z),E=p*1.12;M>E&&(e.vel.x*=E/M,e.vel.z*=E/M)}let _=s*p*a,x=r*p*a,v=_-e.vel.x,y=x-e.vel.z,S=_e(v,y),A=m>.5?(e.vel.x*s+e.vel.z*r)/m:1,T=(A<.3?Qe.turnAccel:Qe.accel)*t;m>p*1.02&&A>.7&&(T=4*t),S>T&&(v*=T/S,y*=T/S),e.vel.x+=v,e.vel.z+=y}else{let g=Qe.brake*t;m<=g?(e.vel.x=0,e.vel.z=0):(e.vel.x-=e.vel.x/m*g,e.vel.z-=e.vel.z/m*g)}else{e.vel.x+=s*Qe.airAccel*t*a,e.vel.z+=r*Qe.airAccel*t*a;let g=_e(e.vel.x,e.vel.z),_=Math.max(Qe.airCap,e.airCap||0);g>_&&(e.vel.x*=_/g,e.vel.z*=_/g),e.jumpBuf>0&&e.coyote<=0&&u&&e.arms>0&&e.kickCd<=0&&(wh(i,e,u,s,r,a),e.kickCd=.35)}if(e.jumpBuf>0&&e.coyote>0&&e.arms>0){let g=c_(i,e,3.4);if(g){let _=g.pos.x-e.pos.x,x=g.pos.z-e.pos.z,v=Math.hypot(_,x)||1,y=_/v,S=x/v;if((a>.1?s*y+r*S:1)>.35){if(a>.1){y=y*.6+s*.4,S=S*.6+r*.4;let M=Math.hypot(y,S)||1;y/=M,S/=M}let T=Math.max(9.5,_e(e.vel.x,e.vel.z))*[.8,.9,1][e.arms];e.vel.set(y*T,11.6,S*T),e.airCap=T+.3,e.yaw=Math.atan2(y,S),e.ground=!1,e.coyote=0,e.jumpBuf=0,e.flipT=.75,e.leapT=.5,H(i,"leap",e.pos),e.tauntCd<=0&&(e.tauntCd=4,H(i,"emote",e.pos),i.feed(e.name+" l\u1ED9n qua \u0111\u1EA7u "+g.name+", tr\xEAu t\u1EE9c qu\xE1i!","good"));return}}}if(!e.ground&&e.vel.y<0&&e.arms>0)for(let g of i.chars){if(g.kind!=="monster"||!g.alive||g.escaped)continue;let _=g.pos.y+g.r*2+g.h,x=e.pos.x-g.pos.x,v=e.pos.z-g.pos.z;if(e.pos.y<_-.45||e.pos.y>_+.35||_e(x,v)>g.r+e.r+.15)continue;e.pos.y=Math.max(e.pos.y,_),e.vel.y=9.6,e.flipT=.6,e.coyote=0,e.jumpBuf=0;let y=_e(x,v);y>.05&&(e.vel.x+=x/y*3,e.vel.z+=v/y*3,e.airCap=Math.max(e.airCap||0,_e(e.vel.x,e.vel.z))),H(i,"emote",e.pos),e.tauntCd<=0&&(e.tauntCd=4,i.feed(e.name+" nh\u1EA3y l\xEAn \u0111\u1EA7u "+g.name+" r\u1ED3i b\u1EADt \u0111i!","good"));break}if(e.jumpBuf>0&&e.coyote>0){e.vel.y=Qe.jump,e.vel.x+=s*3*a,e.vel.z+=r*3*a;let g=_e(e.vel.x,e.vel.z);e.airCap=g,e.ground=!1,e.coyote=0,e.jumpBuf=0,H(i,"leap",e.pos),e.leapT=.5}}function l_(i,e,t){let n=e.inp;if(!e.infected&&i.releaseT>0){e.vel.x=e.vel.z=0,e.climbing=!1;return}if(e.stunT>0){let g=Math.exp(-6*t);e.vel.x*=g,e.vel.z*=g,e.climbing=!1;return}if(e.ripT>0){let g=Math.exp(-10*t);e.vel.x*=g,e.vel.z*=g,e.climbing=!1;return}let s=i.diffFor(e),r=n.x,o=n.z,a=_e(r,o),l=Math.min(1,a);a>.001&&(r/=a,o/=a);let c=e.isPlayer?jr.run:s.run,u=e.isPlayer?jr.walk:s.walk,f=(n.sprint?c:u)*(e.infected?.94:1)*(e.holding?e.killK?.15:e.hand2?.55:.7:1)*l,h=e.wallN,d=h?-(r*h.x+o*h.z):0;if(Uh(e),h&&(e.ground||e.vaultT>0)&&!e.climbing&&!e.holding&&e.lungeT<=0&&l>.1&&d>.5&&e.climbCd<=0&&Dh(i,e,h,2,5.2))return;let p=!e.holding&&e.lungeT<=0&&h&&l>.1&&d>.5&&e.climbCd<=0&&(!e.bot||n.climb)&&e.pos.y<i.world.climbMax,m=e.climbing&&e.isPlayer&&n.kf!=null&&h&&!e.holding;if(m&&!(n.kf<-.1&&e.ground)&&(p=!0),!p&&e.isPlayer&&e.wallJumpT>0&&h&&!e.ground&&!e.holding&&e.climbCd<=0&&e.bounceDir&&-(e.bounceDir.x*h.x+e.bounceDir.z*h.z)>.45&&e.pos.y<i.world.climbMax&&(p=!0),p&&!e.climbing){let g=!1;for(let _ of[.35,1.1]){Ge.origin.set(e.pos.x,e.pos.y+_,e.pos.z),Ge.direction.set(-h.x,0,-h.z);let x=i.world.bvh.raycastFirst(Ge,Re);x&&x.distance<e.r+.4&&Math.abs(x.face.normal.y)<.5&&(g=!0)}g&&(e.climbing=!0,e.vel.y=Math.max(e.vel.y,0),H(i,"scrape",e.pos))}if(e.climbing)if(!h)e.vel.y=e.climbBoostT>0?Math.min(Math.max(e.vel.y,5),5.6):Math.max(e.vel.y,5),e.climbBoostT=0,e.vel.x=-e.lastN.x*3.8,e.vel.z=-e.lastN.z*3.8,e.climbing=!1,e.climbCd=.35,e.mantleT=.4;else if(e.pos.y>=i.world.climbMax||e.holding)e.climbing=!1,e.climbCd=1.2,e.vel.set(h.x*2,0,h.z*2);else if(!p&&!n.jump)e.climbing=!1,e.climbCd=.2;else{e.lastN.copy(h);let g=m&&Math.abs(n.kf)<.1&&Math.abs(n.ks||0)<.1,_=e.gait||0;e.gait=_+t*(n.sprint?2.6:2)*(g?.15:1),Math.floor(e.gait*2)!==Math.floor(_*2)&&H(i,"claw",e.pos);let v=(e.isPlayer?n.sprint?jr.climbRun:jr.climb:s.climb*(n.sprint?1.2:1))*(e.infected?.9:1)*(.85+.15*Math.cos(e.gait*an*2)),y=-r*h.z+o*h.x;m&&(y=-(n.ks||0),n.kf<-.1?v=-3.6:Math.abs(n.kf)<.1&&(v=-.25)),e.climbBoostT>0&&(v=vs.mon);let S=Math.min(1,12*t);e.vel.x+=(-h.x*1.2-h.z*y*1.6-e.vel.x)*S,e.vel.z+=(-h.z*1.2+h.x*y*1.6-e.vel.z)*S,e.vel.y+=(v-e.vel.y)*S,n.jump&&!Oh(i,e,h,n)&&(e.vel.set(h.x*5.5+r*1.5,6.4,h.z*5.5+o*1.5),e.climbing=!1,e.climbCd=.5,H(i,"leap",e.pos)),e.yaw+=wt(e.yaw,Math.atan2(-h.x,-h.z))*Math.min(1,10*t),n.roar&&e.roarCd<=0&&Ah(i,e);return}if(!(e.lungeT>0))if(e.ground){let g=Math.min(1,6.5*t);if(e.vel.x+=(r*f-e.vel.x)*g,e.vel.z+=(o*f-e.vel.z)*g,l>.1){let _=e.gait||0;e.gait=_+t*(1+_e(e.vel.x,e.vel.z)*.3),Math.floor(e.gait*2)!==Math.floor(_*2)&&H(i,"step",e.pos)}}else{e.vel.x+=r*6*t,e.vel.z+=o*6*t;let g=_e(e.vel.x,e.vel.z),_=Math.max(c,e.airCap||0);g>_&&(e.vel.x*=_/g,e.vel.z*=_/g)}if(e.isPlayer&&n.face!=null?e.yaw+=wt(e.yaw,n.face)*Math.min(1,14*t):l>.1&&e.lungeT<=0&&(e.yaw+=wt(e.yaw,Math.atan2(r,o))*Math.min(1,8*t)),n.jump&&e.ground){e.vel.y=9,e.ground=!1;let g=l>.1?4.2:0;e.vel.x+=r*g,e.vel.z+=o*g,e.airCap=_e(e.vel.x,e.vel.z)+.5,H(i,"leap",e.pos)}n.lunge&&e.lungeCd<=0&&e.ground&&!e.holding&&(qt(e,V),e.lungeT=.38,e.lungeCd=5,e.vel.x=V.x*15,e.vel.z=V.z*15,e.vel.y=2.4,H(i,"lunge",e.pos)),e.holding?(n.grab&&!e.killK&&(e.hand2=!e.hand2,H(i,"grab",e.holding.pos)),n.drop&&!e.killK&&M_(i,e),n.slash&&__(i,e)):(n.drop&&e.limb&&b_(i,e),(n.grab&&e.grabCd<=0||e.lungeT>0)&&p_(i,e,!n.grab)),n.roar&&e.roarCd<=0&&Ah(i,e)}var vs={cub:8.6,mon:9.4,t:.34};function Oh(i,e,t,n){if(!e.isPlayer||n.lookYaw==null)return!1;let s=Math.sin(n.lookYaw),r=Math.cos(n.lookYaw),o=s*t.x+r*t.z,a=e.kind==="monster";if(o<-.35)return e.pos.y>=i.world.climbMax-.5?!1:(e.climbBoostT=vs.t,e.climbing=!0,e.jumpBuf=0,e.vel.y=a?vs.mon:vs.cub*[.7,.85,1][e.arms],e.gait=(e.gait||0)+.25,e.boostN=(e.boostN||0)+1,H(i,a?"claw":"climb",e.pos),e.leapT=.3,!0);o<.3&&(s+=t.x*(.3-o),r+=t.z*(.3-o));let l=Math.hypot(s,r)||1;s/=l,r/=l;let c=ln(n.lookP||0,-.6,.9),u=(a?23:21*[.7,.85,1][e.arms])*(1-Math.max(0,c)*.3),f=ln(6.2+Math.sin(c)*8,3.4,12);return e.vel.set(s*u,f,r*u),e.airCap=u+.3,e.glideT=.18,e.climbing=!1,e.autoGrip=!1,e.climbCd=.22,e.jumpBuf=0,e.wallJumpT=1.8,e.ground=!1,e.climbBoostT=0,e.yaw=Math.atan2(s,r),e.bounceDir={x:s,z:r},H(i,"leap",e.pos),e.leapT=.5,!0}function c_(i,e,t){let n=null,s=t;for(let r of i.chars){if(r===e||r.kind!=="monster"||!r.alive||r.escaped||Math.abs(r.pos.y-e.pos.y)>1.3)continue;let o=_e(r.pos.x-e.pos.x,r.pos.z-e.pos.z);o<s&&(s=o,n=r)}return n}function wh(i,e,t,n,s,r){let o=t.x,a=t.z;if(r>.1){let u=n*-t.z+s*t.x,f=n*t.x+s*t.z;o=t.x*(.75+Math.max(0,f)*.25)+-t.z*u*.95,a=t.z*(.75+Math.max(0,f)*.25)+t.x*u*.95}let l=Math.hypot(o,a)||1,c=13*[.7,.85,1][e.arms];e.vel.set(o/l*c,8.4,a/l*c),e.airCap=c+.3,e.climbing=!1,e.autoGrip=!1,e.climbCd=.28,e.jumpBuf=0,e.wallJumpT=1.4,e.ground=!1,e.yaw=Math.atan2(o,a),e.bounceDir={x:o/l,z:a/l},H(i,"leap",e.pos),e.leapT=.5}function u_(i,e){let t=e.kind==="monster";e.slashT=t?.5:.32,e.slashCd=t?1.25:.55,t&&(e.slashPend=.16);let n=t&&(e.weap==="saw"||e.weap==="cleaver");H(i,n?"slash":"swipe",e.pos),i.ev.push({t:"swing",id:e.id})}function h_(i,e){if(!e.alive||e.kind!=="monster"||e.stunT>0)return;ct(e,V),qt(e,Z);let t=null,n=1e9;for(let r of i.chars){if(!We(r)||r.grabbedBy||r.invulnT>0)continue;ct(r,Se);let o=Se.x-V.x,a=Se.z-V.z,l=Se.y-V.y,c=Math.hypot(o,a);c>e.r+r.r+1.45||l>2.2||l<-1.7||c>.8&&(o*Z.x+a*Z.z)/c<.4||Ct(i.world,Ii(e,Xt),Se)&&c<n&&(n=c,t=r)}if(!t)return;let s=t;if(e.st.catches++,s.gun&&Ss(i,s),i.mode==="nhiem"){e.holding=s,s.grabbedBy=e,fl(i,s,e);return}s.alive=!1,s.carry=0,e.ripT=.35,H(i,"hitcub",s.pos),H(i,"split",s.pos),i.ev.push({t:"shred",id:s.id,by:e.id,p:s.pos.clone(),dir:Z.clone()}),i.feed(e.name+" ch\xE9m n\xE1t "+s.name+"!","bad"),s.isPlayer&&i.ev.push({t:"banner",to:s.id,text:"B\u1EA0N \u0110\xC3 B\u1ECA CH\xC9M N\xC1T"}),i.ev.push({t:"caught",id:s.id})}function f_(i,e){qt(e,V);let t=Mt().set(e.pos.x-V.x*(e.r+.35),e.pos.y+.05,e.pos.z-V.z*(e.r+.35));Pt(i.world,ct(e,Z),Se.set(-V.x,0,-V.z),e.r+.4)<e.r+.35&&t.set(e.pos.x,e.pos.y+.05,e.pos.z),Z.set(t.x,t.y+.4,t.z);let n=Pt(i.world,Z,Se.set(0,-1,0),12);n<12&&(t.y=Z.y-n+.02),e.peels--,e.peelRe=e.peels<Wt.max?e.peelRe:0;let s={id:i.peelId++,p:t,by:e.id,life:Wt.life,arm:.12};if(i.peelsOut.push(s),i.ev.push({t:"peel",id:s.id,p:t.clone()}),H(i,"emote",e.pos),i.peelsOut.length>24){let r=i.peelsOut.shift();i.ev.push({t:"peelGone",id:r.id})}}function d_(i,e){if(i.peelsOut.length){for(let t of i.peelsOut)if(t.life-=e,t.arm>0&&(t.arm-=e),!(t.life<=0||t.used||t.arm>0))for(let n of i.chars){if(!Ni(n)||n.holding||n.stunImm>0||!n.alive)continue;let s=n.pos.x-t.p.x,r=n.pos.z-t.p.z,o=n.pos.y-t.p.y;if(s*s+r*r>Wt.r*Wt.r||o>.7||o<-.5)continue;t.used=!0,n.stunT=Math.max(n.stunT,Wt.stun),n.stunImm=Wt.imm,n.climbing=!1,n.lungeT=0;let a=_e(n.vel.x,n.vel.z)||1;n.vel.set(n.vel.x/a*4,3.2,n.vel.z/a*4),H(i,"thud",n.pos),i.ev.push({t:"slip",id:n.id,p:t.p.clone()});let l=i.chars[t.by];l&&(l.st.slips=(l.st.slips||0)+1),i.feed(n.name+" gi\u1EABm v\u1ECF chu\u1ED1i"+(l?" c\u1EE7a "+l.name:"")+", tr\u01B0\u1EE3t ng\xE3!","good");break}i.peelsOut=i.peelsOut.filter(t=>{let n=t.life>0&&!t.used;return n||i.ev.push({t:"peelGone",id:t.id}),n})}}function p_(i,e,t){ct(e,V),qt(e,Z);let n=null,s=1e9;for(let r of i.chars){if(!We(r)||r.grabbedBy||r.invulnT>0||r.flipT>0&&r.pos.y>e.pos.y+1.1)continue;ct(r,Se);let o=Se.x-V.x,a=Se.z-V.z,l=Se.y-V.y,c=Math.hypot(o,a),u=t?e.r+r.r+.45:1.55+e.r;c>u||l>2.5||l<-1.6||c>.9&&(o*Z.x+a*Z.z)/c<.35||Ct(i.world,Ii(e,Xt),Se)&&c<s&&(s=c,n=r)}if(t||(e.grabCd=n?.9:.55),!n){t||H(i,"swipe",e.pos);return}e.holding=n,n.grabbedBy=e,n.health=100,n.escapeBar=0,n.climbing=!1,n.mashAcc=0,e.lungeT=0,e.vel.x*=.2,e.vel.z*=.2,e.attackCd=e.isPlayer?.3:i.diffFor(e).atk*Ve(.9,1.2),e.climbing=!1,n.gun&&Ss(i,n),H(i,"grab",n.pos),i.feed(e.name+" t\xF3m \u0111\u01B0\u1EE3c "+n.name+"!","bad"),n.isPlayer&&i.ev.push({t:"banner",to:n.id,text:"B\u1ECA T\xD3M R\u1ED2I, KH\xD4NG THO\xC1T \u0110\u01AF\u1EE2C N\u1EEEA!"})}var Xe={crush:1,slam:2,throw:3,tear:4},m_=[0,.55,.46,.34,.3];function g_(i){if(i.hand2)return Xe.tear;if(i.bot||!i.inp||i.inp.lookP==null)return i.ai.killPick||Xe.crush;let e=i.inp.lookP;return e<-.4?Xe.slam:e>.3?Xe.crush:Xe.throw}function __(i,e){if(e.attackCd>0||e.killK||!e.holding)return;let t=e.holding;if(i.mode==="nhiem"){e.attackCd=1.2,i.ev.push({t:"hit",id:t.id}),fl(i,t,e);return}let n=g_(e);e.killK=n,e.killT=e.killD=m_[n],e.attackCd=1.2,n===Xe.crush?H(i,"grab",t.pos):n===Xe.throw?H(i,"lunge",e.pos):H(i,"swipe",e.pos)}function x_(i,e){for(let t of i.chars){if(!t.killK)continue;let n=t.holding;if(!t.alive||!n||n.grabbedBy!==t){t.killK=0,t.killT=0;continue}if(t.killT-=e,t.killT>0)continue;let s=t.killK;t.killK=0,t.killT=0,n.health=0,i.ev.push({t:"hit",id:n.id}),s===Xe.throw?y_(i,t,n):fl(i,n,t,s)}}var ul={v:24,up:2.2,max:2.2};function y_(i,e,t){e.holding=null,t.grabbedBy=null,e.hand2=!1,e.st.catches++,Bh(i,e,Z);let n=e.inp||{},s=e.isPlayer&&n.lookYaw!=null?n.lookYaw:e.yaw,r=ln(e.isPlayer&&n.lookP!=null?n.lookP:.05,-.5,.9);V.set(Math.sin(s)*Math.cos(r),Math.sin(r),Math.cos(s)*Math.cos(r)),t.thrown={by:e.id,t:0},t.pos.set(Z.x,Z.y-.45,Z.z),t.vel.copy(V).multiplyScalar(ul.v),t.vel.y+=ul.up,t.climbing=!1,t.ground=!1,e.ripT=.5,t.carry&&(t.isPlayer&&i.ev.push({t:"feed",to:t.id,text:"M\u1EA5t "+t.carry+" chu\u1ED1i \u0111ang mang v\xEC ch\u01B0a k\u1ECBp c\u1EA5t v\xE0o th\xF9ng.",cls:"bad"}),t.carry=0),t.gun&&Ss(i,t),i.ev.push({t:"throw",id:t.id,by:e.id}),H(i,"scream",t.pos),H(i,"whoosh",e.pos)}function v_(i,e){for(let t of i.chars){let n=t.thrown;if(!n||!t.alive)continue;n.t+=e,t.vel.y-=11*e,ct(t,V);let s=t.vel.length(),r=s*e;Se.copy(t.vel).divideScalar(s||1);let o=Pt(i.world,V,Se,r+t.r);if(o<r+t.r||n.t>ul.max){let a=Math.max(0,o-t.r*.6);t.pos.addScaledVector(Se,Math.min(a,r));let l=i.chars[n.by]||t;t.thrown=null,S_(i,t,l,V.copy(t.pos).addScaledVector(Se,t.r).setY(t.pos.y+t.r+t.h*.5),Se);continue}t.pos.addScaledVector(t.vel,e),t.yaw+=e*9}}function S_(i,e,t,n,s){e.alive=!1,e.vel.set(0,0,0),H(i,"wallsplat",n),i.ev.push({t:"splat",id:e.id,by:t.id,p:n.clone(),dir:s.clone()}),i.feed(t.name+" n\xE9m "+e.name+" n\xE1t b\xE9t v\xE0o t\u01B0\u1EDDng!","bad"),e.isPlayer&&i.ev.push({t:"banner",to:e.id,text:"B\u1EA0N B\u1ECA N\xC9M N\xC1T V\xC0O T\u01AF\u1EDCNG"}),i.ev.push({t:"caught",id:e.id})}function M_(i,e){let t=e.holding;if(!t||e.ripCd>0)return;if(e.ripCd=.7,t.arms<=0){e.isPlayer&&i.ev.push({t:"banner",to:e.id,text:"KH\u1EC8 N\xC0Y H\u1EBET TAY \u0110\u1EC2 NH\u1ED4 R\u1ED2I"});return}t.arms--,e.limb=t.id+1;let n=t.arms===1?"L":"R";H(i,"armrip",t.pos),i.ev.push({t:"limb",id:t.id,by:e.id,side:n}),i.feed(e.name+" nh\u1ED5 ph\u0103ng "+(n==="L"?"tay tr\xE1i":"tay ph\u1EA3i")+" c\u1EE7a "+t.name+"!","bad"),t.isPlayer&&i.ev.push({t:"banner",to:t.id,text:n==="L"?"B\u1ECA NH\u1ED4 M\u1EA4T TAY TR\xC1I":"B\u1ECA NH\u1ED4 M\u1EA4T C\u1EA2 HAI TAY"})}function b_(i,e){e.limb=0,i.ev.push({t:"limbDrop",by:e.id}),H(i,"thump",e.pos)}function T_(i,e,t){let n=e.grabbedBy;if(!n)return;n.holding=null,e.grabbedBy=null,n.hand2=!1,n.killK=0,n.killT=0,qt(n,V);let s=n.r+e.r+.2,r=Pt(i.world,ct(n,Z),V,s+e.r),o=Math.max(0,Math.min(s,r-e.r-.05));e.pos.set(n.pos.x+V.x*o,n.pos.y+.3,n.pos.z+V.z*o),e.vel.set(V.x*5,4.5,V.z*5),e.invulnT=t?2.4:1.6,t&&(e.arms=Math.max(0,e.arms-1),e.st.freed++,n.stunT=Math.max(n.stunT,1.1),H(i,"free",e.pos),i.feed(e.name+" tho\xE1t \u0111\u01B0\u1EE3c! "+(e.arms===1?"M\u1EA5t tay tr\xE1i!":"M\u1EA5t c\u1EA3 hai tay!"),"good"),i.ev.push({t:"armlost",id:e.id}),e.isPlayer&&i.ev.push({t:"banner",to:e.id,text:e.arms===1?"THO\xC1T! M\u1EA4T TAY TR\xC1I":"THO\xC1T! H\u1EBET TAY R\u1ED2I"}))}function E_(i,e,t){ct(e,Z);let n=-1,s=0,r=0;for(let l=0;l<8;l++){let c=l*Math.PI/4+e.yaw;V.set(Math.sin(c),0,Math.cos(c));let u=Math.min(Pt(i.world,Z,V,3),Pt(i.world,Xt.set(e.pos.x,e.pos.y+.25,e.pos.z),V,3));if(u>n&&(n=u,s=V.x,r=V.z),u>=2.5)break}let o=e.r+t.r+.25,a=Math.max(0,Math.min(o,n-t.r-.1));t.pos.set(e.pos.x+s*a,e.pos.y+.2,e.pos.z+r*a)}function fl(i,e,t,n=Xe.tear){t.holding=null,e.grabbedBy=null,t.st.catches++,t.hand2=!1,e.carry&&(e.isPlayer&&i.ev.push({t:"feed",to:e.id,text:"M\u1EA5t "+e.carry+" chu\u1ED1i \u0111ang mang v\xEC ch\u01B0a k\u1ECBp c\u1EA5t v\xE0o th\xF9ng.",cls:"bad"}),e.carry=0),e.gun&&Ss(i,e),i.mode==="nhiem"?(e.kind="monster",e.infected=!0,e.r=.42,e.h=.75,e.health=100,e.climbing=!1,e.stamina=100,e.arms=2,E_(i,t,e),e.vel.set(0,3,0),e.invulnT=0,e.stunT=1.5,e.lungeCd=3,e.roarCd=10,e.ai.path=null,e.ai.mode="patrol",e.ai.t=0,i.feed(t.name+" c\u1EAFn "+e.name+", "+e.name+" b\u1ECB nhi\u1EC5m v\xE0 th\xE0nh qu\xE1i!","bad"),H(i,"infect",e.pos),H(i,"bite",e.pos),e.isPlayer&&i.ev.push({t:"banner",to:e.id,text:"B\u1EA0N B\u1ECA NHI\u1EC4M! GI\u1EDC \u0110I B\u1EAET KH\u1EC8"}),i.ev.push({t:"gore",id:e.id,by:t.id})):(e.alive=!1,qt(t,V),n===Xe.crush?(t.ripT=.6,H(i,"crush",e.pos),i.ev.push({t:"crush",id:e.id,by:t.id,p:e.pos.clone()}),i.feed(t.name+" b\xF3p n\xE1t "+e.name+" trong tay!","bad"),e.isPlayer&&i.ev.push({t:"banner",to:e.id,text:"B\u1EA0N B\u1ECA B\xD3P N\xC1T"})):n===Xe.slam?(t.ripT=.6,H(i,"thump",e.pos),H(i,"crack",e.pos),i.ev.push({t:"slam",id:e.id,by:t.id,p:e.pos.clone(),dir:V.clone()}),i.feed(t.name+" \u0111\u1EADp "+e.name+" xu\u1ED1ng s\xE0n n\xE1t b\u1EA5y!","bad"),e.isPlayer&&i.ev.push({t:"banner",to:e.id,text:"B\u1EA0N B\u1ECA \u0110\u1EACP N\xC1T XU\u1ED0NG S\xC0N"})):(t.ripT=1.1,H(i,"rip",e.pos),i.ev.push({t:"kill",id:e.id,by:t.id,p:e.pos.clone(),right:new b(V.z,0,-V.x)}),i.feed(t.name+" \u0111\xE3 x\xE9 x\xE1c "+e.name+"!","bad"),e.isPlayer&&i.ev.push({t:"banner",to:e.id,text:"B\u1EA0N \u0110\xC3 B\u1ECA X\xC9 X\xC1C"}))),i.ev.push({t:"caught",id:e.id})}function Ah(i,e){e.roarCd=e.isPlayer?12:14,H(i,"roar",e.pos),i.ev.push({t:"roar",id:e.id}),Ii(e,V);let t=0;for(let n of i.chars){if(!We(n)||n.grabbedBy)continue;ct(n,Z);let s=V.distanceTo(Z);if(s>8||!Ct(i.world,V,Z))continue;let r=n.climbing||n.pos.y-e.pos.y>1.1,o=n.pos.x-e.pos.x,a=n.pos.z-e.pos.z,l=Math.hypot(o,a)||1;r?(n.climbing=!1,n.climbCd=1.5,n.stunT=.9,n.vel.set(-o/l*3.5,2.5,-a/l*3.5),t++):s<5&&(n.stunT=.5,n.vel.x+=o/l*3,n.vel.z+=a/l*3,t++)}t&&i.feed(e.name+" g\u1EA7m l\xEAn, kh\u1EC9 tr\xEAn cao r\u01A1i xu\u1ED1ng!","bad")}function Fh(i,e,t){if(!e.gun||e.fireCd>0||e.grabbedBy||e.kind!=="monkey")return;e.fireCd=pn.cd;let n=V.set(e.pos.x,e.pos.y+e.r+e.h+.15,e.pos.z);qt(e,Z),n.addScaledVector(Z,.35);let s=(t?Se.copy(t):Se.copy(Z)).normalize(),r=Pt(i.world,n,s,45);Ge.origin.copy(n),Ge.direction.copy(s);let o=null,a=r;for(let c of i.chars){if(!Ni(c))continue;Xt.set(c.pos.x,c.pos.y+c.r,c.pos.z);let u=new b(c.pos.x,c.pos.y+c.r+c.h,c.pos.z),f=new b;if(Ge.distanceSqToSegment(Xt,u,f)<(c.r+.18)**2){let d=f.distanceTo(n);d<a&&(a=d,o=c)}}let l=n.clone().addScaledVector(s,a);i.ev.push({t:"shot",a:n.clone(),b:l,hit:!!o}),H(i,"shoot",e.pos),i.noise.push({p:e.pos.clone(),t:i.t}),e.gun.ammo--,o&&(e.st.hits++,o.stunImm>0||o.holding?(H(i,"hit",o.pos),e.isPlayer&&i.ev.push({t:"banner",to:e.id,text:o.holding?"QU\xC1I \u0110ANG C\u1EA6M KH\u1EC8, B\u1EAEN KH\xD4NG \u0102N THUA":"QU\xC1I C\xD2N \u0110ANG L\u1EF2 \u0110\xD2N"})):(o.stunT=pn.stun,o.stunImm=pn.imm,i.feed(e.name+" b\u1EAFn tr\xFAng "+o.name+", qu\xE1i kh\u1EF1ng l\u1EA1i!","good"),H(i,"stun",o.pos),i.ev.push({t:"stun",id:o.id}),o.lungeT=0,o.climbing=!1)),e.gun.ammo<=0&&(e.gun=null,H(i,"break",e.pos),e.isPlayer&&i.ev.push({t:"banner",to:e.id,text:"S\xDANG H\u1EBET \u0110\u1EA0N, G\xC3Y R\u1ED2I"}))}function Ss(i,e){e.gun&&(i.pickups.push({p:e.pos.clone(),on:!0,ammo:e.gun.ammo,t:0,temp:!0}),e.gun=null)}function w_(i,e){for(let t of i.chars){let n=t.grabbedBy;if(n){if(!n.alive||n.kind!=="monster"){T_(i,t,!1);continue}Bh(i,n,Z),t.pos.set(Z.x,Z.y-(n.infected?.75:.6),Z.z),t.vel.set(0,0,0),t.yaw=n.yaw+Math.PI,t.escapeBar=0}}}var ys={sh:1.63,side:.31,reach:1.08,lift:.35,out:.5},al=new b,ll=new b,Ci=i=>i*i*(3-2*i);function Bh(i,e,t){let n=e.infected?.62:1,s=Math.cos(e.yaw),r=Math.sin(e.yaw),o=e.hand2||e.killK===Xe.tear,a=o?0:ys.side;ll.set(e.pos.x+s*a*n,e.pos.y+(o?1.42:ys.sh)*n,e.pos.z-r*a*n);let l=e.inp||{},c=e.isPlayer&&l.lookYaw!=null?l.lookYaw:e.yaw;c=e.yaw+ln(wt(e.yaw,c),-.9,.9)+(o?0:ys.out);let u=ln((e.isPlayer&&l.lookP!=null?l.lookP:0)+(o?.05:ys.lift),-.35,o?.5:1.15),f=(o?.78:ys.reach)*n,h=0;if(e.killK&&e.killD>0){let p=1-e.killT/e.killD;if(e.killK===Xe.crush)f*=1-.3*Ci(Math.min(1,p*2)),u=xt(u,.55,Ci(Math.min(1,p*2))),c+=Math.sin(p*60)*.03;else if(e.killK===Xe.slam){if(p<.4){let m=Ci(p/.4);u=xt(u,1.15,m),f*=xt(1,.75,m)}else{let m=Ci((p-.4)/.6);u=xt(1.15,-1.25,m),f=xt(f*.75,1.35*n,m),h=m}c=xt(c,e.yaw,.6)}else if(e.killK===Xe.throw)if(p<.6){let m=Ci(p/.6);c+=m*1.6,u=xt(u,.6,m),f*=xt(1,.7,m)}else{let m=Ci((p-.6)/.4);c+=(1-m)*1.6,u=xt(.6,.15,m),f*=xt(.7,1.15,m)}}al.set(Math.sin(c)*Math.cos(u),Math.sin(u),Math.cos(c)*Math.cos(u));let d=Pt(i.world,ll,al,f+.4);if(d<f+.4&&(f=Math.max(.35*n,d-.4)),t.copy(ll).addScaledVector(al,f),h>0){let p=Pt(i.world,Xt.set(t.x,t.y+.6,t.z),Lh,3),m=t.y+.6-p+.62*n;t.y<m&&(t.y=m)}return t}function A_(i,e){let t=i.chars;for(let n of i.pickups){if(!n.on){n.temp||(n.t-=e,n.t<=0&&(n.on=!0,n.ammo=pn.ammo));continue}for(let s of t)if(!(!We(s)||s.grabbedBy||s.gun)&&(s.inp.use||s.bot)&&Math.hypot(s.pos.x-n.p.x,s.pos.z-n.p.z)<1.5&&Math.abs(s.pos.y-n.p.y)<1.3){s.gun={ammo:n.ammo},n.on=!1,n.t=pn.respawn,H(i,"pick",s.pos),s.isPlayer&&i.ev.push({t:"banner",to:s.id,text:"NH\u1EB6T S\xDANG CAO SU ("+n.ammo+" VI\xCAN)"});break}}i.pickups=i.pickups.filter(n=>n.on||!n.temp);for(let n of i.coins){if(!n.on){n.t-=e,n.t<=0&&(n.on=!0);continue}for(let s of t){if(!We(s)||s.grabbedBy)continue;let r=s.pos.x-n.p.x,o=s.pos.z-n.p.z,a=s.pos.y+.5-n.p.y;if(r*r+o*o<1.1&&Math.abs(a)<1.2){n.on=!1,n.t=30,s.carry++,s.isPlayer&&i.ev.push({t:"sfx",n:"coin",to:s.id,x:null,y:null,z:null});break}}}for(let n of i.bins){n.pulse>0&&(n.pulse-=e);for(let s of t)!We(s)||s.grabbedBy||!s.carry||Math.hypot(s.pos.x-n.p.x,s.pos.z-n.p.z)<Rh.r&&Math.abs(s.pos.y-n.p.y)<1.4&&(s.st.coins+=s.carry,s.isPlayer&&(H(i,"bank",n.p),i.ev.push({t:"banner",to:s.id,text:"\u0110\xC3 C\u1EA4T "+s.carry+" CHU\u1ED0I V\xC0O TH\xD9NG"})),s.carry=0,n.pulse=.6)}if(i.mode==="thoat"){for(let n of i.tasks)if(!n.done){n.who=0;for(let s of t)!We(s)||s.grabbedBy||!s.inp.use||Math.hypot(s.pos.x-n.p.x,s.pos.z-n.p.z)<1.9&&Math.abs(s.pos.y-n.p.y)<1.5&&(n.prog+=e/9,n.who++,s.st.tasks+=e);if(n.who&&Math.random()<e*3&&H(i,"work",n.p),n.prog>=1){n.done=!0,n.prog=1,H(i,"task",n.p);let s=i.tasks.filter(r=>!r.done).length;i.feed("S\u1EEDa xong m\u1ED9t tr\u1EA1m \u0111i\u1EC7n. C\xF2n "+s+" tr\u1EA1m.","good"),s||pl(i)}}}if(i.exitsOpen){for(let n of t)if(!(!We(n)||n.grabbedBy))for(let s of dl(i)){let r=s.p.x+s.out.x*2.4,o=s.p.z+s.out.z*2.4;if(Math.hypot(n.pos.x-r,n.pos.z-o)<2.1&&Math.abs(n.pos.y-s.p.y)<2){n.escaped=!0,i.escaped++,n.st.coins+=n.carry,n.carry=0,H(i,"escape",n.pos),i.feed(n.name+" \u0111\xE3 ch\u1EA1y tho\xE1t ra ngo\xE0i!","good"),n.isPlayer&&i.ev.push({t:"banner",to:n.id,text:"B\u1EA0N \u0110\xC3 THO\xC1T!"});break}}}i.noise=i.noise.filter(n=>i.t-n.t<6)}function dl(i){let e=i.world.markers.exit;return i.openIdx.length?i.openIdx.map(t=>e[t]):e}function pl(i,e){i.exitsOpen=!0;let t=i.world.markers.exit;i.openIdx=e||t.map((n,s)=>s),i.world.blockers.forEach((n,s)=>{i.openIdx.includes(t.indexOf(n.exit))&&(n.on=!1)}),hl(i.world),i.ev.push({t:"banner",text:i.openIdx.length>1?"C\u1ED4NG \u0110\xC3 M\u1EDE! CH\u1EA0Y RA NGO\xC0I!":"C\u1EECA THO\xC1T \u0110\xC3 M\u1EDE! CH\u1EA0Y RA C\u1EECA!"}),i.ev.push({t:"gates",idx:i.openIdx.slice()}),H(i,"gate"),i.feed(i.openIdx.length>1?"Hai c\u1ED5ng \u0111\xE3 m\u1EDF.":"C\u1EEDa tho\xE1t \u0111\xE3 m\u1EDF. Theo m\u0169i t\xEAn xanh \u0111\u1EC3 ch\u1EA1y ra.","good")}var Pi={warn:15,end:25};function R_(i,e){if(i.mode!=="song"||i.releaseT>0)return;let t=i.chars.find(s=>s.kind==="monster"&&!s.infected&&s.alive);if(!t||!t.isPlayer)return;if(i.idleP||(i.idleP=t.pos.clone()),t.pos.distanceTo(i.idleP)>2.5||t.holding||t.lungeT>0){i.idleP.copy(t.pos),i.idleT>Pi.warn&&i.ev.push({t:"idle",s:-1}),i.idleT=0;return}let n=i.idleT||0;i.idleT=n+e,i.idleT>Pi.warn&&Math.ceil(Pi.end-i.idleT)!==Math.ceil(Pi.end-n)&&i.ev.push({t:"idle",s:Math.ceil(Pi.end-i.idleT)})}function C_(i){if(i.chars.some(s=>s.thrown&&s.alive))return;let e=i.chars.filter(We),t=null,n="";i.idleT>Pi.end&&e.length&&(t="monkey",n="Qu\xE1i \u0111\u1EE9ng y\xEAn qu\xE1 l\xE2u n\xEAn ng\u1EE7 g\u1EADt"),e.length?!t&&i.left<=0&&(i.mode==="thoat"?(t=i.escaped>0?"monkey":"monster",n=i.escaped>0?"H\u1EBFt gi\u1EDD, "+i.escaped+" kh\u1EC9 \u0111\xE3 tho\xE1t":"H\u1EBFt gi\u1EDD m\xE0 ch\u01B0a con kh\u1EC9 n\xE0o tho\xE1t \u0111\u01B0\u1EE3c"):(t="monkey",n="H\u1EBFt gi\u1EDD, c\xF2n "+e.length+" kh\u1EC9 s\u1ED1ng s\xF3t"+(i.escaped?", "+i.escaped+" kh\u1EC9 \u0111\xE3 tho\xE1t":""))):i.escaped>0?(t="monkey",n=i.escaped+" kh\u1EC9 \u0111\xE3 tho\xE1t ra ngo\xE0i"):(t="monster",n="T\u1EA5t c\u1EA3 kh\u1EC9 \u0111\xE3 b\u1ECB b\u1EAFt"),t&&(i.over={win:t,why:n,at:i.t},i.ev.push({t:"over",win:t,why:n}))}function Un(i,e,t,n){let s=i.world.nav,r=Le(s,V.copy(e.pos).setY(e.pos.y+.4),4),o=n==="exit";if(r<0||t<0||!o&&(e.ai.bad.get(t)||0)>i.t)return e.ai.path=null,!1;if(i.pathIt>7e3)return!0;if(o){if(i.farStep===i.t)return e.ai.path=null,!1;i.farStep=i.t}let a=e.kind==="monster"?St.monster:e.arms>0?St.monkey:St.monkeyNoArm,l=xh(s,r,t,a,o?6e4:14e3,o?1.9:1);return i.pathIt+=s.lastIters,!l&&!o&&e.ai.bad.set(t,i.t+4),e.ai.path=l,e.ai.pi=0,e.ai.mode=n,e.ai.goal=t,e.ai.stuckT=0,e.ai.lastP.copy(e.pos),e.ai.chkT=0,e.ai.pk=-1,!!l}function kh(i,e,t,n){let s=e.inp,r=e.ai,o=i.world.nav,a=o.nodes;if(!r.path)return!1;let l=r.path[r.pi];for(;;){let _=a.x[l]-e.pos.x,x=a.z[l]-e.pos.z,v=a.y[l]-e.pos.y,y=Math.hypot(_,x);if(y<.55&&v<.7&&v>-1.5||y<1&&r.pi<r.path.length-1&&Math.abs(v)<.5&&e.ground){if(r.pi++,r.pi>=r.path.length)return r.path=null,!1;l=r.path[r.pi];continue}break}let c=l;for(let _=r.pi+1;_<Math.min(r.path.length,r.pi+4);_++){let x=r.path[_];if(Math.abs(a.y[x]-a.y[l])>.4)break;c=x}let u=a.x[c]-e.pos.x,f=a.z[c]-e.pos.z,h=Math.hypot(u,f)||1;u/=h,f/=h;let d=0,p=0;for(let _ of i.chars){if(_===e||!_.alive||_.escaped||_.grabbedBy||e.kind==="monster"&&_.kind==="monkey"||e.kind==="monkey"&&_.kind==="monster")continue;let x=e.pos.x-_.pos.x,v=e.pos.z-_.pos.z,y=Math.hypot(x,v),S=e.r+_.r+.6;if(y<S&&y>.001&&Math.abs(e.pos.y-_.pos.y)<1.5){let A=(S-y)/S;d+=x/y*A,p+=v/y*A}}s.x=u+d*1.4,s.z=f+p*1.4;let m=Math.hypot(s.x,s.z)||1;s.x/=m,s.z/=m,s.sprint=n,s.climb=a.y[l]-e.pos.y>.45,s.climb&&e.wallN&&Math.hypot(a.x[l]-e.pos.x,a.z[l]-e.pos.z)<1.2&&(s.x=-e.wallN.x,s.z=-e.wallN.z);let g=Math.hypot(a.x[l]-e.pos.x,a.z[l]-e.pos.z)+Math.abs(a.y[l]-e.pos.y)*.7;if(r.pk!==l||g<r.pBest-.3?(r.pk!==l&&(r.pk=l),r.pBest=g,r.pT=0):r.pT+=t,r.pT>1.1&&e.ground&&!e.climbing&&r.pT%1<t*1.5&&(s.jump=!0),r.pT>3.2&&(r.bad.set(r.goal,i.t+25),r.path=null,r.t=0,r.pT=0,r.pk=-1,e.climbing=!1,e.climbCd=.6,r.fails=(r.fails||0)+1,r.fails>=3)){r.fails=0;let _=Le(o,V.copy(e.pos).setY(e.pos.y+.4),3);_>=0&&(e.pos.set(a.x[_],a.y[_]+.05,a.z[_]),e.vel.set(0,0,0))}return r.pT===0&&g<.6&&(r.fails=0),!0}function P_(i,e,t){let n=e.inp,s=e.ai,r=i.diffFor(e);if(n.use=!1,n.x=n.z=0,n.sprint=!1,e.grabbedBy)return;if(s.t-=t,s.t<=0&&i.thinks<2&&(i.thinks++,s.t=r.think*Ve(.8,1.2),N_(i,e,r)),s.mode==="shoot"&&s.target){let l=s.target;ct(l,V);let c=V.x-e.pos.x,u=V.z-e.pos.z;e.yaw+=wt(e.yaw,Math.atan2(c,u))*Math.min(1,10*t);let f=Math.hypot(c,u);if(f<6&&(n.x=-c/f+-u/f*.4*s.strafe,n.z=-u/f+c/f*.4*s.strafe),s.fireT-=t,s.fireT<=0&&Math.abs(wt(e.yaw,Math.atan2(c,u)))<.3&&e.gun){s.fireT=Ve(1.2,1.8);let h=Z.set(e.pos.x,e.pos.y+e.r+e.h+.15,e.pos.z),d=Se.subVectors(V,h).normalize(),p=r.aim;d.x+=Ve(-p,p),d.y+=Ve(-p,p)*.6,d.z+=Ve(-p,p),n.fire=!0,n.aim=d.normalize().clone()}return}let o=s.mode==="flee"||s.mode==="exit"||s.mode==="gun"&&e.stamina>60,a=kh(i,e,t,o&&e.stamina>8);if(e.ground&&!e.climbing&&(e.dashCd<=0||e.peels>0)){let l=null,c=1e9;for(let u of i.chars){if(!Ni(u)||u.stunT>0)continue;let f=_e(u.pos.x-e.pos.x,u.pos.z-e.pos.z);f<c&&Math.abs(u.pos.y-e.pos.y)<1.5&&(c=f,l=u)}if(l){let u=l.pos.x-e.pos.x,f=l.pos.z-e.pos.z,h=_e(n.x,n.z)||1,d=(u*n.x+f*n.z)/(h*(c||1))<-.3;c<3.2&&e.dashCd<=0&&Math.random()<t*(3-r.react*4)?((h<.1||!d)&&(n.x=-f,n.z=u,Math.random()<.5&&(n.x=-n.x,n.z=-n.z)),n.lunge=!0):c>2.2&&c<6&&d&&e.peels>0&&l.stunImm<=0&&Math.random()<t*2.5&&(n.peel=!0)}}if(!a)if(s.mode==="task"&&s.task&&!s.task.done){let l=s.task,c=Math.hypot(e.pos.x-l.p.x,e.pos.z-l.p.z);c<1.7?(n.use=!0,e.yaw+=wt(e.yaw,Math.atan2(l.p.x-e.pos.x,l.p.z-e.pos.z))*.2):(n.x=(l.p.x-e.pos.x)/c,n.z=(l.p.z-e.pos.z)/c)}else s.mode!=="idle"?(s.mode="idle",s.idleT=Ve(1,4)):e.ground&&e.emoteT<=0&&Math.random()<t*.06&&(n.emote=!0);s.mode==="gun"&&(n.use=!0)}function I_(i,e,t){let n=null,s=1e9,r=!1;Ii(e,V);for(let o of i.chars){if(!Ni(o)||!o.infected&&i.releaseT>1.5)continue;let a=o.pos.distanceTo(e.pos);if(a<s){let l=a<t.flee+6&&Ct(i.world,V,Ii(o,Z));(a<6||l)&&(s=a,n=o,r=l)}}return{th:n,td:s,vis:r}}function N_(i,e,t){let n=e.ai,s=i.world.nav,r=s.nodes,{th:o,td:a,vis:l}=I_(i,e,t),c=Le(s,V.copy(e.pos).setY(e.pos.y+.4),4);if(e.gun&&o&&l&&a<9&&o.stunT<=0&&o.stunImm<=0&&!o.holding&&a<7.5&&o.lungeT<=0){n.mode="shoot",n.target=o,n.path=null;return}n.mode==="shoot"&&(n.mode="idle");let u=c>=0&&!i.reachUnion[c]&&r.y[c]>1;if(o&&o.stunT<=0&&(a<5.5||l&&a<t.flee)&&!(u&&a>4&&o.roarCd>2)){(n.mode!=="flee"||!n.path||(n.fleeT=(n.fleeT||0)+1)>3)&&(n.fleeT=0,L_(i,e,o,c));return}if(i.exitsOpen){if(n.mode!=="exit"||!n.path){let m=-1,g=1e9;for(let _ of dl(i)){let x=Le(s,Z.set(_.p.x+_.out.x*2.4,_.p.y+.4,_.p.z+_.out.z*2.4),3);if(x<0)continue;let v=Math.hypot(r.x[x]-e.pos.x,r.z[x]-e.pos.z);v<g&&(g=v,m=x)}m>=0&&Un(i,e,m,"exit")}return}if(n.mode==="flee"&&n.path||n.mode==="idle"&&n.idleT>0&&(n.idleT-=t.think,u&&Math.random()<.9||n.idleT>0))return;if(i.mode==="thoat"){let m=i.tasks.filter(g=>!g.done);if(m.length){if(n.mode==="task"&&n.task&&!n.task.done&&(n.path||Math.hypot(e.pos.x-n.task.p.x,e.pos.z-n.task.p.z)<2))return;let g=null,_=1e9;for(let x of m){let v=i.chars.filter(S=>S!==e&&We(S)&&S.ai.task===x&&S.ai.mode==="task").length,y=Math.hypot(x.p.x-e.pos.x,x.p.z-e.pos.z)+v*12+(x.p.distanceTo(i.chars[0].pos)<10?25:0);y<_&&(_=y,g=x)}if(g&&(Math.random()<.8||!e.gun)){n.task=g;let x=Le(s,Z.copy(g.p).setY(g.p.y+.4),3);if(Un(i,e,x,"task"))return}}}if(!e.gun){let m=null,g=22;for(let _ of i.pickups)if(_.on){let x=_.p.distanceTo(e.pos);x<g&&!i.chars.some(v=>v!==e&&v.ai.gunP===_&&We(v))&&(g=x,m=_)}if(m&&(n.gunP=m,n.mode==="gun"&&n.path||Un(i,e,Le(s,Z.copy(m.p).setY(m.p.y+.4),3),"gun")))return}if(n.mode==="gun"&&n.path)return;if(n.mode!=="coin"||!n.path){let m=null,g=13;for(let _ of i.coins)if(_.on){let x=_.p.distanceTo(e.pos);x<g&&(g=x,m=_)}if(m&&Math.random()<.6&&Un(i,e,Le(s,Z.copy(m.p).setY(m.p.y),3),"coin"))return}else return;if(n.path)return;let h=il(s,c,e.arms?St.monkey:St.monkeyNoArm,28,2200),d=h.list.slice();if(!d.length)return;let p=Ht(d);if(Math.random()<.45){let m=d.filter(g=>r.y[g]>1.5&&!i.reachUnion[g]);if(m.length)p=Ht(m);else{let g=d.filter(_=>r.y[_]>1.5);g.length&&Math.random()<.5&&(p=Ht(g))}}n.path=sl(h,p),n.goal=p,n.pi=0,n.mode="wander",n.stuckT=0,n.lastP.copy(e.pos),n.chkT=0,n.pk=-1}function L_(i,e,t,n){let s=e.ai,r=i.world.nav,o=r.nodes,a=e.arms?St.monkey:St.monkeyNoArm,l=il(r,n,a,24,2600),c=Math.hypot(t.pos.x-e.pos.x,t.pos.z-e.pos.z),u=i.chars.filter(d=>d!==e&&We(d)&&d.ai.goalP),f=-1,h=-1e9;for(let d of l.list){let p=l.d[d];if(p<3)continue;let m=o.x[d]-t.pos.x,g=o.z[d]-t.pos.z,_=Math.hypot(m,g),x=_*1.2-p*.28+Math.min(o.y[d],5)*.4;i.reachUnion[d]||(x+=9+o.y[d]),_<c+1.5&&(x-=12),Math.abs(o.y[d]-t.pos.y)>2&&(x+=3);let v=o.x[d]-e.pos.x,y=o.z[d]-e.pos.z,S=Math.hypot(v,y)||1,A=(v*(t.pos.x-e.pos.x)+y*(t.pos.z-e.pos.z))/(S*(c||1));A>.4&&(x-=15*A);for(let T of u)Math.hypot(T.ai.goalP.x-o.x[d],T.ai.goalP.z-o.z[d])<3&&(x-=5);x+=Ve(2),x>h&&(h=x,f=d)}if(f<0){s.path=null,s.mode="flee",e.inp.x=e.pos.x-t.pos.x,e.inp.z=e.pos.z-t.pos.z;return}s.path=sl(l,f),s.goal=f,s.pi=0,s.mode="flee",s.stuckT=0,s.lastP.copy(e.pos),s.chkT=0,s.pk=-1,s.goalP=(s.goalP||Mt()).set(o.x[f],o.y[f],o.z[f])}function D_(i,e,t){let n=e.inp,s=e.ai,r=i.diffFor(e),o=i.world.nav,a=o.nodes;if(n.x=n.z=0,n.sprint=!1,!e.infected&&i.releaseT>0)return;if(e.stunT>0){s.path=null;return}if(e.holding){s.holdPlan==null&&(s.holdPlan={rip:Math.random()<.3,two:Math.random()<.3},s.killPick=1+(Math.random()*3|0)),s.atkT-=t,s.atkT<=0&&(s.atkT=.35,s.holdPlan.rip&&e.holding.arms>0?(n.drop=!0,s.holdPlan.rip=!1):s.holdPlan.two&&!e.hand2?(n.grab=!0,s.holdPlan.two=!1):n.slash=!0);return}if(s.holdPlan=null,s.t-=t,s.t<=0&&i.thinks<3){i.thinks++,s.t=r.think*Ve(.8,1.2),Ii(e,V),qt(e,Xt);for(let h of i.chars){if(!We(h)||h.grabbedBy)continue;if(i.revealT>0){s.mem.set(h.id,{p:h.pos.clone(),t:i.t,m:h});continue}let d=h.pos.distanceTo(e.pos);if(d>r.vision)continue;let p=h.pos.x-e.pos.x,m=h.pos.z-e.pos.z,g=Math.hypot(p,m)||1,_=(p*Xt.x+m*Xt.z)/g>-.2;(d<r.hear*(h.inp.sprint?1.6:1)||_&&Ct(i.world,V,ct(h,Z)))&&s.mem.set(h.id,{p:h.pos.clone(),t:i.t,m:h})}for(let h of i.noise)h.p.distanceTo(e.pos)<30&&i.t-h.t<1&&(s.noiseP=h.p.clone());let u=null,f=1e9;for(let[h,d]of s.mem){let p=d.m;if(!We(p)||p.grabbedBy||i.t-d.t>5){s.mem.delete(h);continue}let m=Le(o,Z.copy(d.p).setY(d.p.y+.4),3),g=m>=0&&s.reach&&s.reach[m],_=Math.hypot(d.p.x-e.pos.x,d.p.z-e.pos.z)+Math.abs(d.p.y-e.pos.y)*2+(g?0:14)+(p.invulnT>0?6:0)+((s.unreach.get(h)||0)>i.t?25:0);s.target===p&&(_-=4),_+=i.chars.filter(x=>x!==e&&Ni(x)&&x.ai.target===p).length*5,_<f&&(f=_,u=p)}if(s.target=u,u){let h=s.mem.get(u.id),d=Le(o,Z.copy(h.p).setY(h.p.y+.4),3);d>=0&&s.reach&&!s.reach[d]&&(d=cl(o,s.reach,h.p)),d>=0&&(s.goal!==d||!s.path||s.mode!=="chase")&&(Un(i,e,d,"chase")||(s.mode="chase",s.unreach.set(u.id,i.t+3)));let p=Math.hypot(u.pos.x-e.pos.x,u.pos.z-e.pos.z),m=u.pos.y-e.pos.y,g=i.t-h.t<.4;g&&p<5.8&&p>2.2&&Math.abs(m)<.8&&e.lungeCd<=0&&e.ground&&Math.random()<r.lungeP&&(e.yaw=Math.atan2(u.pos.x-e.pos.x,u.pos.z-e.pos.z),n.lunge=!0),g&&p<7&&(m>1.1||u.climbing)&&e.roarCd<=0&&Math.random()<.35&&(n.roar=!0)}else if(s.noiseP){let h=cl(o,s.reach,s.noiseP);s.noiseP=null,h>=0&&Un(i,e,h,"patrol")}else if(!s.path||s.mode==="chase"){let h=-1;if(i.mode==="thoat"){let d=i.exitsOpen?dl(i).map(p=>p.p):i.tasks.filter(p=>!p.done&&p.prog>.05).map(p=>p.p);d.length&&Math.random()<.6&&(h=cl(o,s.reach,Ht(d)))}if(h<0&&s.reach){let d=i.chars.filter(We),p=d.length&&Math.random()<.55?Ht(d).pos:null;for(let m=0;m<60;m++){let g=Math.random()*o.N|0;if(!(!s.reach[g]||!o.ok[g]||a.head[g]<2.4)&&!(p&&Math.hypot(a.x[g]-p.x,a.z[g]-p.z)>18)&&!(!p&&Math.hypot(a.x[g]-e.pos.x,a.z[g]-e.pos.z)>40)){h=g;break}}}h>=0&&Un(i,e,h,"patrol")}}s.campP||(s.campP=e.pos.clone()),e.pos.distanceTo(s.campP)>2.5?(s.campP.copy(e.pos),s.campT=0):(s.campT=(s.campT||0)+t)>8&&(s.campT=0,s.campP.copy(e.pos),s.target&&(s.unreach.set(s.target.id,i.t+10),s.mem.delete(s.target.id),s.target=null),s.path=null,s.mode="patrol",s.t=0);let l=s.mode==="chase"&&s.target,c=kh(i,e,t,l);if(l){let u=s.target,f=Math.hypot(u.pos.x-e.pos.x,u.pos.z-e.pos.z),h=u.pos.y-e.pos.y;(!c||f<2.5)&&f>.6&&h<2&&(n.x=(u.pos.x-e.pos.x)/f,n.z=(u.pos.z-e.pos.z)/f,n.sprint=!0),f<2.1&&h<2&&h>-1.4&&e.slashCd<=0&&e.grabCd>0&&Math.random()<t*2.5&&(e.yaw=Math.atan2(u.pos.x-e.pos.x,u.pos.z-e.pos.z),n.slash=!0),f<2.1&&h<2.5&&h>-1.5?(s.grabT===0&&(s.slashPick=i.mode!=="nhiem"&&Math.random()<.33),s.grabT+=t,s.grabT>r.react&&s.slashPick&&e.slashCd<=0&&h<2&&h>-1.4?(e.yaw=Math.atan2(u.pos.x-e.pos.x,u.pos.z-e.pos.z),n.slash=!0,s.grabT=0):s.grabT>r.react&&e.grabCd<=0&&(e.yaw=Math.atan2(u.pos.x-e.pos.x,u.pos.z-e.pos.z),n.grab=!0,s.grabT=0)):s.grabT=0}!c&&s.mode==="patrol"&&(s.path=null)}function cl(i,e,t){if(!e)return Le(i,Se.copy(t).setY(t.y+.4),3);let{W:n,H:s,x0:r,z0:o,cell:a,cellNodes:l,nodes:c}=i,u=Math.floor((t.x-r)/a),f=Math.floor((t.z-o)/a),h=-1,d=1e9;for(let p=0;p<=14;p++){for(let m=f-p;m<=f+p;m++)for(let g=u-p;g<=u+p;g++){if(Math.max(Math.abs(g-u),Math.abs(m-f))!==p||g<0||m<0||g>=n||m>=s)continue;let _=l[m*n+g];if(_)for(let x of _){if(!e[x]||i.blocked[x])continue;let v=Math.hypot(c.x[x]-t.x,c.z[x]-t.z)+Math.abs(c.y[x]-t.y)*.3;v<d&&(d=v,h=x)}}if(h>=0)break}return h}function U_(i,e){return!!(e&&i.over&&i.over.win===(e.kind==="monster"?"monster":"monkey"))}function zh(i,e,t){let n=U_(i,e),s=e.st,r=e.alive&&e.kind==="monkey"&&e.carry?e.carry:0;s.coins+=r,e.carry=0;let o=s.coins,a=[];if(t==="monkey"){a.push("S\u1ED1ng \u0111\u01B0\u1EE3c: "+Tr(s.alive)),e.escaped?(o+=15,a.push("Ch\u1EA1y tho\xE1t ra ngo\xE0i: +15 \u{1F34C}")):e.alive&&e.kind==="monkey"&&(o+=10,a.push("S\u1ED1ng s\xF3t \u0111\u1EBFn cu\u1ED1i: +10 \u{1F34C}")),s.freed&&(o+=s.freed*2,a.push("Gi\xE3y tho\xE1t kh\u1ECFi "+On+": "+s.freed+" l\u1EA7n, +"+s.freed*2+" \u{1F34C}")),s.hits&&(o+=s.hits,a.push("B\u1EAFn tr\xFAng "+On+": "+s.hits+" l\u1EA7n, +"+s.hits+" \u{1F34C}"));let l=i.chars.filter(c=>c.kind==="monkey"||c.infected);i.chars.some(c=>!c.alive||c.infected)&&l.every(c=>c===e||c.st.alive<=s.alive+.01)&&(o+=3,a.push("S\u1ED0NG L\xC2U NH\u1EA4T! +3 \u{1F34C}")),s.tasks>1&&a.push("Th\u1EDDi gian s\u1EEDa tr\u1EA1m: "+Math.round(s.tasks)+" gi\xE2y")}return s.catches&&(o+=s.catches*3,a.push("B\u1EAFt \u0111\u01B0\u1EE3c kh\u1EC9: "+s.catches+" con, +"+s.catches*3+" \u{1F34C}")),n&&(o+=5,a.push("Phe b\u1EA1n th\u1EAFng: +5 \u{1F34C}")),a.unshift("Chu\u1ED1i gi\u1EEF \u0111\u01B0\u1EE3c trong v\xE1n: "+s.coins+" \u{1F34C}"),a.push("T\u1ED5ng chu\u1ED1i nh\u1EADn: "+o+" \u{1F34C}"),{earn:o,lines:a,won:n}}var O_=["cocoa","black","honey","ivory","lagoon"],F_=["maw","hollow","black","umber","sulfur","ivory"],B_=["saw","cleaver","talons"],Li=["song","nhiem","thoat"],xl=["Ch\u1EA1y \u0111i!","Qu\xE1i \u1EDF \u0111\xE2y!","Theo t\xF4i!","C\u1EE9u v\u1EDBi!","C\u1EA3m \u01A1n!","Hay l\u1EAFm!","GG","S\u1EEDa tr\u1EA1m n\xE0y \u0111i!","C\u1EEDa m\u1EDF r\u1ED3i!","Xin l\u1ED7i!"];function Hh(i,e=new Date){let t=/^(\d{4})-(\d{2})-(\d{2})$/.exec(String(i||""));if(!t)return null;let n=+t[1],s=+t[2],r=+t[3],o=new Date(Date.UTC(n,s-1,r));if(o.getUTCFullYear()!==n||o.getUTCMonth()!==s-1||o.getUTCDate()!==r||n<1900||o>e)return null;let a=e.getUTCFullYear()-n;return(e.getUTCMonth()+1<s||e.getUTCMonth()+1===s&&e.getUTCDate()<r)&&a--,a}var Gh=i=>i==null?null:i<13?"child":i<18?"teen":"adult",eo=i=>typeof i=="string"&&/^[a-z0-9_]{3,16}$/.test(i),yl=i=>typeof i=="string"&&i.length>=8&&i.length<=128;function vl(i){return typeof i!="string"||(i=i.normalize("NFC").replace(/[\u0000-\u001f\u007f-\u009f\u200b-\u200f\u202a-\u202e\u2060-\u206f]/g,"").replace(/\s+/g," ").trim(),i.length<2||i.length>20)||!/^[\p{L}\p{N} _.\-]+$/u.test(i)?null:Wh(i)}function to(i){return typeof i!="string"||(i=i.normalize("NFC").replace(/[\u0000-\u001f\u007f-\u009f\u200b-\u200f\u202a-\u202e\u2060-\u206f]/g," ").replace(/\s+/g," ").trim(),!i)?null:Wh(i.slice(0,200))}var k_=["\u0111m","dm","\u0111mm","dmm","vcl","vkl","vl","c\u1EB7c","cac","l\u1ED3n","lon","bu\u1ED3i","buoi","\u0111\xE9o","deo","\u0111\u1ECBt","dit","\u0111\u0129","ch\xF3 \u0111\u1EBB","cho de","\xF3c ch\xF3","oc cho","fuck","fucking","shit","bitch","cunt","dick","pussy","nigger","nigga","faggot","retard"],z_=new RegExp("(^|[^\\p{L}\\p{N}])("+k_.map(i=>i.replace(/[.*+?^${}()|[\]\\]/g,"\\$&")).join("|")+")(?=$|[^\\p{L}\\p{N}])","giu");function Wh(i){return i.replace(z_,(e,t,n)=>t+"*".repeat(n.length))}var _l={fur:"cocoa",skin:"maw",weap:"saw",hat:!0,scarf:!0,vol:.8,mus:.5,sens:1,inv:!1,qual:1,fp:!1,lang:"vi",mutes:[]},ml=(i,e,t,n)=>typeof i=="number"&&isFinite(i)?Math.min(t,Math.max(e,i)):n,gl=(i,e,t)=>e.includes(i)?i:t;function no(i,e=_l){i=i&&typeof i=="object"?i:{};let t=Object.assign({},_l,e);return{fur:gl(i.fur,O_,t.fur),skin:gl(i.skin,F_,t.skin),weap:gl(i.weap,B_,t.weap),hat:typeof i.hat=="boolean"?i.hat:t.hat,scarf:typeof i.scarf=="boolean"?i.scarf:t.scarf,vol:ml(i.vol,0,1,t.vol),mus:ml(i.mus,0,1,t.mus),sens:ml(i.sens,.2,3,t.sens),inv:typeof i.inv=="boolean"?i.inv:t.inv,qual:[0,1,2].includes(i.qual)?i.qual:t.qual,fp:typeof i.fp=="boolean"?i.fp:t.fp,lang:i.lang==="en"?"en":i.lang==="vi"?"vi":t.lang,mutes:Array.isArray(i.mutes)?[...new Set(i.mutes.filter(n=>Number.isInteger(n)&&n>0))].slice(0,200):t.mutes||[]}}var Ms=i=>typeof i=="number"&&isFinite(i),Vh=i=>i>.5?1:i<-.5?-1:0;function Sl(i){i=i&&typeof i=="object"?i:{};let e=Ms(i.x)?i.x:0,t=Ms(i.z)?i.z:0,n=Math.hypot(e,t);n>1&&(e/=n,t/=n);let s={x:e,z:t,lookYaw:Ms(i.ly)?(i.ly%(Math.PI*2)+Math.PI*2)%(Math.PI*2):0,lookP:Ms(i.lp)?Math.min(1.45,Math.max(-1.45,i.lp)):0,kf:Vh(i.kf),ks:Vh(i.ks),sprint:!!i.sp,use:!!i.use,fp:!!i.fp,jump:!!i.j,lunge:!!i.lu,roar:!!i.ro,drop:!!i.dr,emote:!!i.em,grab:!!i.gr,slash:!!i.sl,peel:!!i.pe,fire:!!i.fi,mash:Number.isInteger(i.ma)?Math.min(10,Math.max(0,i.ma)):0,aim:null};if(s.fire&&Array.isArray(i.aim)&&i.aim.length===3&&i.aim.every(Ms)){let[r,o,a]=i.aim,l=Math.hypot(r,o,a);l>.01?s.aim=[r/l,o/l,a/l]:s.fire=!1}else s.fire=!1;return s}var et={alive:1,escaped:2,infected:4,climbing:8,ground:16,gun:32,monster:64,hide:128,flip:256,emote:512,bot:1024,wall:2048,sprint:4096,hand2:8192,thrown:16384};var re=i=>Math.round(i*100)/100,bs=i=>Math.round(i*1e3)/1e3;function Xh(i,e){let t=0;if(i.alive&&(t|=et.alive),i.escaped&&(t|=et.escaped),i.infected&&(t|=et.infected),i.climbing&&(t|=et.climbing),i.ground&&(t|=et.ground),i.gun&&(t|=et.gun),i.kind==="monster"&&(t|=et.monster),i.bot&&(t|=et.bot),i.wallN&&(t|=et.wall),i.inp&&i.inp.sprint&&(t|=et.sprint),i.hand2&&(t|=et.hand2),i.thrown&&(t|=et.thrown),e||!i.alive||i.escaped)return[i.id,e?t|et.hide:t];let n=i.wallN||i.lastN,s=[i.id,t,re(i.pos.x),re(i.pos.y),re(i.pos.z),re(i.vel.x),re(i.vel.y),re(i.vel.z),re(i.yaw),bs(i.gait||0),bs(i.stride||0),i.grabbedBy?i.grabbedBy.id+1:0,i.holding?i.holding.id+1:0,re(n?n.x:0),re(n?n.z:0),2-i.arms,i.carry,re(i.stunT),re(i.landT),re(i.landV),re(i.lungeT),re(i.slashT),re(i.ripT),re(i.flipT||0),re(i.emoteT),re(i.invulnT),re(i.mantleT||0),re(i.attackCd),i.killK||0,i.killK&&i.killD?re(1-i.killT/i.killD):0,i.limb||0],r=s.length;for(;r>2&&!s[r-1];)r--;return s.length=r,s}function qh(i){return[Math.round(i.stamina),re(i.slashCd),re(i.dashCd),i.peels,re(i.peelRe),re(i.lungeCd),re(i.roarCd),i.gun?i.gun.ammo:0,re(i.escapeBar||0)]}function Yh(i){let e={};for(let t in i){if(t==="to")continue;let n=i[t];n&&typeof n=="object"&&"x"in n&&"y"in n&&"z"in n&&typeof n.x=="number"?e[t]={x:bs(n.x),y:bs(n.y),z:bs(n.z),_v:1}:Array.isArray(n)?e[t]=n.slice(0,16):(n===null||["number","string","boolean"].includes(typeof n))&&(e[t]=n)}return e}var so=[];function Kh(){if(so.length)return so.pop();let i=Eu(),e=mh(i),t=gh(e.bvh,i.bounds,.5,i.climbMax??1/0);return Ch(i,e,t)}function bl(i){so.length<2&&so.push(i)}function jh(){bl(Kh())}var G_=10,W_="vua",Zh=25,$h=5,X_=9,q_=18,Y_=95,Z_=.75,Jh="ABCDEFGHJKLMNPQRSTUVWXYZ23456789",Qh=()=>new b,Ts=Qh(),Es=Qh(),ws=class{constructor(e,t){this.hub=e,this.priv=!!t;do this.code=Array.from({length:5},()=>Jh[Math.random()*Jh.length|0]).join("");while(e.rooms.has(this.code));this.members=new Map,this.host=null,this.state="lobby",this.count=-1,this.G=null,this.chat=[],this.endT=0,this.acc=0,this.snapK=0}get size(){return this.members.size}info(){let e=[...this.members.values()].map(t=>({id:t.user.id,name:t.user.display,av:t.user.avatar_ver,vote:t.vote||null,voice:t.user.agegrp==="adult",inGame:!!(this.G&&this.G.byUid.has(t.user.id))}));return{t:"room",code:this.code,priv:this.priv,host:this.host,state:this.state,count:this.count<0?null:Math.ceil(this.count),players:e,max:10}}broadcast(e,t){let n=JSON.stringify(e);for(let s of this.members.values())(!t||t(s))&&s.conn.sendRaw(n)}sync(){this.broadcast(this.info())}join(e,t){if(this.members.size>=10&&!this.members.has(e.id))return"Ph\xF2ng \u0111\xE3 \u0111\u1EE7 "+10+" ng\u01B0\u1EDDi.";let n=this.members.get(e.id);return this.members.set(e.id,{user:e,conn:t,vote:n?n.vote:null}),t.room=this,this.host||(this.host=e.id),this.G&&this.G.byUid.has(e.id)?this.takeBack(e.id,t):this.state==="lobby"&&!this.priv&&this.count<0&&(this.count=Zh),this.sync(),this.sys(e.display+" \u0111\xE3 v\xE0o ph\xF2ng."),null}leave(e){let t=this.members.get(e);if(t){if(this.members.delete(e),t.conn.room===this&&(t.conn.room=null),this.G&&this.dropChar(e),this.host===e&&(this.host=this.members.size?this.members.keys().next().value:null),!this.members.size){this.close();return}this.sys(t.user.display+" \u0111\xE3 r\u1EDDi ph\xF2ng."),this.sync()}}disconnect(e){let t=this.members.get(e);if(t){if(this.G&&this.G.byUid.has(e)){this.dropChar(e),t.conn=mn,this.sync();return}this.leave(e)}}close(){this.G&&(bl(this.G.world),this.G=null),this.hub.rooms.delete(this.code)}sys(e){this.broadcast({t:"chat",sys:!0,text:e})}vote(e,t){let n=this.members.get(e);!n||this.state!=="lobby"||!Li.includes(t)||(n.vote=t,!this.priv&&[...this.members.values()].every(s=>s.vote)&&this.count>$h&&(this.count=$h),this.sync())}start(e){return this.state!=="lobby"?"V\xE1n \u0111ang ch\u01A1i.":this.priv&&e!==this.host?"Ch\u1EC9 ch\u1EE7 ph\xF2ng m\u1EDBi b\u1EAFt \u0111\u1EA7u \u0111\u01B0\u1EE3c.":(this.count=.01,null)}begin(){let e=[...this.members.values()].filter(c=>c.conn!==mn);if(!e.length){this.count=-1;return}let t={};for(let c of Li)t[c]=0;for(let c of e)c.vote&&t[c.vote]++;let n=Math.max(...Object.values(t)),s=Li.filter(c=>t[c]===n),r=s[Math.random()*s.length|0],o=e.map(c=>{let u=c.user.saveObj;return{uid:c.user.id,name:c.user.display,fur:u.fur,hat:u.hat,scarf:u.scarf,skin:u.skin,weap:u.weap}}),a=o.length>=2?Math.random()*o.length|0:Math.random()<.25?0:-1,l=Ph(Kh(),{mode:r,diff:W_,players:Math.max(G_,o.length+1),humans:o,monsterIdx:a});l.byUid=new Map,l.inputs=new Map,l.role0=new Map,l.seen=new Map,l.last=new Map;for(let c of l.chars)c.uid&&(l.byUid.set(c.uid,c),l.role0.set(c.uid,c.kind),l.inputs.set(c.uid,{cur:Sl({}),one:{},mash:0,mashT:0}));this.G=l,this.state="play",this.count=-1,this.acc=0,this.snapK=0,this.endT=0,this.rewarded=!1;for(let c of e)c.vote=null;for(let c of e)this.sendInit(c);this.sync()}sendInit(e){let t=this.G,n=t.byUid.get(e.user.id),s=r=>[+r.x.toFixed(3),+r.y.toFixed(3),+r.z.toFixed(3)];e.conn.send({t:"init",me:n?n.id:-1,mode:t.mode,diff:t.diff,n:t.chars.length,gameT:t.t,chars:t.chars.map(r=>({id:r.id,kind:r.kind,name:r.name,uid:r.uid||0,fur:r.fur,hat:r.hat,scarf:r.scarf,skin:r.skin||null,weap:r.weap||null})),coins:t.coins.map(r=>s(r.p)),bins:t.bins.map(r=>s(r.p)),tasks:t.tasks.map(r=>s(r.p)),door:n&&n.kind==="monster"?t.door:-1}),t.last.delete(e.user.id)}takeBack(e,t){let n=this.G.byUid.get(e);n&&n.alive&&!n.escaped&&(n.bot=!1,n.isPlayer=!0);let s=this.members.get(e);s.conn=t,this.sendInit(s)}dropChar(e){let t=this.G&&this.G.byUid.get(e);if(!t)return;t.bot=!0,t.isPlayer=!1;let n=t.inp;n.x=n.z=0,n.sprint=n.use=!1,n.lookYaw=n.lookP=n.kf=n.ks=n.face=null}input(e,t){let n=this.G;if(!n)return;let s=n.inputs.get(e);if(!s)return;let r=Sl(t);s.cur=r;for(let o of["jump","lunge","roar","drop","emote","grab","slash","peel"])r[o]&&(s.one[o]=!0);if(r.fire&&(s.one.fire=!0,s.one.aim=r.aim),r.mash){let o=n.t;o-s.mashT>1&&(s.mashT=o,s.mash=0);let a=Math.max(0,Math.min(r.mash,14-s.mash));s.mash+=a,s.one.mash=(s.one.mash||0)+a}}applyInputs(){let e=this.G;for(let[t,n]of e.inputs){let s=e.byUid.get(t);if(!s||!s.isPlayer)continue;let r=s.inp,o=n.cur;r.x=o.x,r.z=o.z,r.lookYaw=o.lookYaw,r.lookP=o.lookP,r.kf=o.kf,r.ks=o.ks,r.sprint=o.sprint,r.use=o.use,r.fp=o.fp,r.face=s.kind==="monster"||s.gun||o.fp?o.lookYaw:null;let a=n.one;for(let l of["jump","lunge","roar","drop","emote","grab","slash","peel"])a[l]&&(r[l]=!0);a.fire&&a.aim&&(r.fire=!0,r.aim=new b(a.aim[0],a.aim[1],a.aim[2])),a.mash&&(r.mash=a.mash),n.one={}}}tick(e){if(this.state==="lobby"){if(this.count>0){let s=Math.ceil(this.count);this.count-=e,this.count<=0?this.begin():Math.ceil(this.count)!==s&&this.sync()}return}let t=this.G;if(!t)return;this.acc+=e;let n=0;for(;this.acc>=1/60&&n<4;)this.applyInputs(),t.step(1/60),this.acc-=1/60,n++,this.pendingEv=(this.pendingEv||[]).concat(t.ev),t.ev.length=0,++this.snapK>=60/20&&(this.snapK=0,this.snapshot());n===4&&(this.acc=0),t.over&&!this.rewarded&&t.t-t.over.at>2.6&&this.finish(),this.rewarded&&(this.endT+=e,this.endT>X_&&this.toLobby())}visibleTo(e,t){let n=this.G;if(!e||!e.alive||e.escaped||e.kind!=="monster"||t.kind==="monster"||t===e||!t.alive||t.escaped||e.holding===t||t.grabbedBy===e||n.revealT>0)return!0;let s=t.pos.x-e.pos.x,r=t.pos.y-e.pos.y,o=t.pos.z-e.pos.z,a=Math.hypot(s,r,o);if(a<q_)return!0;let l=e.id*64+t.id,c=n.seen.get(l)||-9;if(n.t-c<Z_)return!0;if(a>Y_)return!1;let u=n.world;Ts.set(e.pos.x,e.pos.y+e.r*2+e.h*.85,e.pos.z),Es.set(t.pos.x,t.pos.y+t.r+t.h,t.pos.z);let f=Ct(u,Ts,Es);return f||(Ts.y+=2.6,f=Ct(u,Ts,Es)),f||(Es.y=t.pos.y+.2,f=Ct(u,Ts,Es)),f&&n.seen.set(l,n.t),f}snapshot(){let e=this.G,t=this.pendingEv||[];this.pendingEv=[];let n=e.tasks.map(a=>[Math.round(a.prog*100)/100,a.done?1:0,a.who?1:0]),s=e.coins.map(a=>a.on?1:0).join(""),r=JSON.stringify(e.pickups.map(a=>[a.on?1:0,+a.p.x.toFixed(2),+a.p.y.toFixed(2),+a.p.z.toFixed(2)])),o=e.bins.map(a=>Math.round(a.pulse*100)/100);for(let a of this.members.values()){if(a.conn===mn)continue;let l=e.byUid.get(a.user.id);if(!l)continue;let c=e.last.get(a.user.id)||{};e.last.set(a.user.id,c);let u={t:"s",gt:+e.t.toFixed(3),c:e.chars.map(h=>Xh(h,!this.visibleTo(l,h))),me:qh(l),g:{l:+e.left.toFixed(2),rl:+e.releaseT.toFixed(2),rv:+(e.revealT||0).toFixed(2),eo:e.exitsOpen?1:0,oi:e.openIdx,tk:n,bp:o,esc:e.escaped}};(l.kind==="monster"||e.exitsOpen)&&(u.g.d=e.door),c.coins!==s&&(u.g.co=s,c.coins=s),c.picks!==r&&(u.g.pk=JSON.parse(r),c.picks=r);let f=[];for(let h of t)(h.to==null||h.to===l.id)&&f.push(Yh(h));f.length&&(u.ev=f),e.over&&(u.over={win:e.over.win,why:e.over.why,at:e.over.at}),a.conn.send(u)}}finish(){let e=this.G;this.rewarded=!0,this.endT=0;let t=s=>s.escaped?0:s.kind==="monkey"&&s.alive?1:s.kind==="monster"&&!s.infected?3:2,n=e.chars.slice().sort((s,r)=>t(s)-t(r)||r.st.alive-s.st.alive).map(s=>{let r=s.kind==="monster"&&!s.infected,o=s.escaped?["\u0110\xE3 tho\xE1t","g"]:r?["B\u1EAFt "+s.st.catches+" con","y"]:s.infected?["B\u1ECB nhi\u1EC5m","b"]:s.alive?["C\xF2n s\u1ED1ng","g"]:["B\u1ECB b\u1EAFt","b"];return{id:s.id,uid:s.uid||0,name:s.name,role:r?On:s.infected?"Kh\u1EC9 nhi\u1EC5m":"Kh\u1EC9",res:o[0],cls:o[1],alive:r?"":Tr(s.st.alive)}});for(let[s,r]of e.byUid){let o=zh(e,r,e.role0.get(s)),a=this.hub.addCoins(s,o.earn,o.won),l=this.members.get(s);l&&l.conn!==mn&&l.conn.send({t:"end",won:o.won,lines:o.lines,earn:o.earn,coins:a?a.coins:null,why:e.over.why,table:n})}}toLobby(){this.G&&(bl(this.G.world),this.G=null);for(let[e,t]of[...this.members])t.conn===mn&&this.members.delete(e);if(!this.members.size){this.close();return}(this.host==null||!this.members.has(this.host))&&(this.host=this.members.keys().next().value),this.state="lobby",this.count=this.priv?-1:Zh,this.rewarded=!1,this.sync()}side(e){let t=this.G&&this.G.byUid.get(e);return t&&this.state==="play"&&(!t.alive||t.escaped)?"ghost":"live"}canHear(e,t){if(!this.G||this.state!=="play")return!0;let n=this.side(e),s=this.side(t);return n==="live"?!0:s==="ghost"}voiceTargets(e){let t=[],n=this.G,s=n&&n.byUid.get(e);for(let r of this.members.values())if(!(r.user.id===e||r.conn===mn||r.user.agegrp!=="adult")&&this.canHear(e,r.user.id)){if(n&&this.state==="play"&&s&&this.side(e)==="live"){let o=n.byUid.get(r.user.id);if(o&&this.side(r.user.id)==="live"&&o.pos.distanceTo(s.pos)>35)continue}t.push(r)}return t}},mn={send(){},sendRaw(){},sendBin(){},dead:!0};var VA=Bn.dirname(J_(import.meta.url)),ef=+(process.env.PORT||8787),tf=process.env.HOST||"0.0.0.0",of=Bn.resolve(process.env.DATA_DIR||Bn.join(process.cwd(),"data")),As=process.env.WEB_DIR?Bn.resolve(process.env.WEB_DIR):null,K_=process.env.TRUST_PROXY==="1",Rs=(...i)=>console.log(new Date().toISOString(),...i),{q:X}=Nc(of),ut=()=>Date.now(),Yt={register:new ke(5,5/3600),regTry:new ke(30,30/3600),loginIp:new ke(20,20/600),loginUser:new ke(10,10/900),conn:new ke(20,1),avatar:new ke(10,10/3600)};setInterval(()=>{for(let i of Object.values(Yt))i.sweep();X.cleanSessions.run(ut())},6e4).unref();var ye={rooms:new Map,online:new Map,addCoins(i,e,t){X.addCoins.run(Math.max(0,e|0),t?1:0,i);let n=this.online.get(i),s=X.userById.get(i);return n&&n.user&&(n.user.coins=s.coins),s}};function j_(i){let e=Object.assign({},i);return delete e.pass,delete e.avatar,e.saveObj=no(Q_(e.save)),e}function Q_(i){try{return JSON.parse(i)}catch{return{}}}var Ui=i=>({id:i.id,username:i.username,display:i.display,group:i.agegrp,coins:i.coins,av:i.avatar_ver,games:i.games,wins:i.wins}),Oi=(i,e)=>!!X.blockedEither.get(i,e,e,i),wl=(i,e)=>{let t=X.friendRow.get(i,e,e,i);return!!(t&&t.ok)},ex=1,El=class{constructor(e,t){this.id=ex++,this.ws=e,this.ip=t,this.user=null,this.room=null,this.alive=!0,this.lim={msg:new ke(80,60),input:new ke(45,40),chat:new ke(5,1/1.2),social:new ke(15,15/60),voice:new ke(40,30),report:new ke(5,5/3600)},this.strikes=0,this.dms=[]}sendRaw(e){this.ws.readyState===1&&this.ws.bufferedAmount<2e6&&this.ws.send(e)}send(e){this.sendRaw(JSON.stringify(e))}sendBin(e){this.ws.readyState===1&&this.ws.bufferedAmount<2e6&&this.ws.send(e,{binary:!0})}strike(e=1){this.strikes+=e,this.strikes>200&&(this.send({t:"kicked",reason:"G\u1EEDi qu\xE1 nhi\u1EC1u d\u1EEF li\u1EC7u."}),this.ws.close(4008,"spam"))}},Fn=new Map;function Al(i,e){let t=j_(e),n=ye.online.get(t.id);n&&n!==i&&(n.send({t:"kicked",reason:"T\xE0i kho\u1EA3n v\u1EEBa \u0111\u0103ng nh\u1EADp \u1EDF n\u01A1i kh\xE1c."}),n.replaced=!0,n.ws.close(4001,"replaced")),i.user=t,ye.online.set(t.id,i),X.seen.run(ut(),t.id);for(let s of ye.rooms.values())if(s.members.has(t.id)){s.join(t,i);break}return oo(t.id),t}function af(i){let e=i.user;e&&(ye.online.get(e.id)===i&&(ye.online.delete(e.id),i.room&&i.room.disconnect(e.id),oo(e.id)),i.user=null)}function Rl(i){let e=Fc();return X.addSession.run(Ji(e),i,ut()+Oc*864e5),e}function kn(i){return X.friendsOf.all(i,i,i).map(e=>({id:e.id,name:e.display,av:e.avatar_ver,state:e.ok?"ok":e.a===i?"out":"in",online:e.ok?ye.online.has(e.id):!1,room:!!(e.ok&&ye.online.get(e.id)&&ye.online.get(e.id).room)}))}function Di(i){let e=ye.online.get(i);e&&e.send({t:"friends",list:kn(i)})}function oo(i){for(let e of X.friendsOf.all(i,i,i))e.ok&&Di(e.id)}var ae={},ro=class extends Error{},G=i=>{throw new ro(i)},Me=i=>(i.user||G("B\u1EA1n ch\u01B0a \u0111\u0103ng nh\u1EADp."),i.user);ae.hello=(i,e)=>{if(e.proto!==1&&G("B\u1EA3n game c\u0169, h\xE3y t\u1EA3i b\u1EA3n m\u1EDBi."),e.token){let t=X.session.get(Ji(e.token));if(t&&t.expires>ut()){let n=X.userById.get(t.user_id);if(n&&!n.banned){let s=Al(i,n);return{user:Ui(s),save:s.saveObj}}if(n&&n.banned)return{banned:n.ban_reason||"T\xE0i kho\u1EA3n \u0111\xE3 b\u1ECB kho\xE1."}}}return{user:null}};ae.register=async(i,e)=>{i.user&&G("B\u1EA1n \u0111\xE3 \u0111\u0103ng nh\u1EADp."),(!Yt.regTry.take(i.ip)||!Yt.register.can(i.ip))&&G("T\u1EA1o t\xE0i kho\u1EA3n qu\xE1 nhi\u1EC1u l\u1EA7n, h\xE3y th\u1EED l\u1EA1i sau.");let t=String(e.username||"").toLowerCase();eo(t)||G("T\xEAn \u0111\u0103ng nh\u1EADp 3-16 k\xFD t\u1EF1: ch\u1EEF th\u01B0\u1EDDng kh\xF4ng d\u1EA5u, s\u1ED1, d\u1EA5u _."),yl(e.password)||G("M\u1EADt kh\u1EA9u c\u1EA7n \xEDt nh\u1EA5t 8 k\xFD t\u1EF1."),String(e.password).toLowerCase().includes(t)&&G("M\u1EADt kh\u1EA9u kh\xF4ng \u0111\u01B0\u1EE3c ch\u1EE9a t\xEAn \u0111\u0103ng nh\u1EADp.");let n=vl(e.display);n||G("T\xEAn hi\u1EC3n th\u1ECB 2-20 k\xFD t\u1EF1.");let s=Hh(e.dob);(s==null||s>120)&&G("Ng\xE0y sinh kh\xF4ng h\u1EE3p l\u1EC7.");let r=Gh(s);r==="child"&&G("B\u1EA1n c\u1EA7n t\u1EEB 13 tu\u1ED5i tr\u1EDF l\xEAn \u0111\u1EC3 t\u1EA1o t\xE0i kho\u1EA3n ch\u01A1i online. B\u1EA1n v\u1EABn ch\u01A1i offline v\u1EDBi m\xE1y \u0111\u01B0\u1EE3c."),X.userByName.get(t)&&G("T\xEAn \u0111\u0103ng nh\u1EADp n\xE0y \u0111\xE3 c\xF3 ng\u01B0\u1EDDi d\xF9ng.");let o=await Hs(e.password);X.userByName.get(t)&&G("T\xEAn \u0111\u0103ng nh\u1EADp n\xE0y \u0111\xE3 c\xF3 ng\u01B0\u1EDDi d\xF9ng."),Yt.register.take(i.ip);let a=JSON.stringify(no(e.save||{})),l=X.addUser.run(t,o,n,e.dob,r,a,ut(),ut()),c=X.userById.get(Number(l.lastInsertRowid));Rs("register",c.id,t,r);let u=Al(i,c);return{token:Rl(c.id),user:Ui(u),save:u.saveObj}};ae.login=async(i,e)=>{i.user&&G("B\u1EA1n \u0111\xE3 \u0111\u0103ng nh\u1EADp.");let t=String(e.username||"").toLowerCase();Yt.loginIp.take(i.ip)||G("\u0110\u0103ng nh\u1EADp qu\xE1 nhi\u1EC1u l\u1EA7n, h\xE3y \u0111\u1EE3i v\xE0i ph\xFAt."),(!eo(t)||typeof e.password!="string")&&G("Sai t\xEAn \u0111\u0103ng nh\u1EADp ho\u1EB7c m\u1EADt kh\u1EA9u."),Yt.loginUser.can(t)||G("Sai qu\xE1 nhi\u1EC1u l\u1EA7n, h\xE3y \u0111\u1EE3i 15 ph\xFAt.");let n=X.userByName.get(t);(n?await Gs(e.password,n.pass):await Uc(e.password))||(Yt.loginUser.take(t),G("Sai t\xEAn \u0111\u0103ng nh\u1EADp ho\u1EB7c m\u1EADt kh\u1EA9u.")),n.banned&&G("T\xE0i kho\u1EA3n \u0111\xE3 b\u1ECB kho\xE1: "+(n.ban_reason||"vi ph\u1EA1m lu\u1EADt ch\u01A1i")+".");let r=Al(i,n);return{token:Rl(n.id),user:Ui(r),save:r.saveObj}};ae.logout=(i,e)=>(e.token&&X.delSession.run(Ji(e.token)),i.room&&i.user&&i.room.leave(i.user.id),af(i),{});ae.password=async(i,e)=>{let t=Me(i),n=X.userById.get(t.id);return yl(e.newPassword)||G("M\u1EADt kh\u1EA9u m\u1EDBi c\u1EA7n \xEDt nh\u1EA5t 8 k\xFD t\u1EF1."),await Gs(String(e.oldPassword||""),n.pass)||G("M\u1EADt kh\u1EA9u c\u0169 kh\xF4ng \u0111\xFAng."),X.setPass.run(await Hs(e.newPassword),t.id),X.delSessionsOf.run(t.id),{token:Rl(t.id)}};ae.save=(i,e)=>{let t=Me(i);return t.saveObj=no(e.save,t.saveObj),X.setSave.run(JSON.stringify(t.saveObj),t.id),{save:t.saveObj}};ae.profile=(i,e)=>{let t=Me(i),n=vl(e.display);return n||G("T\xEAn hi\u1EC3n th\u1ECB 2-20 k\xFD t\u1EF1."),X.setDisplay.run(n,t.id),t.display=n,oo(t.id),i.room&&i.room.sync(),{user:Ui(t)}};ae.me=i=>{let e=Me(i),t=X.userById.get(e.id);return e.coins=t.coins,e.avatar_ver=t.avatar_ver,{user:Ui(e),save:e.saveObj}};ae.friends=i=>({list:kn(Me(i).id)});ae["friend.add"]=(i,e)=>{let t=Me(i);i.lim.social.take(1)||G("Ch\u1EADm l\u1EA1i m\u1ED9t ch\xFAt.");let n=String(e.username||"").toLowerCase(),s=Number.isInteger(e.id)?X.userById.get(e.id):eo(n)&&X.userByName.get(n);(!s||s.banned)&&G("Kh\xF4ng t\xECm th\u1EA5y ng\u01B0\u1EDDi ch\u01A1i n\xE0y."),s.id===t.id&&G("\u0110\xE2y l\xE0 t\xE0i kho\u1EA3n c\u1EE7a b\u1EA1n."),Oi(t.id,s.id)&&G("Kh\xF4ng g\u1EEDi \u0111\u01B0\u1EE3c l\u1EDDi m\u1EDDi."),X.countFriends.get(t.id,t.id).n>=200&&G("Danh s\xE1ch b\u1EA1n b\xE8 \u0111\xE3 \u0111\u1EA7y.");let r=X.friendRow.get(t.id,s.id,s.id,t.id);if(r&&r.ok&&G("Hai b\u1EA1n \u0111\xE3 l\xE0 b\u1EA1n b\xE8."),r&&r.a===s.id)return X.acceptFriend.run(s.id,t.id),Di(s.id),{list:kn(t.id),note:"\u0110\xE3 k\u1EBFt b\u1EA1n."};X.addFriendReq.run(t.id,s.id,ut());let o=ye.online.get(s.id);return o&&o.send({t:"friendReq",from:t.id,name:t.display}),Di(s.id),{list:kn(t.id),note:"\u0110\xE3 g\u1EEDi l\u1EDDi m\u1EDDi k\u1EBFt b\u1EA1n."}};ae["friend.accept"]=(i,e)=>{let t=Me(i),n=+e.id,s=X.friendRow.get(t.id,n,n,t.id);return(!s||s.ok||s.b!==t.id)&&G("Kh\xF4ng c\xF3 l\u1EDDi m\u1EDDi n\xE0y."),X.acceptFriend.run(n,t.id),Di(n),{list:kn(t.id)}};ae["friend.remove"]=(i,e)=>{let t=Me(i),n=+e.id;return X.delFriend.run(t.id,n,n,t.id),Di(n),{list:kn(t.id)}};ae.block=(i,e)=>{let t=Me(i),n=+e.id;return(!Number.isInteger(n)||n===t.id||!X.userById.get(n))&&G("Kh\xF4ng t\xECm th\u1EA5y ng\u01B0\u1EDDi ch\u01A1i n\xE0y."),X.addBlock.run(t.id,n,ut()),X.delFriend.run(t.id,n,n,t.id),Di(n),{blocks:X.blocksOf.all(t.id),list:kn(t.id)}};ae.unblock=(i,e)=>{let t=Me(i);return X.delBlock.run(t.id,+e.id),{blocks:X.blocksOf.all(t.id)}};ae.blocks=i=>({blocks:X.blocksOf.all(Me(i).id)});var tx=["chat","voice","name","avatar","cheat","other"];ae.report=(i,e)=>{let t=Me(i),n=+e.id;(!X.userById.get(n)||n===t.id)&&G("Kh\xF4ng t\xECm th\u1EA5y ng\u01B0\u1EDDi ch\u01A1i n\xE0y."),tx.includes(e.reason)||G("H\xE3y ch\u1ECDn l\xFD do."),i.lim.report.take(1)||G("B\u1EA1n \u0111\xE3 b\xE1o c\xE1o nhi\u1EC1u l\u1EA7n, h\xE3y th\u1EED l\u1EA1i sau.");let r=[];if(i.room)for(let o of i.room.chat)(o.from===n||o.from===t.id)&&r.push(o);for(let o of i.dms)(o.from===n||o.to===n)&&r.push(o);return X.addReport.run(t.id,n,e.reason,to(String(e.note||""))||null,JSON.stringify(r.slice(-40)),ut()),Rs("report",t.id,"->",n,e.reason),{note:"\u0110\xE3 g\u1EEDi b\xE1o c\xE1o. C\u1EA3m \u01A1n b\u1EA1n."}};ae.dm=(i,e)=>{let t=Me(i);i.lim.chat.take(1)||G("B\u1EA1n nh\u1EAFn nhanh qu\xE1.");let n=+e.to,s=to(e.text);s||G("Tin nh\u1EAFn tr\u1ED1ng."),(!wl(t.id,n)||Oi(t.id,n))&&G("Ch\u1EC9 nh\u1EAFn \u0111\u01B0\u1EE3c cho b\u1EA1n b\xE8.");let r={t:"dm",from:t.id,to:n,name:t.display,text:s,at:ut()},o={from:t.id,to:n,text:s,at:r.at};i.dms.push(o),i.dms.length>60&&i.dms.shift();let a=ye.online.get(n);return a||G("B\u1EA1n \u1EA5y \u0111ang offline."),a.dms.push(o),a.dms.length>60&&a.dms.shift(),a.send(r),{at:r.at}};ae.chat=(i,e)=>{let t=Me(i),n=i.room;n||G("B\u1EA1n ch\u01B0a \u1EDF trong ph\xF2ng n\xE0o."),i.lim.chat.take(1)||G("B\u1EA1n nh\u1EAFn nhanh qu\xE1.");let s,r=!1;Number.isInteger(e.quick)&&xl[e.quick]?(s=xl[e.quick],r=!0):(t.agegrp!=="adult"&&G("T\xE0i kho\u1EA3n d\u01B0\u1EDBi 18 tu\u1ED5i ch\u1EC9 d\xF9ng \u0111\u01B0\u1EE3c c\xE2u chat nhanh trong ph\xF2ng."),s=to(e.text),s||G("Tin nh\u1EAFn tr\u1ED1ng."));let o={from:t.id,text:s,at:ut()};n.chat.push(o),n.chat.length>80&&n.chat.shift();let a=JSON.stringify({t:"chat",from:t.id,name:t.display,text:s,quick:r,ghost:n.side(t.id)==="ghost"});for(let l of n.members.values()){if(l.conn===mn)continue;let c=l.user.id;c!==t.id&&(Oi(t.id,c)||!n.canHear(t.id,c)||!r&&l.user.agegrp!=="adult"&&!wl(t.id,c))||l.conn.sendRaw(a)}return{}};function ao(i){i.room&&i.user&&i.room.leave(i.user.id),i.room=null}ae["room.quick"]=i=>{let e=Me(i);ao(i);let t=null;for(let s of ye.rooms.values())!s.priv&&s.state==="lobby"&&s.size<10&&![...s.members.keys()].some(r=>Oi(r,e.id))&&(!t||s.size>t.size)&&(t=s);t||(t=new ws(ye,!1),ye.rooms.set(t.code,t));let n=t.join(e,i);return n&&G(n),{code:t.code}};ae["room.create"]=i=>{let e=Me(i);ao(i);let t=new ws(ye,!0);return ye.rooms.set(t.code,t),t.join(e,i),{code:t.code}};ae["room.join"]=(i,e)=>{let t=Me(i),n=ye.rooms.get(String(e.code||"").toUpperCase().trim());n||G("Kh\xF4ng c\xF3 ph\xF2ng v\u1EDBi m\xE3 n\xE0y."),[...n.members.keys()].some(r=>Oi(r,t.id))&&G("Kh\xF4ng v\xE0o \u0111\u01B0\u1EE3c ph\xF2ng n\xE0y."),i.room!==n&&ao(i);let s=n.join(t,i);return s&&G(s),{code:n.code}};ae["room.leave"]=i=>(Me(i),ao(i),{});ae["room.vote"]=(i,e)=>{let t=Me(i);return i.room||G("B\u1EA1n ch\u01B0a \u1EDF trong ph\xF2ng."),Li.includes(e.mode)||G("Ch\u1EBF \u0111\u1ED9 kh\xF4ng c\xF3."),i.room.vote(t.id,e.mode),{}};ae["room.start"]=i=>{let e=Me(i);i.room||G("B\u1EA1n ch\u01B0a \u1EDF trong ph\xF2ng.");let t=i.room.start(e.id);return t&&G(t),{}};ae["room.invite"]=(i,e)=>{let t=Me(i);i.room||G("B\u1EA1n ch\u01B0a \u1EDF trong ph\xF2ng."),i.lim.social.take(1)||G("Ch\u1EADm l\u1EA1i m\u1ED9t ch\xFAt.");let n=+e.to;wl(t.id,n)||G("Ch\u1EC9 m\u1EDDi \u0111\u01B0\u1EE3c b\u1EA1n b\xE8.");let s=ye.online.get(n);return s||G("B\u1EA1n \u1EA5y \u0111ang offline."),s.send({t:"invite",from:t.id,name:t.display,code:i.room.code}),{}};function nx(i,e){if(!(!i.user||!i.room)){if(!i.lim.input.take(1)){i.strike();return}i.room.input(i.user.id,e)}}function ix(i,e){let t=i.user;if(!t||!i.room||t.agegrp!=="adult")return;if(e.length<2||e.length>700||e[0]!==1){i.strike();return}if(!i.lim.voice.take(1))return;let n=Buffer.allocUnsafe(e.length+4);n[0]=1,n.writeUInt32LE(t.id,1),e.copy(n,5,1);for(let s of i.room.voiceTargets(t.id)){let r=s.user.saveObj.mutes;r&&r.includes(t.id)||Oi(t.id,s.user.id)||s.conn.sendBin(n)}}var sx=256*1024;function rx(i){return i.length>8&&i[0]===137&&i[1]===80&&i[2]===78&&i[3]===71?"image/png":i.length>3&&i[0]===255&&i[1]===216&&i[2]===255?"image/jpeg":i.length>12&&i.toString("ascii",0,4)==="RIFF"&&i.toString("ascii",8,12)==="WEBP"?"image/webp":null}var ox=i=>K_&&String(i.headers["x-forwarded-for"]||"").split(",")[0].trim()||i.socket.remoteAddress||"?";function ax(i){i.setHeader("Access-Control-Allow-Origin","*"),i.setHeader("Access-Control-Allow-Headers","Authorization, Content-Type"),i.setHeader("Access-Control-Allow-Methods","GET, POST, DELETE, OPTIONS")}function lx(i){let e=/^Bearer (.+)$/.exec(i.headers.authorization||"");if(!e)return null;let t=X.session.get(Ji(e[1]));if(!t||t.expires<ut())return null;let n=X.userById.get(t.user_id);return n&&!n.banned?n:null}var cx={".html":"text/html; charset=utf-8",".js":"text/javascript; charset=utf-8",".css":"text/css",".webp":"image/webp",".png":"image/png",".jpg":"image/jpeg",".glb":"model/gltf-binary",".mp3":"audio/mpeg",".ogg":"audio/ogg",".wav":"audio/wav",".json":"application/json",".txt":"text/plain; charset=utf-8",".ico":"image/x-icon"},lf=$_.createServer((i,e)=>{ax(e),e.setHeader("X-Content-Type-Options","nosniff");let t=new URL(i.url,"http://x");if(i.method==="OPTIONS"){e.writeHead(204),e.end();return}if(t.pathname==="/health"){e.writeHead(200,{"Content-Type":"application/json"}),e.end(JSON.stringify({ok:!0,proto:1,online:ye.online.size,rooms:ye.rooms.size}));return}let n;if((n=/^\/avatar\/(\d+)$/.exec(t.pathname))&&i.method==="GET"){let s=X.getAvatar.get(+n[1]);if(!s||!s.avatar){e.writeHead(404),e.end();return}e.writeHead(200,{"Content-Type":s.avatar_type,"Cache-Control":"public, max-age=86400","Content-Security-Policy":"default-src 'none'"}),e.end(Buffer.from(s.avatar));return}if(t.pathname==="/avatar"&&(i.method==="POST"||i.method==="DELETE")){let s=lx(i);if(!s){e.writeHead(401),e.end();return}if(i.method==="DELETE"){X.clearAvatar.run(s.id),nf(s.id),e.writeHead(200,{"Content-Type":"application/json"}),e.end('{"ok":true}');return}if(!Yt.avatar.take(s.id)){e.writeHead(429),e.end();return}let r=[],o=0,a=!1;i.on("data",l=>{o+=l.length,o>sx?(a=!0,i.destroy()):r.push(l)}),i.on("end",()=>{if(a)return;let l=Buffer.concat(r),c=rx(l);if(!c){e.writeHead(415),e.end();return}X.setAvatar.run(l,c,s.id),nf(s.id),e.writeHead(200,{"Content-Type":"application/json"}),e.end(JSON.stringify({ok:!0,av:X.getAvatar.get(s.id).avatar_ver}))}),i.on("error",()=>{});return}if(As&&i.method==="GET"){let s=decodeURIComponent(t.pathname);s.endsWith("/")&&(s+="index.html");let r=Bn.join(As,Bn.normalize(s).replace(/^(\.\.[/\\])+/,""));if(r.startsWith(As)&&Tl.existsSync(r)&&Tl.statSync(r).isFile()){e.writeHead(200,{"Content-Type":cx[Bn.extname(r)]||"application/octet-stream"}),Tl.createReadStream(r).pipe(e);return}}e.writeHead(404),e.end()});function nf(i){let e=X.userById.get(i),t=ye.online.get(i);t&&t.user&&(t.user.avatar_ver=e.avatar_ver,t.send({t:"me",user:Ui(t.user)}),t.room&&t.room.sync()),oo(i)}var cf=new Po.default({server:lf,path:"/ws",maxPayload:64*1024,perMessageDeflate:!1});cf.on("connection",(i,e)=>{let t=ox(e);if(!Yt.conn.take(t)||(Fn.get(t)||0)>=8){i.close(4029,"too many");return}Fn.set(t,(Fn.get(t)||0)+1);let n=new El(i,t);i.on("pong",()=>{i._dead=!1}),i.on("message",async(s,r)=>{if(i._dead=!1,!n.lim.msg.take(1)){n.strike();return}if(r){ix(n,s);return}let o;try{o=JSON.parse(s.toString("utf8"))}catch{n.strike(5);return}if(!o||typeof o!="object"||typeof o.t!="string"){n.strike(5);return}if(o.t==="in"){nx(n,o);return}if(o.t==="ping"){n.send({t:"pong",c:o.c});return}let a=ae[o.t],l=o.rid;if(!a){n.strike(5);return}try{let c=await a(n,o);l!=null&&n.send(Object.assign({t:"res",rid:l,ok:!0},c))}catch(c){l!=null&&n.send({t:"res",rid:l,ok:!1,err:c.message||"L\u1ED7i m\xE1y ch\u1EE7."}),c instanceof ro||Rs("error",o.t,c)}}),i.on("close",()=>{Fn.set(t,(Fn.get(t)||1)-1),Fn.get(t)<=0&&Fn.delete(t),n.replaced?n.user=null:af(n)}),i.on("error",()=>{})});setInterval(()=>{for(let i of cf.clients){if(i._dead){i.terminate();continue}i._dead=!0,i.ping()}},15e3).unref();var sf=performance.now();setInterval(()=>{let i=performance.now(),e=Math.min(.1,(i-sf)/1e3);sf=i;for(let t of[...ye.rooms.values()])try{t.tick(e)}catch(n){Rs("room error",t.code,n),t.close()}},1e3/60);jh();lf.listen(ef,tf,()=>Rs(`The Deadly Monkey server: http://${tf}:${ef}  ws path /ws  data ${of}${As?"  web "+As:""}`));export{ye as hub,lf as server};
