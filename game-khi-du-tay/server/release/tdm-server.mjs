import { createRequire as __cr } from 'node:module'; const require = __cr(import.meta.url);
var sf=Object.create;var Tl=Object.defineProperty;var rf=Object.getOwnPropertyDescriptor;var of=Object.getOwnPropertyNames;var af=Object.getPrototypeOf,lf=Object.prototype.hasOwnProperty;var de=(i=>typeof require<"u"?require:typeof Proxy<"u"?new Proxy(i,{get:(e,t)=>(typeof require<"u"?require:e)[t]}):i)(function(i){if(typeof require<"u")return require.apply(this,arguments);throw Error('Dynamic require of "'+i+'" is not supported')});var qe=(i,e)=>()=>{try{return e||i((e={exports:{}}).exports,e),e.exports}catch(t){throw e=0,t}};var cf=(i,e,t,n)=>{if(e&&typeof e=="object"||typeof e=="function")for(let s of of(e))!lf.call(i,s)&&s!==t&&Tl(i,s,{get:()=>e[s],enumerable:!(n=rf(e,s))||n.enumerable});return i};var Wt=(i,e,t)=>(t=i!=null?sf(af(i)):{},cf(e||!i||!i.__esModule?Tl(t,"default",{value:i,enumerable:!0}):t,i));var Rt=qe((Q_,Al)=>{"use strict";var El=["nodebuffer","arraybuffer","fragments"],wl=typeof Blob<"u";wl&&El.push("blob");Al.exports={BINARY_TYPES:El,CLOSE_TIMEOUT:3e4,EMPTY_BUFFER:Buffer.alloc(0),GUID:"258EAFA5-E914-47DA-95CA-C5AB0DC85B11",hasBlob:wl,kForOnEventAttribute:Symbol("kIsForOnEventAttribute"),kListener:Symbol("kListener"),kStatusCode:Symbol("status-code"),kWebSocket:Symbol("websocket"),NOOP:()=>{}}});var Oi=qe((ex,Bn)=>{"use strict";var{websocketMask:Rl,websocketUnmask:uf}=de("http"),{types:{isAnyArrayBuffer:hf}}=de("util"),{EMPTY_BUFFER:Cl}=Rt(),Es=Buffer[Symbol.species];function ff(i,e){if(i.length===0)return Cl;if(i.length===1)return i[0];let t=Buffer.allocUnsafe(e),n=0;for(let s=0;s<i.length;s++){let r=i[s];t.set(r,n),n+=r.length}return n<e?new Es(t.buffer,t.byteOffset,n):t}function df(i,e){if(i.length===0)return Cl;if(i.length===1){let s=i[0];if(s.length===s.buffer.byteLength)return s;let r=Buffer.allocUnsafeSlow(s.length);return r.set(s),r}let t=Buffer.allocUnsafeSlow(e),n=0;for(let s=0;s<i.length;s++){let r=i[s];t.set(r,n),n+=r.length}return n<e?new Es(t.buffer,t.byteOffset,n):t}function ro(i,e,t,n,s){for(let r=0;r<s;r++)t[n+r]=i[r]^e[r&3]}function oo(i,e){for(let t=0;t<i.length;t++)i[t]^=e[t&3]}function pf(i){return i.length===i.buffer.byteLength?i.buffer:i.buffer.slice(i.byteOffset,i.byteOffset+i.length)}function ao(i){if(ao.readOnly=!0,Buffer.isBuffer(i))return i;let e;return hf(i)?e=new Es(i):ArrayBuffer.isView(i)?e=new Es(i.buffer,i.byteOffset,i.byteLength):(e=Buffer.from(i),ao.readOnly=!1),e}Bn.exports={concat:ff,concatSlow:df,mask:ro,toArrayBuffer:pf,toBuffer:ao,unmask:oo};if(Rl)Bn.exports.mask=function(i,e,t,n,s){s<24?ro(i,e,t,n,s):Rl(i,e,t,n,s)},Bn.exports.unmask=function(i,e){i.length<24?oo(i,e):uf(i,e)};else if(!process.env.WS_NO_BUFFER_UTIL)try{let i=de("bufferutil");Bn.exports.mask=function(e,t,n,s,r){r<48?ro(e,t,n,s,r):i.mask(e,t,n,s,r)},Bn.exports.unmask=function(e,t){e.length<32?oo(e,t):i.unmask(e,t)}}catch{}});var Nl=qe((tx,Il)=>{"use strict";var Pl=Symbol("kDone"),lo=Symbol("kRun"),co=class{constructor(e){this[Pl]=()=>{this.pending--,this[lo]()},this.concurrency=e||1/0,this.jobs=[],this.pending=0}add(e){this.jobs.push(e),this[lo]()}[lo](){if(this.pending!==this.concurrency&&this.jobs.length){let e=this.jobs.shift();this.pending++,e(this[Pl])}}};Il.exports=co});var Vn=qe((nx,Ol)=>{"use strict";var Fi=de("zlib"),uo=Oi(),mf=Nl(),{kStatusCode:Dl}=Rt(),gf=Buffer[Symbol.species],_f=Buffer.from([0,0,255,255]),As=Symbol("permessage-deflate"),Ct=Symbol("total-length"),kn=Symbol("callback"),Xt=Symbol("buffers"),zn=Symbol("error"),Ll=/^(?:[89]|1[0-5])$/,ws,ho=class{constructor(e){if(this._options=e||{},this._threshold=this._options.threshold!==void 0?this._options.threshold:1024,this._maxPayload=this._options.maxPayload|0,this._isServer=!!this._options.isServer,this._deflate=null,this._inflate=null,this.params=null,!ws){let t=this._options.concurrencyLimit!==void 0?this._options.concurrencyLimit:10;ws=new mf(t)}}static get extensionName(){return"permessage-deflate"}offer(){let e={};return this._options.serverNoContextTakeover&&(e.server_no_context_takeover=!0),this._options.clientNoContextTakeover&&(e.client_no_context_takeover=!0),this._options.serverMaxWindowBits&&(e.server_max_window_bits=this._options.serverMaxWindowBits),this._options.clientMaxWindowBits?e.client_max_window_bits=this._options.clientMaxWindowBits:this._options.clientMaxWindowBits==null&&(e.client_max_window_bits=!0),e}accept(e){return e=this.normalizeParams(e),this.params=this._isServer?this.acceptAsServer(e):this.acceptAsClient(e),this.params}cleanup(){if(this._inflate&&(this._inflate.close(),this._inflate=null),this._deflate){let e=this._deflate[kn];this._deflate.close(),this._deflate=null,e&&e(new Error("The deflate stream was closed while data was being processed"))}}acceptAsServer(e){let t=this._options,n=e.find(s=>!(t.serverNoContextTakeover===!1&&s.server_no_context_takeover||s.server_max_window_bits&&(t.serverMaxWindowBits===!1||typeof t.serverMaxWindowBits=="number"&&t.serverMaxWindowBits>s.server_max_window_bits)||typeof t.clientMaxWindowBits=="number"&&(typeof s.client_max_window_bits=="number"?t.clientMaxWindowBits>s.client_max_window_bits:!s.client_max_window_bits)));if(!n)throw new Error("None of the extension offers can be accepted");return t.serverNoContextTakeover&&(n.server_no_context_takeover=!0),t.clientNoContextTakeover&&(n.client_no_context_takeover=!0),typeof t.serverMaxWindowBits=="number"&&(n.server_max_window_bits=t.serverMaxWindowBits),typeof t.clientMaxWindowBits=="number"?n.client_max_window_bits=t.clientMaxWindowBits:(n.client_max_window_bits===!0||t.clientMaxWindowBits===!1)&&delete n.client_max_window_bits,n}acceptAsClient(e){if(e.length>1)throw new Error("Multiple extension negotiation responses");let t=e[0];if(!t.client_no_context_takeover)this._options.clientNoContextTakeover&&(t.client_no_context_takeover=!0);else if(this._options.clientNoContextTakeover===!1)throw new Error('Unexpected parameter "client_no_context_takeover"');if(this._options.serverNoContextTakeover&&!t.server_no_context_takeover)throw new Error('Missing parameter "server_no_context_takeover"');if(!t.client_max_window_bits)typeof this._options.clientMaxWindowBits=="number"&&(t.client_max_window_bits=this._options.clientMaxWindowBits);else if(this._options.clientMaxWindowBits===!1||typeof this._options.clientMaxWindowBits=="number"&&t.client_max_window_bits>this._options.clientMaxWindowBits)throw new Error('Unexpected or invalid parameter "client_max_window_bits"');if(typeof this._options.serverMaxWindowBits=="number"&&(!t.server_max_window_bits||t.server_max_window_bits>this._options.serverMaxWindowBits))throw new Error('Missing or invalid parameter "server_max_window_bits"');return t}normalizeParams(e){return e.forEach(t=>{Object.keys(t).forEach(n=>{let s=t[n];if(s.length>1)throw new Error(`Parameter "${n}" must have only a single value`);if(s=s[0],n==="client_max_window_bits"){if(s!==!0){if(!Ll.test(s))throw new TypeError(`Invalid value for parameter "${n}": ${s}`);s=+s}else if(!this._isServer)throw new TypeError(`Invalid value for parameter "${n}": ${s}`)}else if(n==="server_max_window_bits"){if(!Ll.test(s))throw new TypeError(`Invalid value for parameter "${n}": ${s}`);s=+s}else if(n==="client_no_context_takeover"||n==="server_no_context_takeover"){if(s!==!0)throw new TypeError(`Invalid value for parameter "${n}": ${s}`)}else throw new Error(`Unknown parameter "${n}"`);t[n]=s})}),e}decompress(e,t,n){ws.add(s=>{this._decompress(e,t,(r,o)=>{s(),n(r,o)})})}compress(e,t,n){ws.add(s=>{this._compress(e,t,(r,o)=>{s(),n(r,o)})})}_decompress(e,t,n){let s=this._isServer?"client":"server";if(!this._inflate){let r=`${s}_max_window_bits`,o=typeof this.params[r]!="number"?Fi.Z_DEFAULT_WINDOWBITS:this.params[r];this._inflate=Fi.createInflateRaw({...this._options.zlibInflateOptions,windowBits:o}),this._inflate[As]=this,this._inflate[Ct]=0,this._inflate[Xt]=[],this._inflate.on("error",yf),this._inflate.on("data",Ul)}this._inflate[kn]=n,this._inflate.write(e),t&&this._inflate.write(_f),this._inflate.flush(()=>{let r=this._inflate[zn];if(r){this._inflate.close(),this._inflate=null,n(r);return}let a=(t?uo.concat:uo.concatSlow)(this._inflate[Xt],this._inflate[Ct]);this._inflate._readableState.endEmitted?(this._inflate.close(),this._inflate=null):(this._inflate[Ct]=0,this._inflate[Xt]=[],t&&this.params[`${s}_no_context_takeover`]&&this._inflate.reset()),n(null,a)})}_compress(e,t,n){let s=this._isServer?"server":"client";if(!this._deflate){let r=`${s}_max_window_bits`,o=typeof this.params[r]!="number"?Fi.Z_DEFAULT_WINDOWBITS:this.params[r];this._deflate=Fi.createDeflateRaw({...this._options.zlibDeflateOptions,windowBits:o}),this._deflate[Ct]=0,this._deflate[Xt]=[],this._deflate.on("data",xf)}this._deflate[kn]=n,this._deflate.write(e),this._deflate.flush(Fi.Z_SYNC_FLUSH,()=>{if(!this._deflate)return;let r=uo.concat(this._deflate[Xt],this._deflate[Ct]);t&&(r=new gf(r.buffer,r.byteOffset,r.length-4)),this._deflate[kn]=null,this._deflate[Ct]=0,this._deflate[Xt]=[],t&&this.params[`${s}_no_context_takeover`]&&this._deflate.reset(),n(null,r)})}};Ol.exports=ho;function xf(i){this[Xt].push(i),this[Ct]+=i.length}function Ul(i){if(this[Ct]+=i.length,this[As]._maxPayload<1||this[Ct]<=this[As]._maxPayload){this[Xt].push(i);return}this[zn]=new RangeError("Max payload size exceeded"),this[zn].code="WS_ERR_UNSUPPORTED_MESSAGE_LENGTH",this[zn][Dl]=1009,this.removeListener("data",Ul),this.reset()}function yf(i){if(this[As]._inflate=null,this[zn]){this[kn](this[zn]);return}i[Dl]=1007,this[kn](i)}});var Hn=qe((ix,Rs)=>{"use strict";var{isUtf8:Fl}=de("buffer"),{hasBlob:vf}=Rt(),Sf=[0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,1,0,1,1,1,1,1,0,0,1,1,0,1,1,0,1,1,1,1,1,1,1,1,1,1,0,0,0,0,0,0,0,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,0,0,0,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,1,0,1,0,1,0];function Mf(i){return i>=1e3&&i<=1014&&i!==1004&&i!==1005&&i!==1006||i>=3e3&&i<=4999}function fo(i){let e=i.length,t=0;for(;t<e;)if((i[t]&128)===0)t++;else if((i[t]&224)===192){if(t+1===e||(i[t+1]&192)!==128||(i[t]&254)===192)return!1;t+=2}else if((i[t]&240)===224){if(t+2>=e||(i[t+1]&192)!==128||(i[t+2]&192)!==128||i[t]===224&&(i[t+1]&224)===128||i[t]===237&&(i[t+1]&224)===160)return!1;t+=3}else if((i[t]&248)===240){if(t+3>=e||(i[t+1]&192)!==128||(i[t+2]&192)!==128||(i[t+3]&192)!==128||i[t]===240&&(i[t+1]&240)===128||i[t]===244&&i[t+1]>143||i[t]>244)return!1;t+=4}else return!1;return!0}function bf(i){return vf&&typeof i=="object"&&typeof i.arrayBuffer=="function"&&typeof i.type=="string"&&typeof i.stream=="function"&&(i[Symbol.toStringTag]==="Blob"||i[Symbol.toStringTag]==="File")}Rs.exports={isBlob:bf,isValidStatusCode:Mf,isValidUTF8:fo,tokenChars:Sf};if(Fl)Rs.exports.isValidUTF8=function(i){return i.length<24?fo(i):Fl(i)};else if(!process.env.WS_NO_UTF_8_VALIDATE)try{let i=de("utf-8-validate");Rs.exports.isValidUTF8=function(e){return e.length<32?fo(e):i(e)}}catch{}});var _o=qe((sx,Wl)=>{"use strict";var{Writable:Tf}=de("stream"),Bl=Vn(),{BINARY_TYPES:Ef,EMPTY_BUFFER:kl,kStatusCode:wf,kWebSocket:Af}=Rt(),{concat:po,toArrayBuffer:Rf,unmask:Cf}=Oi(),{isValidStatusCode:Pf,isValidUTF8:zl}=Hn(),Bi=Buffer[Symbol.species],Qe=0,Vl=1,Hl=2,Gl=3,Gn=4,mo=5,Cs=6,go=class extends Tf{constructor(e={}){super(),this._allowSynchronousEvents=e.allowSynchronousEvents!==void 0?e.allowSynchronousEvents:!0,this._binaryType=e.binaryType||Ef[0],this._extensions=e.extensions||{},this._isServer=!!e.isServer,this._maxBufferedChunks=e.maxBufferedChunks|0,this._maxFragments=e.maxFragments|0,this._maxPayload=e.maxPayload|0,this._skipUTF8Validation=!!e.skipUTF8Validation,this[Af]=void 0,this._bufferedBytes=0,this._buffers=[],this._compressed=!1,this._payloadLength=0,this._mask=void 0,this._fragmented=0,this._masked=!1,this._fin=!1,this._opcode=0,this._totalPayloadLength=0,this._messageLength=0,this._numFragments=0,this._fragments=[],this._errored=!1,this._loop=!1,this._state=Qe}_write(e,t,n){if(this._errored||this._opcode===8&&this._state===Qe){n();return}if(this._maxBufferedChunks>0&&this._buffers.length>=this._maxBufferedChunks){n(this.createError(RangeError,"Too many buffered chunks",!1,1008,"WS_ERR_TOO_MANY_BUFFERED_PARTS"));return}this._bufferedBytes+=e.length,this._buffers.push(e),this.startLoop(n)}consume(e){if(this._bufferedBytes-=e,e===this._buffers[0].length){let n=this._buffers.shift();if(!this._fin&&!this._compressed&&this._state===Gn&&n.length!==n.buffer.byteLength){let s=Buffer.allocUnsafeSlow(e);return s.set(n),s}return n}if(e<this._buffers[0].length){let n=this._buffers[0];if(this._buffers[0]=new Bi(n.buffer,n.byteOffset+e,n.length-e),!this._fin&&!this._compressed&&this._state===Gn){let s=Buffer.allocUnsafeSlow(e);return s.set(new Uint8Array(n.buffer,n.byteOffset,e)),s}return new Bi(n.buffer,n.byteOffset,e)}let t;!this._fin&&!this._compressed&&this._state===Gn?t=Buffer.allocUnsafeSlow(e):t=Buffer.allocUnsafe(e);do{let n=this._buffers[0],s=t.length-e;e>=n.length?t.set(this._buffers.shift(),s):(t.set(new Uint8Array(n.buffer,n.byteOffset,e),s),this._buffers[0]=new Bi(n.buffer,n.byteOffset+e,n.length-e)),e-=n.length}while(e>0);return t}startLoop(e){this._loop=!0;do switch(this._state){case Qe:this.getInfo(e);break;case Vl:this.getPayloadLength16(e);break;case Hl:this.getPayloadLength64(e);break;case Gl:this.getMask();break;case Gn:this.getData(e);break;case mo:case Cs:this._loop=!1;return}while(this._loop);this._errored||e()}getInfo(e){if(this._bufferedBytes<2){this._loop=!1;return}let t=this._buffers[0];if(t.length>2?(this._bufferedBytes-=2,this._buffers[0]=new Bi(t.buffer,t.byteOffset+2,t.length-2)):t=this.consume(2),(t[0]&48)!==0){let s=this.createError(RangeError,"RSV2 and RSV3 must be clear",!0,1002,"WS_ERR_UNEXPECTED_RSV_2_3");e(s);return}let n=(t[0]&64)===64;if(n&&!this._extensions[Bl.extensionName]){let s=this.createError(RangeError,"RSV1 must be clear",!0,1002,"WS_ERR_UNEXPECTED_RSV_1");e(s);return}if(this._fin=(t[0]&128)===128,this._opcode=t[0]&15,this._payloadLength=t[1]&127,this._opcode===0){if(n){let s=this.createError(RangeError,"RSV1 must be clear",!0,1002,"WS_ERR_UNEXPECTED_RSV_1");e(s);return}if(!this._fragmented){let s=this.createError(RangeError,"invalid opcode 0",!0,1002,"WS_ERR_INVALID_OPCODE");e(s);return}this._opcode=this._fragmented}else if(this._opcode===1||this._opcode===2){if(this._fragmented){let s=this.createError(RangeError,`invalid opcode ${this._opcode}`,!0,1002,"WS_ERR_INVALID_OPCODE");e(s);return}this._compressed=n}else if(this._opcode>7&&this._opcode<11){if(!this._fin){let s=this.createError(RangeError,"FIN must be set",!0,1002,"WS_ERR_EXPECTED_FIN");e(s);return}if(n){let s=this.createError(RangeError,"RSV1 must be clear",!0,1002,"WS_ERR_UNEXPECTED_RSV_1");e(s);return}if(this._payloadLength>125||this._opcode===8&&this._payloadLength===1){let s=this.createError(RangeError,`invalid payload length ${this._payloadLength}`,!0,1002,"WS_ERR_INVALID_CONTROL_PAYLOAD_LENGTH");e(s);return}}else{let s=this.createError(RangeError,`invalid opcode ${this._opcode}`,!0,1002,"WS_ERR_INVALID_OPCODE");e(s);return}if(!this._fin&&!this._fragmented&&(this._fragmented=this._opcode),this._masked=(t[1]&128)===128,this._isServer){if(!this._masked){let s=this.createError(RangeError,"MASK must be set",!0,1002,"WS_ERR_EXPECTED_MASK");e(s);return}}else if(this._masked){let s=this.createError(RangeError,"MASK must be clear",!0,1002,"WS_ERR_UNEXPECTED_MASK");e(s);return}this._payloadLength===126?this._state=Vl:this._payloadLength===127?this._state=Hl:this.haveLength(e)}getPayloadLength16(e){if(this._bufferedBytes<2){this._loop=!1;return}this._payloadLength=this.consume(2).readUInt16BE(0),this.haveLength(e)}getPayloadLength64(e){if(this._bufferedBytes<8){this._loop=!1;return}let t=this.consume(8),n=t.readUInt32BE(0);if(n>Math.pow(2,21)-1){let s=this.createError(RangeError,"Unsupported WebSocket frame: payload length > 2^53 - 1",!1,1009,"WS_ERR_UNSUPPORTED_DATA_PAYLOAD_LENGTH");e(s);return}this._payloadLength=n*Math.pow(2,32)+t.readUInt32BE(4),this.haveLength(e)}haveLength(e){if(this._payloadLength&&this._opcode<8&&(this._totalPayloadLength+=this._payloadLength,this._totalPayloadLength>this._maxPayload&&this._maxPayload>0)){let t=this.createError(RangeError,"Max payload size exceeded",!1,1009,"WS_ERR_UNSUPPORTED_MESSAGE_LENGTH");e(t);return}this._masked?this._state=Gl:this._state=Gn}getMask(){if(this._bufferedBytes<4){this._loop=!1;return}this._mask=this.consume(4),this._state=Gn}getData(e){let t=kl;if(this._payloadLength){if(this._bufferedBytes<this._payloadLength){this._loop=!1;return}t=this.consume(this._payloadLength),this._masked&&(this._mask[0]|this._mask[1]|this._mask[2]|this._mask[3])!==0&&Cf(t,this._mask)}if(this._mask=void 0,this._opcode>7){this.controlMessage(t,e);return}if(this._maxFragments>0&&++this._numFragments>this._maxFragments){let n=this.createError(RangeError,"Too many message fragments",!1,1008,"WS_ERR_TOO_MANY_BUFFERED_PARTS");e(n);return}if(this._compressed){this._state=mo,this.decompress(t,e);return}t.length&&(this._messageLength=this._totalPayloadLength,this._fragments.push(t)),this.dataMessage(e)}decompress(e,t){this._extensions[Bl.extensionName].decompress(e,this._fin,(s,r)=>{if(s)return t(s);if(r.length){if(this._messageLength+=r.length,this._messageLength>this._maxPayload&&this._maxPayload>0){let o=this.createError(RangeError,"Max payload size exceeded",!1,1009,"WS_ERR_UNSUPPORTED_MESSAGE_LENGTH");t(o);return}this._fragments.push(r)}this.dataMessage(t),this._state===Qe&&this.startLoop(t)})}dataMessage(e){if(!this._fin){this._state=Qe;return}let t=this._messageLength,n=this._fragments;if(this._totalPayloadLength=0,this._messageLength=0,this._fragmented=0,this._numFragments=0,this._fragments=[],this._opcode===2){let s;this._binaryType==="nodebuffer"?s=po(n,t):this._binaryType==="arraybuffer"?s=Rf(po(n,t)):this._binaryType==="blob"?s=new Blob(n):s=n,this._allowSynchronousEvents?(this.emit("message",s,!0),this._state=Qe):(this._state=Cs,setImmediate(()=>{this.emit("message",s,!0),this._state=Qe,this.startLoop(e)}))}else{let s=po(n,t);if(!this._skipUTF8Validation&&!zl(s)){let r=this.createError(Error,"invalid UTF-8 sequence",!0,1007,"WS_ERR_INVALID_UTF8");e(r);return}this._state===mo||this._allowSynchronousEvents?(this.emit("message",s,!1),this._state=Qe):(this._state=Cs,setImmediate(()=>{this.emit("message",s,!1),this._state=Qe,this.startLoop(e)}))}}controlMessage(e,t){if(this._opcode===8){if(e.length===0)this._loop=!1,this.emit("conclude",1005,kl),this.end();else{let n=e.readUInt16BE(0);if(!Pf(n)){let r=this.createError(RangeError,`invalid status code ${n}`,!0,1002,"WS_ERR_INVALID_CLOSE_CODE");t(r);return}let s=new Bi(e.buffer,e.byteOffset+2,e.length-2);if(!this._skipUTF8Validation&&!zl(s)){let r=this.createError(Error,"invalid UTF-8 sequence",!0,1007,"WS_ERR_INVALID_UTF8");t(r);return}this._loop=!1,this.emit("conclude",n,s),this.end()}this._state=Qe;return}this._allowSynchronousEvents?(this.emit(this._opcode===9?"ping":"pong",e),this._state=Qe):(this._state=Cs,setImmediate(()=>{this.emit(this._opcode===9?"ping":"pong",e),this._state=Qe,this.startLoop(t)}))}createError(e,t,n,s,r){this._loop=!1,this._errored=!0;let o=new e(n?`Invalid WebSocket frame: ${t}`:t);return Error.captureStackTrace(o,this.createError),o.code=r,o[wf]=s,o}};Wl.exports=go});var vo=qe((ox,Yl)=>{"use strict";var{Duplex:rx}=de("stream"),{randomFillSync:If}=de("crypto"),{types:{isUint8Array:Nf}}=de("util"),Xl=Vn(),{EMPTY_BUFFER:Lf,kWebSocket:Df,NOOP:Uf}=Rt(),{isBlob:Wn,isValidStatusCode:Of}=Hn(),{mask:ql,toBuffer:pn}=Oi(),et=Symbol("kByteLength"),Ff=Buffer.alloc(4),Ps=8*1024,mn,Xn=Ps,ct=0,Bf=1,kf=2,xo=class i{constructor(e,t,n){this._extensions=t||{},n&&(this._generateMask=n,this._maskBuffer=Buffer.alloc(4)),this._socket=e,this._firstFragment=!0,this._compress=!1,this._bufferedBytes=0,this._queue=[],this._state=ct,this.onerror=Uf,this[Df]=void 0}static frame(e,t){let n,s=!1,r=2,o=!1;t.mask&&(n=t.maskBuffer||Ff,t.generateMask?t.generateMask(n):(Xn===Ps&&(mn===void 0&&(mn=Buffer.alloc(Ps)),If(mn,0,Ps),Xn=0),n[0]=mn[Xn++],n[1]=mn[Xn++],n[2]=mn[Xn++],n[3]=mn[Xn++]),o=(n[0]|n[1]|n[2]|n[3])===0,r=6);let a;typeof e=="string"?(!t.mask||o)&&t[et]!==void 0?a=t[et]:(e=Buffer.from(e),a=e.length):(a=e.length,s=t.mask&&t.readOnly&&!o);let l=a;a>=65536?(r+=8,l=127):a>125&&(r+=2,l=126);let c=Buffer.allocUnsafe(s?a+r:r);return c[0]=t.fin?t.opcode|128:t.opcode,t.rsv1&&(c[0]|=64),c[1]=l,l===126?c.writeUInt16BE(a,2):l===127&&(c[2]=c[3]=0,c.writeUIntBE(a,4,6)),t.mask?(c[1]|=128,c[r-4]=n[0],c[r-3]=n[1],c[r-2]=n[2],c[r-1]=n[3],a?o?[c,e]:s?(ql(e,n,c,r,a),[c]):(ql(e,n,e,0,a),[c,e]):[c]):a?[c,e]:[c]}close(e,t,n,s){let r;if(e===void 0)r=Lf;else{if(typeof e!="number"||!Of(e))throw new TypeError("First argument must be a valid error code number");if(t===void 0||!t.length)r=Buffer.allocUnsafe(2),r.writeUInt16BE(e,0);else{let a=Buffer.byteLength(t);if(a>123)throw new RangeError("The message must not be greater than 123 bytes");if(r=Buffer.allocUnsafe(2+a),r.writeUInt16BE(e,0),typeof t=="string")r.write(t,2);else if(Nf(t))r.set(t,2);else throw new TypeError("Second argument must be a string or a Uint8Array")}}let o={[et]:r.length,fin:!0,generateMask:this._generateMask,mask:n,maskBuffer:this._maskBuffer,opcode:8,readOnly:!1,rsv1:!1};this._state!==ct?this.enqueue([this.dispatch,r,!1,o,s]):this.sendFrame(i.frame(r,o),s)}ping(e,t,n){let s,r;if(typeof e=="string"?(s=Buffer.byteLength(e),r=!1):Wn(e)?(s=e.size,r=!1):(e=pn(e),s=e.length,r=pn.readOnly),s>125)throw new RangeError("The data size must not be greater than 125 bytes");let o={[et]:s,fin:!0,generateMask:this._generateMask,mask:t,maskBuffer:this._maskBuffer,opcode:9,readOnly:r,rsv1:!1};Wn(e)?this._state!==ct?this.enqueue([this.getBlobData,e,!1,o,n]):this.getBlobData(e,!1,o,n):this._state!==ct?this.enqueue([this.dispatch,e,!1,o,n]):this.sendFrame(i.frame(e,o),n)}pong(e,t,n){let s,r;if(typeof e=="string"?(s=Buffer.byteLength(e),r=!1):Wn(e)?(s=e.size,r=!1):(e=pn(e),s=e.length,r=pn.readOnly),s>125)throw new RangeError("The data size must not be greater than 125 bytes");let o={[et]:s,fin:!0,generateMask:this._generateMask,mask:t,maskBuffer:this._maskBuffer,opcode:10,readOnly:r,rsv1:!1};Wn(e)?this._state!==ct?this.enqueue([this.getBlobData,e,!1,o,n]):this.getBlobData(e,!1,o,n):this._state!==ct?this.enqueue([this.dispatch,e,!1,o,n]):this.sendFrame(i.frame(e,o),n)}send(e,t,n){let s=this._extensions[Xl.extensionName],r=t.binary?2:1,o=t.compress,a,l;typeof e=="string"?(a=Buffer.byteLength(e),l=!1):Wn(e)?(a=e.size,l=!1):(e=pn(e),a=e.length,l=pn.readOnly),this._firstFragment?(this._firstFragment=!1,o&&s&&s.params[s._isServer?"server_no_context_takeover":"client_no_context_takeover"]&&(o=a>=s._threshold),this._compress=o):(o=!1,r=0),t.fin&&(this._firstFragment=!0);let c={[et]:a,fin:t.fin,generateMask:this._generateMask,mask:t.mask,maskBuffer:this._maskBuffer,opcode:r,readOnly:l,rsv1:o};Wn(e)?this._state!==ct?this.enqueue([this.getBlobData,e,this._compress,c,n]):this.getBlobData(e,this._compress,c,n):this._state!==ct?this.enqueue([this.dispatch,e,this._compress,c,n]):this.dispatch(e,this._compress,c,n)}getBlobData(e,t,n,s){this._bufferedBytes+=n[et],this._state=kf,e.arrayBuffer().then(r=>{if(this._socket.destroyed){let a=new Error("The socket was closed while the blob was being read");process.nextTick(yo,this,a,s);return}this._bufferedBytes-=n[et];let o=pn(r);t?this.dispatch(o,t,n,s):(this._state=ct,this.sendFrame(i.frame(o,n),s),this.dequeue())}).catch(r=>{process.nextTick(zf,this,r,s)})}dispatch(e,t,n,s){if(!t){this.sendFrame(i.frame(e,n),s);return}let r=this._extensions[Xl.extensionName];this._bufferedBytes+=n[et],this._state=Bf,r.compress(e,n.fin,(o,a)=>{if(this._socket.destroyed){let l=new Error("The socket was closed while data was being compressed");yo(this,l,s);return}this._bufferedBytes-=n[et],this._state=ct,n.readOnly=!1,this.sendFrame(i.frame(a,n),s),this.dequeue()})}dequeue(){for(;this._state===ct&&this._queue.length;){let e=this._queue.shift();this._bufferedBytes-=e[3][et],Reflect.apply(e[0],this,e.slice(1))}}enqueue(e){this._bufferedBytes+=e[3][et],this._queue.push(e)}sendFrame(e,t){e.length===2?(this._socket.cork(),this._socket.write(e[0]),this._socket.write(e[1],t),this._socket.uncork()):this._socket.write(e[0],t)}};Yl.exports=xo;function yo(i,e,t){typeof t=="function"&&t(e);for(let n=0;n<i._queue.length;n++){let s=i._queue[n],r=s[s.length-1];typeof r=="function"&&r(e)}}function zf(i,e,t){yo(i,e,t),i.onerror(e)}});var nc=qe((ax,tc)=>{"use strict";var{kForOnEventAttribute:ki,kListener:So}=Rt(),Zl=Symbol("kCode"),$l=Symbol("kData"),Jl=Symbol("kError"),Kl=Symbol("kMessage"),jl=Symbol("kReason"),qn=Symbol("kTarget"),Ql=Symbol("kType"),ec=Symbol("kWasClean"),Pt=class{constructor(e){this[qn]=null,this[Ql]=e}get target(){return this[qn]}get type(){return this[Ql]}};Object.defineProperty(Pt.prototype,"target",{enumerable:!0});Object.defineProperty(Pt.prototype,"type",{enumerable:!0});var gn=class extends Pt{constructor(e,t={}){super(e),this[Zl]=t.code===void 0?0:t.code,this[jl]=t.reason===void 0?"":t.reason,this[ec]=t.wasClean===void 0?!1:t.wasClean}get code(){return this[Zl]}get reason(){return this[jl]}get wasClean(){return this[ec]}};Object.defineProperty(gn.prototype,"code",{enumerable:!0});Object.defineProperty(gn.prototype,"reason",{enumerable:!0});Object.defineProperty(gn.prototype,"wasClean",{enumerable:!0});var Yn=class extends Pt{constructor(e,t={}){super(e),this[Jl]=t.error===void 0?null:t.error,this[Kl]=t.message===void 0?"":t.message}get error(){return this[Jl]}get message(){return this[Kl]}};Object.defineProperty(Yn.prototype,"error",{enumerable:!0});Object.defineProperty(Yn.prototype,"message",{enumerable:!0});var zi=class extends Pt{constructor(e,t={}){super(e),this[$l]=t.data===void 0?null:t.data}get data(){return this[$l]}};Object.defineProperty(zi.prototype,"data",{enumerable:!0});var Vf={addEventListener(i,e,t={}){for(let s of this.listeners(i))if(!t[ki]&&s[So]===e&&!s[ki])return;let n;if(i==="message")n=function(r,o){let a=new zi("message",{data:o?r:r.toString()});a[qn]=this,Is(e,this,a)};else if(i==="close")n=function(r,o){let a=new gn("close",{code:r,reason:o.toString(),wasClean:this._closeFrameReceived&&this._closeFrameSent});a[qn]=this,Is(e,this,a)};else if(i==="error")n=function(r){let o=new Yn("error",{error:r,message:r.message});o[qn]=this,Is(e,this,o)};else if(i==="open")n=function(){let r=new Pt("open");r[qn]=this,Is(e,this,r)};else return;n[ki]=!!t[ki],n[So]=e,t.once?this.once(i,n):this.on(i,n)},removeEventListener(i,e){for(let t of this.listeners(i))if(t[So]===e&&!t[ki]){this.removeListener(i,t);break}}};tc.exports={CloseEvent:gn,ErrorEvent:Yn,Event:Pt,EventTarget:Vf,MessageEvent:zi};function Is(i,e,t){typeof i=="object"&&i.handleEvent?i.handleEvent.call(i,t):i.call(e,t)}});var Ns=qe((lx,ic)=>{"use strict";var{tokenChars:Vi}=Hn();function bt(i,e,t){i[e]===void 0?i[e]=[t]:i[e].push(t)}function Hf(i){let e=Object.create(null),t=Object.create(null),n=!1,s=!1,r=!1,o,a,l=-1,c=-1,u=-1,f=0;for(;f<i.length;f++)if(c=i.charCodeAt(f),o===void 0)if(u===-1&&Vi[c]===1)l===-1&&(l=f);else if(f!==0&&(c===32||c===9))u===-1&&l!==-1&&(u=f);else if(c===59||c===44){if(l===-1)throw new SyntaxError(`Unexpected character at index ${f}`);u===-1&&(u=f);let d=i.slice(l,u);c===44?(bt(e,d,t),t=Object.create(null)):o=d,l=u=-1}else throw new SyntaxError(`Unexpected character at index ${f}`);else if(a===void 0)if(u===-1&&Vi[c]===1)l===-1&&(l=f);else if(c===32||c===9)u===-1&&l!==-1&&(u=f);else if(c===59||c===44){if(l===-1)throw new SyntaxError(`Unexpected character at index ${f}`);u===-1&&(u=f),bt(t,i.slice(l,u),!0),c===44&&(bt(e,o,t),t=Object.create(null),o=void 0),l=u=-1}else if(c===61&&l!==-1&&u===-1)a=i.slice(l,f),l=u=-1;else throw new SyntaxError(`Unexpected character at index ${f}`);else if(s){if(Vi[c]!==1)throw new SyntaxError(`Unexpected character at index ${f}`);l===-1?l=f:n||(n=!0),s=!1}else if(r)if(Vi[c]===1)l===-1&&(l=f);else if(c===34&&l!==-1)r=!1,u=f;else if(c===92)s=!0;else throw new SyntaxError(`Unexpected character at index ${f}`);else if(c===34&&i.charCodeAt(f-1)===61)r=!0;else if(u===-1&&Vi[c]===1)l===-1&&(l=f);else if(l!==-1&&(c===32||c===9))u===-1&&(u=f);else if(c===59||c===44){if(l===-1)throw new SyntaxError(`Unexpected character at index ${f}`);u===-1&&(u=f);let d=i.slice(l,u);n&&(d=d.replace(/\\/g,""),n=!1),bt(t,a,d),c===44&&(bt(e,o,t),t=Object.create(null),o=void 0),a=void 0,l=u=-1}else throw new SyntaxError(`Unexpected character at index ${f}`);if(l===-1||r||c===32||c===9)throw new SyntaxError("Unexpected end of input");u===-1&&(u=f);let h=i.slice(l,u);return o===void 0?bt(e,h,t):(a===void 0?bt(t,h,!0):n?bt(t,a,h.replace(/\\/g,"")):bt(t,a,h),bt(e,o,t)),e}function Gf(i){return Object.keys(i).map(e=>{let t=i[e];return Array.isArray(t)||(t=[t]),t.map(n=>[e].concat(Object.keys(n).map(s=>{let r=n[s];return Array.isArray(r)||(r=[r]),r.map(o=>o===!0?s:`${s}=${o}`).join("; ")})).join("; ")).join(", ")}).join(", ")}ic.exports={format:Gf,parse:Hf}});var Us=qe((hx,pc)=>{"use strict";var Wf=de("events"),Xf=de("https"),qf=de("http"),ac=de("net"),sc=de("querystring"),Yf=de("tls"),{randomBytes:Zf,createHash:$f}=de("crypto"),{Duplex:cx,Readable:ux}=de("stream"),{URL:Ls}=de("url"),qt=Vn(),Jf=_o(),Kf=vo(),{isBlob:jf}=Hn(),{BINARY_TYPES:rc,CLOSE_TIMEOUT:Qf,EMPTY_BUFFER:Hi,GUID:ed,kForOnEventAttribute:Mo,kListener:td,kStatusCode:nd,kWebSocket:Te,NOOP:id}=Rt(),{EventTarget:{addEventListener:sd,removeEventListener:rd}}=nc(),{format:od,parse:ad}=Ns(),{toBuffer:ld}=Oi(),Gi=Symbol("kAborted"),bo=[8,13],It=["CONNECTING","OPEN","CLOSING","CLOSED"],cd=/^[!#$%&'*+\-.0-9A-Z^_`|a-z~]+$/,ce=class i extends Wf{constructor(e,t,n){super(),this._binaryType=rc[0],this._closeCode=1006,this._closeFrameReceived=!1,this._closeFrameSent=!1,this._closeMessage=Hi,this._closeTimer=null,this._errorEmitted=!1,this._extensions={},this._paused=!1,this._protocol="",this._readyState=i.CONNECTING,this._receiver=null,this._sender=null,this._socket=null,e!==null?(this._bufferedAmount=0,this._isServer=!1,this._redirects=0,t===void 0?!n||n.protocols===void 0?t=[]:Array.isArray(n.protocols)?t=n.protocols:t=[n.protocols]:Array.isArray(t)||(typeof t=="object"&&t!==null?(n=t,n.protocols===void 0?t=[]:Array.isArray(n.protocols)?t=n.protocols:t=[n.protocols]):t=[t]),n=lc(this,e,t,n)):this._isServer=!0,n.autoPong&&(this._autoPong=!0,this._autoPongComplete=()=>_d(this),this._pendingAutoPongs=0,this._maxPendingAutoPongs=n.maxPendingAutoPongs|0),this._closeTimeout=n.closeTimeout}get binaryType(){return this._binaryType}set binaryType(e){rc.includes(e)&&(this._binaryType=e,this._receiver&&(this._receiver._binaryType=e))}get bufferedAmount(){return this._socket?this._socket._writableState.length+this._sender._bufferedBytes:this._bufferedAmount}get extensions(){return Object.keys(this._extensions).join()}get isPaused(){return this._paused}get onclose(){return null}get onerror(){return null}get onopen(){return null}get onmessage(){return null}get protocol(){return this._protocol}get readyState(){return this._readyState}get url(){return this._url}setSocket(e,t,n){let s=new Jf({allowSynchronousEvents:n.allowSynchronousEvents,binaryType:this.binaryType,extensions:this._extensions,isServer:this._isServer,maxBufferedChunks:n.maxBufferedChunks,maxFragments:n.maxFragments,maxPayload:n.maxPayload,skipUTF8Validation:n.skipUTF8Validation}),r=new Kf(e,this._extensions,n.generateMask);this._receiver=s,this._sender=r,this._socket=e,s[Te]=this,r[Te]=this,e[Te]=this,s.on("conclude",fd),s.on("drain",dd),s.on("error",pd),s.on("message",md),s.on("ping",gd),s.on("pong",xd),r.onerror=yd,e.setTimeout&&e.setTimeout(0),e.setNoDelay&&e.setNoDelay(),t.length>0&&e.unshift(t),e.on("close",hc),e.on("data",Ds),e.on("end",fc),e.on("error",dc),this._readyState=i.OPEN,this.emit("open")}emitClose(){if(!this._socket){this._readyState=i.CLOSED,this.emit("close",this._closeCode,this._closeMessage);return}this._extensions[qt.extensionName]&&this._extensions[qt.extensionName].cleanup(),this._receiver.removeAllListeners(),this._readyState=i.CLOSED,this.emit("close",this._closeCode,this._closeMessage)}close(e,t){if(this.readyState!==i.CLOSED){if(this.readyState===i.CONNECTING){Xe(this,this._req,"WebSocket was closed before the connection was established");return}if(this.readyState===i.CLOSING){this._closeFrameSent&&(this._closeFrameReceived||this._receiver._writableState.errorEmitted)&&this._socket.end();return}this._sender.close(e,t,!this._isServer,n=>{n||(this._closeFrameSent=!0,(this._closeFrameReceived||this._receiver._writableState.errorEmitted)&&this._socket.end())}),this._readyState=i.CLOSING,uc(this)}}pause(){this.readyState===i.CONNECTING||this.readyState===i.CLOSED||(this._paused=!0,this._socket.pause())}ping(e,t,n){if(this.readyState===i.CONNECTING)throw new Error("WebSocket is not open: readyState 0 (CONNECTING)");if(typeof e=="function"?(n=e,e=t=void 0):typeof t=="function"&&(n=t,t=void 0),typeof e=="number"&&(e=e.toString()),this.readyState!==i.OPEN){To(this,e,n);return}t===void 0&&(t=!this._isServer),this._sender.ping(e||Hi,t,n)}pong(e,t,n){if(this.readyState===i.CONNECTING)throw new Error("WebSocket is not open: readyState 0 (CONNECTING)");if(typeof e=="function"?(n=e,e=t=void 0):typeof t=="function"&&(n=t,t=void 0),typeof e=="number"&&(e=e.toString()),this.readyState!==i.OPEN){To(this,e,n);return}t===void 0&&(t=!this._isServer),this._sender.pong(e||Hi,t,n)}resume(){this.readyState===i.CONNECTING||this.readyState===i.CLOSED||(this._paused=!1,this._receiver._writableState.needDrain||this._socket.resume())}send(e,t,n){if(this.readyState===i.CONNECTING)throw new Error("WebSocket is not open: readyState 0 (CONNECTING)");if(typeof t=="function"&&(n=t,t={}),typeof e=="number"&&(e=e.toString()),this.readyState!==i.OPEN){To(this,e,n);return}let s={binary:typeof e!="string",mask:!this._isServer,compress:!0,fin:!0,...t};this._extensions[qt.extensionName]||(s.compress=!1),this._sender.send(e||Hi,s,n)}terminate(){if(this.readyState!==i.CLOSED){if(this.readyState===i.CONNECTING){Xe(this,this._req,"WebSocket was closed before the connection was established");return}this._socket&&(this._readyState=i.CLOSING,this._socket.destroy())}}};Object.defineProperty(ce,"CONNECTING",{enumerable:!0,value:It.indexOf("CONNECTING")});Object.defineProperty(ce.prototype,"CONNECTING",{enumerable:!0,value:It.indexOf("CONNECTING")});Object.defineProperty(ce,"OPEN",{enumerable:!0,value:It.indexOf("OPEN")});Object.defineProperty(ce.prototype,"OPEN",{enumerable:!0,value:It.indexOf("OPEN")});Object.defineProperty(ce,"CLOSING",{enumerable:!0,value:It.indexOf("CLOSING")});Object.defineProperty(ce.prototype,"CLOSING",{enumerable:!0,value:It.indexOf("CLOSING")});Object.defineProperty(ce,"CLOSED",{enumerable:!0,value:It.indexOf("CLOSED")});Object.defineProperty(ce.prototype,"CLOSED",{enumerable:!0,value:It.indexOf("CLOSED")});["binaryType","bufferedAmount","extensions","isPaused","protocol","readyState","url"].forEach(i=>{Object.defineProperty(ce.prototype,i,{enumerable:!0})});["open","error","close","message"].forEach(i=>{Object.defineProperty(ce.prototype,`on${i}`,{enumerable:!0,get(){for(let e of this.listeners(i))if(e[Mo])return e[td];return null},set(e){for(let t of this.listeners(i))if(t[Mo]){this.removeListener(i,t);break}typeof e=="function"&&this.addEventListener(i,e,{[Mo]:!0})}})});ce.prototype.addEventListener=sd;ce.prototype.removeEventListener=rd;pc.exports=ce;function lc(i,e,t,n){let s={allowSynchronousEvents:!0,autoPong:!0,closeTimeout:Qf,protocolVersion:bo[1],maxBufferedChunks:262144,maxFragments:16384,maxPayload:104857600,maxPendingAutoPongs:60,skipUTF8Validation:!1,perMessageDeflate:!0,followRedirects:!1,maxRedirects:10,...n,socketPath:void 0,hostname:void 0,protocol:void 0,protocols:void 0,timeout:void 0,method:"GET",host:void 0,path:void 0,port:void 0};if(!bo.includes(s.protocolVersion))throw new RangeError(`Unsupported protocol version: ${s.protocolVersion} (supported versions: ${bo.join(", ")})`);let r;if(e instanceof Ls)r=e;else try{r=new Ls(e)}catch{throw new SyntaxError(`Invalid URL: ${e}`)}(r.protocol==="http:"||r.protocol==="https:")&&(r=new Ls(r),r.protocol=r.protocol==="http:"?"ws:":"wss:"),i._url=r.href;let o=r.protocol==="wss:",a=r.protocol==="ws+unix:",l;if(r.protocol!=="ws:"&&!o&&!a?l=`The URL's protocol must be one of "ws:", "wss:", "http:", "https:", or "ws+unix:"`:a&&!r.pathname?l="The URL's pathname is empty":r.hash&&(l="The URL contains a fragment identifier"),l){let g=new SyntaxError(l);if(i._redirects===0)throw g;Wi(i,g);return}let c=o?443:80,u=Zf(16).toString("base64"),f=o?Xf.request:qf.request,h=new Set,d;if(s.createConnection=s.createConnection||(o?hd:ud),s.defaultPort=s.defaultPort||c,s.port=r.port||c,s.host=r.hostname.startsWith("[")?r.hostname.slice(1,-1):r.hostname,s.headers={...s.headers,"Sec-WebSocket-Version":s.protocolVersion,"Sec-WebSocket-Key":u,Connection:"Upgrade",Upgrade:"websocket"},s.path=r.pathname+r.search,s.timeout=s.handshakeTimeout,s.perMessageDeflate&&(d=new qt({...s.perMessageDeflate,isServer:!1,maxPayload:s.maxPayload}),s.headers["Sec-WebSocket-Extensions"]=od({[qt.extensionName]:d.offer()})),t.length){for(let g of t){if(typeof g!="string"||!cd.test(g)||h.has(g))throw new SyntaxError("An invalid or duplicated subprotocol was specified");h.add(g)}s.headers["Sec-WebSocket-Protocol"]=t.join(",")}if(s.origin&&(s.protocolVersion<13?s.headers["Sec-WebSocket-Origin"]=s.origin:s.headers.Origin=s.origin),r.username||r.password){let g=sc.unescape(r.username),m=sc.unescape(r.password);s.auth=`${g}:${m}`}if(a){let g=s.path.indexOf(":");g===-1?(s.socketPath=s.path,s.path=""):(s.socketPath=s.path.slice(0,g),s.path=s.path.slice(g+1))}let p;if(s.followRedirects){if(i._redirects===0){i._originalIpc=a,i._originalSecure=o,i._originalHostOrSocketPath=a?s.socketPath:r.host;let g=n&&n.headers;if(n={...n,headers:{}},g)for(let[m,_]of Object.entries(g))n.headers[m.toLowerCase()]=_}else if(i.listenerCount("redirect")===0){let g=a?i._originalIpc?s.socketPath===i._originalHostOrSocketPath:!1:i._originalIpc?!1:r.host===i._originalHostOrSocketPath;(!g||i._originalSecure&&!o)&&(delete s.headers.authorization,delete s.headers.cookie,g||delete s.headers.host,s.auth=void 0)}s.auth&&!n.headers.authorization&&(n.headers.authorization="Basic "+Buffer.from(s.auth).toString("base64"));try{p=i._req=f(s)}catch(g){if(i._redirects===0)throw g;Wi(i,g);return}i._redirects&&i.emit("redirect",i.url,p)}else p=i._req=f(s);return s.timeout&&p.on("timeout",()=>{Xe(i,p,"Opening handshake has timed out")}),p.on("error",g=>{p===null||p[Gi]||(p=i._req=null,Wi(i,g))}),p.on("information",g=>{p[Gi]||Xe(i,p,`Unexpected server response: ${g.statusCode}`)}),p.on("response",g=>{if(p[Gi])return;let m=g.headers.location,_=g.statusCode;if(m&&s.followRedirects&&_>=300&&_<400){if(++i._redirects>s.maxRedirects){Xe(i,p,"Maximum redirects exceeded");return}p.abort();let x;try{x=new Ls(m,e)}catch{let y=new SyntaxError(`Invalid URL: ${m}`);Wi(i,y);return}lc(i,x,t,n)}else i.emit("unexpected-response",p,g)||Xe(i,p,`Unexpected server response: ${g.statusCode}`)}),p.on("upgrade",(g,m,_)=>{if(p[Gi]||(i.emit("upgrade",g),i.readyState!==ce.CONNECTING))return;p=i._req=null;let x=g.headers.upgrade;if(x===void 0||x.toLowerCase()!=="websocket"){Xe(i,m,"Invalid Upgrade header");return}let v=$f("sha1").update(u+ed).digest("base64");if(g.headers["sec-websocket-accept"]!==v){Xe(i,m,"Invalid Sec-WebSocket-Accept header");return}let y=g.headers["sec-websocket-protocol"],S;if(y!==void 0?h.size?h.has(y)||(S="Server sent an invalid subprotocol"):S="Server sent a subprotocol but none was requested":h.size&&(S="Server sent no subprotocol"),S){Xe(i,m,S);return}y&&(i._protocol=y);let A=g.headers["sec-websocket-extensions"];if(A!==void 0){if(!d){Xe(i,m,"Server sent a Sec-WebSocket-Extensions header but no extension was requested");return}let T;try{T=ad(A)}catch{Xe(i,m,"Invalid Sec-WebSocket-Extensions header");return}let M=Object.keys(T);if(M.length!==1||M[0]!==qt.extensionName){Xe(i,m,"Server indicated an extension that was not requested");return}try{d.accept(T[qt.extensionName])}catch{Xe(i,m,"Invalid Sec-WebSocket-Extensions header");return}i._extensions[qt.extensionName]=d}i.setSocket(m,_,{allowSynchronousEvents:s.allowSynchronousEvents,generateMask:s.generateMask,maxBufferedChunks:s.maxBufferedChunks,maxFragments:s.maxFragments,maxPayload:s.maxPayload,skipUTF8Validation:s.skipUTF8Validation})}),s.finishRequest?s.finishRequest(p,i):p.end(),s}function Wi(i,e){i._readyState=ce.CLOSING,i._errorEmitted=!0,i.emit("error",e),i.emitClose()}function ud(i){return i.path=i.socketPath,ac.connect(i)}function hd(i){return i.path=void 0,!i.servername&&i.servername!==""&&(i.servername=ac.isIP(i.host)?"":i.host),Yf.connect(i)}function Xe(i,e,t){i._readyState=ce.CLOSING;let n=new Error(t);Error.captureStackTrace(n,Xe),e.setHeader?(e[Gi]=!0,e.abort(),e.socket&&!e.socket.destroyed&&e.socket.destroy(),process.nextTick(Wi,i,n)):(e.destroy(n),e.once("error",i.emit.bind(i,"error")),e.once("close",i.emitClose.bind(i)))}function To(i,e,t){if(e){let n=jf(e)?e.size:ld(e).length;i._socket?i._sender._bufferedBytes+=n:i._bufferedAmount+=n}if(t){let n=new Error(`WebSocket is not open: readyState ${i.readyState} (${It[i.readyState]})`);process.nextTick(t,n)}}function fd(i,e){let t=this[Te];t._closeFrameReceived=!0,t._closeCode=i,e.length===0?t._closeMessage=Hi:(t._closeMessage=Buffer.allocUnsafeSlow(e.length),t._closeMessage.set(e)),t._socket[Te]!==void 0&&(t._socket.removeListener("data",Ds),process.nextTick(cc,t._socket),i===1005?t.close():t.close(i,e))}function dd(){let i=this[Te];i.isPaused||i._socket.resume()}function pd(i){let e=this[Te];e._socket[Te]!==void 0&&(e._socket.removeListener("data",Ds),process.nextTick(cc,e._socket),e.close(i[nd])),e._errorEmitted||(e._errorEmitted=!0,e.emit("error",i))}function oc(){this[Te].emitClose()}function md(i,e){this[Te].emit("message",i,e)}function gd(i){let e=this[Te];e._autoPong&&e.readyState===ce.OPEN&&(e._maxPendingAutoPongs>0&&e._pendingAutoPongs>=e._maxPendingAutoPongs?e.terminate():(e._pendingAutoPongs++,e.pong(i,!this._isServer,e._autoPongComplete))),e.emit("ping",i)}function _d(i){i._pendingAutoPongs--}function xd(i){this[Te].emit("pong",i)}function cc(i){i.resume()}function yd(i){let e=this[Te];e.readyState!==ce.CLOSED&&(e.readyState===ce.OPEN&&(e._readyState=ce.CLOSING,uc(e)),this._socket.end(),e._errorEmitted||(e._errorEmitted=!0,e.emit("error",i)))}function uc(i){i._closeTimer=setTimeout(i._socket.destroy.bind(i._socket),i._closeTimeout)}function hc(){let i=this[Te];if(this.removeListener("close",hc),this.removeListener("data",Ds),this.removeListener("end",fc),i._readyState=ce.CLOSING,!this._readableState.endEmitted&&!i._closeFrameReceived&&!i._receiver._writableState.errorEmitted&&this._readableState.length!==0){let e=this.read(this._readableState.length);i._receiver.write(e)}i._receiver.end(),this[Te]=void 0,clearTimeout(i._closeTimer),i._receiver._writableState.finished||i._receiver._writableState.errorEmitted?i.emitClose():(i._receiver.on("error",oc),i._receiver.on("finish",oc))}function Ds(i){this[Te]._receiver.write(i)||this.pause()}function fc(){let i=this[Te];i._readyState=ce.CLOSING,i._receiver.end(),this.end()}function dc(){let i=this[Te];this.removeListener("error",dc),this.on("error",id),i&&(i._readyState=ce.CLOSING,this.destroy())}});var xc=qe((dx,_c)=>{"use strict";var fx=Us(),{Duplex:vd}=de("stream");function mc(i){i.emit("close")}function Sd(){!this.destroyed&&this._writableState.finished&&this.destroy()}function gc(i){this.removeListener("error",gc),this.destroy(),this.listenerCount("error")===0&&this.emit("error",i)}function Md(i,e){let t=!0,n=new vd({...e,autoDestroy:!1,emitClose:!1,objectMode:!1,writableObjectMode:!1});return i.on("message",function(r,o){let a=!o&&n._readableState.objectMode?r.toString():r;n.push(a)||i.pause()}),i.once("error",function(r){n.destroyed||(t=!1,n.destroy(r))}),i.once("close",function(){n.destroyed||n.push(null)}),n._destroy=function(s,r){if(i.readyState===i.CLOSED){r(s),process.nextTick(mc,n);return}let o=!1;i.once("error",function(l){o=!0,r(l)}),i.once("close",function(){o||r(s),process.nextTick(mc,n)}),t&&i.terminate()},n._final=function(s){if(i.readyState===i.CONNECTING){i.once("open",function(){n._final(s)});return}i._socket!==null&&(i._socket._writableState.finished?(s(),n._readableState.endEmitted&&n.destroy()):(i._socket.once("finish",function(){s()}),i.close()))},n._read=function(){i.isPaused&&i.resume()},n._write=function(s,r,o){if(i.readyState===i.CONNECTING){i.once("open",function(){n._write(s,r,o)});return}i.send(s,o)},n.on("end",Sd),n.on("error",gc),n}_c.exports=Md});var Eo=qe((px,yc)=>{"use strict";var{tokenChars:bd}=Hn();function Td(i){let e=new Set,t=-1,n=-1,s=0;for(s;s<i.length;s++){let o=i.charCodeAt(s);if(n===-1&&bd[o]===1)t===-1&&(t=s);else if(s!==0&&(o===32||o===9))n===-1&&t!==-1&&(n=s);else if(o===44){if(t===-1)throw new SyntaxError(`Unexpected character at index ${s}`);n===-1&&(n=s);let a=i.slice(t,n);if(e.has(a))throw new SyntaxError(`The "${a}" subprotocol is duplicated`);e.add(a),t=n=-1}else throw new SyntaxError(`Unexpected character at index ${s}`)}if(t===-1||n!==-1)throw new SyntaxError("Unexpected end of input");let r=i.slice(t,s);if(e.has(r))throw new SyntaxError(`The "${r}" subprotocol is duplicated`);return e.add(r),e}yc.exports={parse:Td}});var wc=qe((gx,Ec)=>{"use strict";var Ed=de("events"),Os=de("http"),{Duplex:mx}=de("stream"),{createHash:wd}=de("crypto"),vc=Ns(),_n=Vn(),Ad=Eo(),Rd=Us(),{CLOSE_TIMEOUT:Cd,GUID:Pd,kWebSocket:Id}=Rt(),Nd=/^[+/0-9A-Za-z]{22}==$/,Sc=0,Mc=1,Tc=2,wo=class extends Ed{constructor(e,t){if(super(),e={allowSynchronousEvents:!0,autoPong:!0,maxBufferedChunks:256*1024,maxFragments:16*1024,maxPayload:100*1024*1024,maxPendingAutoPongs:60,skipUTF8Validation:!1,perMessageDeflate:!1,handleProtocols:null,clientTracking:!0,closeTimeout:Cd,verifyClient:null,noServer:!1,backlog:null,server:null,host:null,path:null,port:null,WebSocket:Rd,...e},e.port==null&&!e.server&&!e.noServer||e.port!=null&&(e.server||e.noServer)||e.server&&e.noServer)throw new TypeError('One and only one of the "port", "server", or "noServer" options must be specified');if(e.port!=null?(this._server=Os.createServer((n,s)=>{let r=Os.STATUS_CODES[426];s.writeHead(426,{Connection:"Upgrade","Content-Length":r.length,"Content-Type":"text/plain",Upgrade:"websocket"}),s.end(r)}),this._server.listen(e.port,e.host,e.backlog,t)):e.server&&(this._server=e.server),this._server){let n=this.emit.bind(this,"connection");this._removeListeners=Ld(this._server,{listening:this.emit.bind(this,"listening"),error:this.emit.bind(this,"error"),upgrade:(s,r,o)=>{this.handleUpgrade(s,r,o,n)}})}e.perMessageDeflate===!0&&(e.perMessageDeflate={}),e.clientTracking&&(this.clients=new Set,this._shouldEmitClose=!1),this.options=e,this._state=Sc}address(){if(this.options.noServer)throw new Error('The server is operating in "noServer" mode');return this._server?this._server.address():null}close(e){if(this._state===Tc){e&&this.once("close",()=>{e(new Error("The server is not running"))}),process.nextTick(Xi,this);return}if(e&&this.once("close",e),this._state!==Mc)if(this._state=Mc,this.options.noServer||this.options.server)this._server&&(this._removeListeners(),this._removeListeners=this._server=null),this.clients?this.clients.size?this._shouldEmitClose=!0:process.nextTick(Xi,this):process.nextTick(Xi,this);else{let t=this._server;this._removeListeners(),this._removeListeners=this._server=null,t.close(()=>{Xi(this)})}}shouldHandle(e){if(this.options.path){let t=e.url.indexOf("?");if((t!==-1?e.url.slice(0,t):e.url)!==this.options.path)return!1}return!0}handleUpgrade(e,t,n,s){t.on("error",bc);let r=e.headers["sec-websocket-key"],o=e.headers.upgrade,a=e.headers["sec-websocket-version"];if(e.method!=="GET"){xn(this,e,t,405,"Invalid HTTP method",{Allow:"GET"});return}if(o===void 0||o.toLowerCase()!=="websocket"){xn(this,e,t,400,"Invalid Upgrade header");return}if(r===void 0||!Nd.test(r)){xn(this,e,t,400,"Missing or invalid Sec-WebSocket-Key header");return}if(a!=="13"&&a!=="8"){xn(this,e,t,400,"Missing or invalid Sec-WebSocket-Version header",{"Sec-WebSocket-Version":"13, 8"});return}if(!this.shouldHandle(e)){qi(t,400);return}let l=e.headers["sec-websocket-protocol"],c=new Set;if(l!==void 0)try{c=Ad.parse(l)}catch{xn(this,e,t,400,"Invalid Sec-WebSocket-Protocol header");return}let u=e.headers["sec-websocket-extensions"],f={};if(this.options.perMessageDeflate&&u!==void 0){let h=new _n({...this.options.perMessageDeflate,isServer:!0,maxPayload:this.options.maxPayload});try{let d=vc.parse(u);d[_n.extensionName]&&(h.accept(d[_n.extensionName]),f[_n.extensionName]=h)}catch{xn(this,e,t,400,"Invalid or unacceptable Sec-WebSocket-Extensions header");return}}if(this.options.verifyClient){let h={origin:e.headers[`${a==="8"?"sec-websocket-origin":"origin"}`],secure:!!(e.socket.authorized||e.socket.encrypted),req:e};if(this.options.verifyClient.length===2){this.options.verifyClient(h,(d,p,g,m)=>{if(!d)return qi(t,p||401,g,m);this.completeUpgrade(f,r,c,e,t,n,s)});return}if(!this.options.verifyClient(h))return qi(t,401)}this.completeUpgrade(f,r,c,e,t,n,s)}completeUpgrade(e,t,n,s,r,o,a){if(!r.readable||!r.writable)return r.destroy();if(r[Id])throw new Error("server.handleUpgrade() was called more than once with the same socket, possibly due to a misconfiguration");if(this._state>Sc)return qi(r,503);let c=["HTTP/1.1 101 Switching Protocols","Upgrade: websocket","Connection: Upgrade",`Sec-WebSocket-Accept: ${wd("sha1").update(t+Pd).digest("base64")}`],u=new this.options.WebSocket(null,void 0,this.options);if(n.size){let f=this.options.handleProtocols?this.options.handleProtocols(n,s):n.values().next().value;f&&(c.push(`Sec-WebSocket-Protocol: ${f}`),u._protocol=f)}if(e[_n.extensionName]){let f=e[_n.extensionName].params,h=vc.format({[_n.extensionName]:[f]});c.push(`Sec-WebSocket-Extensions: ${h}`),u._extensions=e}this.emit("headers",c,s),r.write(c.concat(`\r
`).join(`\r
`)),r.removeListener("error",bc),u.setSocket(r,o,{allowSynchronousEvents:this.options.allowSynchronousEvents,maxBufferedChunks:this.options.maxBufferedChunks,maxFragments:this.options.maxFragments,maxPayload:this.options.maxPayload,skipUTF8Validation:this.options.skipUTF8Validation}),this.clients&&(this.clients.add(u),u.on("close",()=>{this.clients.delete(u),this._shouldEmitClose&&!this.clients.size&&process.nextTick(Xi,this)})),a(u,s)}};Ec.exports=wo;function Ld(i,e){for(let t of Object.keys(e))i.on(t,e[t]);return function(){for(let n of Object.keys(e))i.removeListener(n,e[n])}}function Xi(i){i._state=Tc,i.emit("close")}function bc(){this.destroy()}function qi(i,e,t,n){t=t||Os.STATUS_CODES[e],n={Connection:"close","Content-Type":"text/html","Content-Length":Buffer.byteLength(t),...n},i.once("finish",i.destroy),i.end(`HTTP/1.1 ${e} ${Os.STATUS_CODES[e]}\r
`+Object.keys(n).map(s=>`${s}: ${n[s]}`).join(`\r
`)+`\r
\r
`+t)}function xn(i,e,t,n,s,r){if(i.listenerCount("wsClientError")){let o=new Error(s);Error.captureStackTrace(o,xn),i.emit("wsClientError",o,t,e)}else qi(t,n,s,r)}});import F_ from"node:http";import yl from"node:fs";import On from"node:path";import{fileURLToPath as B_}from"node:url";var Dd=Wt(xc(),1),Ud=Wt(Ns(),1),Od=Wt(Vn(),1),Fd=Wt(_o(),1),Bd=Wt(vo(),1),kd=Wt(Eo(),1),zd=Wt(Us(),1),Ao=Wt(wc(),1);import{DatabaseSync as Vd}from"node:sqlite";import Hd from"node:fs";import Gd from"node:path";function Ac(i){Hd.mkdirSync(i,{recursive:!0});let e=new Vd(Gd.join(i,"tdm.sqlite"));e.exec(`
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
  `);let t={},n=(s,r)=>{t[s]=e.prepare(r)};return n("userByName","SELECT * FROM users WHERE username = ?"),n("userById","SELECT * FROM users WHERE id = ?"),n("addUser","INSERT INTO users (username, pass, display, dob, agegrp, save, created, last_seen) VALUES (?, ?, ?, ?, ?, ?, ?, ?)"),n("setSave","UPDATE users SET save = ? WHERE id = ?"),n("setDisplay","UPDATE users SET display = ? WHERE id = ?"),n("setPass","UPDATE users SET pass = ? WHERE id = ?"),n("addCoins","UPDATE users SET coins = coins + ?, games = games + 1, wins = wins + ? WHERE id = ?"),n("seen","UPDATE users SET last_seen = ? WHERE id = ?"),n("setAvatar","UPDATE users SET avatar = ?, avatar_type = ?, avatar_ver = avatar_ver + 1 WHERE id = ?"),n("clearAvatar","UPDATE users SET avatar = NULL, avatar_type = NULL, avatar_ver = avatar_ver + 1 WHERE id = ?"),n("getAvatar","SELECT avatar, avatar_type, avatar_ver FROM users WHERE id = ?"),n("ban","UPDATE users SET banned = 1, ban_reason = ? WHERE id = ?"),n("unban","UPDATE users SET banned = 0, ban_reason = NULL WHERE id = ?"),n("addSession","INSERT INTO sessions (token, user_id, expires) VALUES (?, ?, ?)"),n("session","SELECT * FROM sessions WHERE token = ?"),n("delSession","DELETE FROM sessions WHERE token = ?"),n("delSessionsOf","DELETE FROM sessions WHERE user_id = ?"),n("cleanSessions","DELETE FROM sessions WHERE expires < ?"),n("friendRow","SELECT * FROM friends WHERE (a = ? AND b = ?) OR (a = ? AND b = ?)"),n("addFriendReq","INSERT OR IGNORE INTO friends (a, b, ok, created) VALUES (?, ?, 0, ?)"),n("acceptFriend","UPDATE friends SET ok = 1 WHERE a = ? AND b = ?"),n("delFriend","DELETE FROM friends WHERE (a = ? AND b = ?) OR (a = ? AND b = ?)"),n("friendsOf","SELECT f.a, f.b, f.ok, u.id, u.display, u.avatar_ver FROM friends f JOIN users u ON u.id = CASE WHEN f.a = ? THEN f.b ELSE f.a END WHERE f.a = ? OR f.b = ?"),n("countFriends","SELECT COUNT(*) AS n FROM friends WHERE a = ? OR b = ?"),n("addBlock","INSERT OR IGNORE INTO blocks (user_id, blocked, created) VALUES (?, ?, ?)"),n("delBlock","DELETE FROM blocks WHERE user_id = ? AND blocked = ?"),n("blocksOf","SELECT b.blocked AS id, u.display FROM blocks b JOIN users u ON u.id = b.blocked WHERE b.user_id = ?"),n("blockedEither","SELECT 1 FROM blocks WHERE (user_id = ? AND blocked = ?) OR (user_id = ? AND blocked = ?)"),n("addReport","INSERT INTO reports (reporter, target, reason, note, context, created) VALUES (?, ?, ?, ?, ?, ?)"),n("reportsOpen","SELECT r.*, a.username AS reporter_name, b.username AS target_name, b.display AS target_display FROM reports r JOIN users a ON a.id = r.reporter JOIN users b ON b.id = r.target WHERE r.handled = 0 ORDER BY r.id"),n("handleReport","UPDATE reports SET handled = 1 WHERE id = ?"),n("reportsToday","SELECT COUNT(*) AS n FROM reports WHERE reporter = ? AND created > ?"),{db:e,q:t}}import Yi from"node:crypto";var Fs={N:16384,r:8,p:1,len:32},Cc=(i,e,t)=>new Promise((n,s)=>Yi.scrypt(i,e,t.len,{N:t.N,r:t.r,p:t.p,maxmem:64*1024*1024},(r,o)=>r?s(r):n(o)));async function Bs(i){let e=Yi.randomBytes(16),t=await Cc(i.normalize("NFKC"),e,Fs);return[Fs.N,Fs.r,Fs.p,e.toString("hex"),t.toString("hex")].join("$")}async function ks(i,e){let[t,n,s,r,o]=String(e).split("$");if(!o)return!1;let a=Buffer.from(o,"hex"),l=await Cc(i.normalize("NFKC"),Buffer.from(r,"hex"),{N:+t,r:+n,p:+s,len:a.length});return l.length===a.length&&Yi.timingSafeEqual(l,a)}var Rc=null;async function Pc(i){return Rc||=await Bs("khong-co-tai-khoan-nay"),await ks(i,Rc),!1}var Ic=30,Nc=()=>Yi.randomBytes(32).toString("base64url"),Zi=i=>Yi.createHash("sha256").update(String(i)).digest("hex"),ke=class{constructor(e,t){this.cap=e,this.rate=t,this.m=new Map}take(e,t=1){let n=Date.now()/1e3,s=this.m.get(e);return s||(s={v:this.cap,t:n},this.m.set(e,s)),s.v=Math.min(this.cap,s.v+(n-s.t)*this.rate),s.t=n,s.v<t?!1:(s.v-=t,!0)}can(e,t=1){let n=Date.now()/1e3,s=this.m.get(e);return!s||Math.min(this.cap,s.v+(n-s.t)*this.rate)>=t}sweep(){let e=Date.now()/1e3;for(let[t,n]of this.m)n.v+(e-n.t)*this.rate>=this.cap&&this.m.delete(t)}};var Jc=1;var Kc=3,xr=0,da=1,Ae=2;var Yo=0,Zo=1,$o=2,Jo=3,Ko=4,jo=5,Qo=6,ea=7,jc=0,Qc=1,eu=2;var pa=1,ma=2,ga=3,_a=4,xa=5,ya=6,va=7;var Sa=300;var tu=302;var ta=1e3,Qi=1001,na=1002;var nu=1006;var iu=1008;var su=1009;var ru=1015;var ou=1023;var ns=2300,er=2301,Ks=2302,ia=2303,sa=2400,ra=2401,oa=2402;var Ma="",it="srgb",aa="srgb-linear",la="linear",js="srgb";var au=35044;var es=2e3,ca=2001;function Wd(i){for(let e=i.length-1;e>=0;--e)if(i[e]>=65535)return!0;return!1}function Xd(i){return ArrayBuffer.isView(i)&&!(i instanceof DataView)}function ua(i){return document.createElementNS("http://www.w3.org/1999/xhtml",i)}var Lc={},tr=null;function lu(i){let e=i[0];if(typeof e=="string"&&e.startsWith("TSL:")){let t=i[1];t&&t.isStackTrace?i[0]+=" "+t.getLocation():i[1]='Stack trace not available. Enable "THREE.Node.captureStackTrace" to capture stack traces.'}return i}function be(...i){i=lu(i);let e="THREE."+i.shift();if(tr)tr("warn",e,...i);else{let t=i[0];t&&t.isStackTrace?console.warn(t.getError(e)):console.warn(e,...i)}}function pe(...i){i=lu(i);let e="THREE."+i.shift();if(tr)tr("error",e,...i);else{let t=i[0];t&&t.isStackTrace?console.error(t.getError(e)):console.error(e,...i)}}function Qs(...i){let e=i.join(" ");e in Lc||(Lc[e]=!0,be(...i))}var qd={[Yo]:Yo,[$o]:Qo,[Ko]:Ko,[Jo]:jo,[Zo]:Zo,[Qo]:$o,[ea]:ea,[jo]:Jo},Sn=class{addEventListener(e,t){this._listeners===void 0&&(this._listeners={});let n=this._listeners;n[e]===void 0&&(n[e]=[]),n[e].indexOf(t)===-1&&n[e].push(t)}hasEventListener(e,t){let n=this._listeners;return n===void 0?!1:n[e]!==void 0&&n[e].indexOf(t)!==-1}removeEventListener(e,t){let n=this._listeners;if(n===void 0)return;let s=n[e];if(s!==void 0){let r=s.indexOf(t);r!==-1&&s.splice(r,1)}}dispatchEvent(e){let t=this._listeners;if(t===void 0)return;let n=t[e.type];if(n!==void 0){e.target=this;let s=n.slice(0);for(let r=0,o=s.length;r<o;r++)s[r].call(this,e);e.target=null}}},Le=["00","01","02","03","04","05","06","07","08","09","0a","0b","0c","0d","0e","0f","10","11","12","13","14","15","16","17","18","19","1a","1b","1c","1d","1e","1f","20","21","22","23","24","25","26","27","28","29","2a","2b","2c","2d","2e","2f","30","31","32","33","34","35","36","37","38","39","3a","3b","3c","3d","3e","3f","40","41","42","43","44","45","46","47","48","49","4a","4b","4c","4d","4e","4f","50","51","52","53","54","55","56","57","58","59","5a","5b","5c","5d","5e","5f","60","61","62","63","64","65","66","67","68","69","6a","6b","6c","6d","6e","6f","70","71","72","73","74","75","76","77","78","79","7a","7b","7c","7d","7e","7f","80","81","82","83","84","85","86","87","88","89","8a","8b","8c","8d","8e","8f","90","91","92","93","94","95","96","97","98","99","9a","9b","9c","9d","9e","9f","a0","a1","a2","a3","a4","a5","a6","a7","a8","a9","aa","ab","ac","ad","ae","af","b0","b1","b2","b3","b4","b5","b6","b7","b8","b9","ba","bb","bc","bd","be","bf","c0","c1","c2","c3","c4","c5","c6","c7","c8","c9","ca","cb","cc","cd","ce","cf","d0","d1","d2","d3","d4","d5","d6","d7","d8","d9","da","db","dc","dd","de","df","e0","e1","e2","e3","e4","e5","e6","e7","e8","e9","ea","eb","ec","ed","ee","ef","f0","f1","f2","f3","f4","f5","f6","f7","f8","f9","fa","fb","fc","fd","fe","ff"],Dc=1234567,cu=Math.PI/180,ba=180/Math.PI;function rs(){let i=Math.random()*4294967295|0,e=Math.random()*4294967295|0,t=Math.random()*4294967295|0,n=Math.random()*4294967295|0;return(Le[i&255]+Le[i>>8&255]+Le[i>>16&255]+Le[i>>24&255]+"-"+Le[e&255]+Le[e>>8&255]+"-"+Le[e>>16&15|64]+Le[e>>24&255]+"-"+Le[t&63|128]+Le[t>>8&255]+"-"+Le[t>>16&255]+Le[t>>24&255]+Le[n&255]+Le[n>>8&255]+Le[n>>16&255]+Le[n>>24&255]).toLowerCase()}function Y(i,e,t){return Math.max(e,Math.min(t,i))}function Ta(i,e){return(i%e+e)%e}function Yd(i,e,t,n,s){return n+(i-e)*(s-n)/(t-e)}function Zd(i,e,t){return i!==e?(t-i)/(e-i):0}function ts(i,e,t){return(1-t)*i+t*e}function $d(i,e,t,n){return ts(i,e,1-Math.exp(-t*n))}function Jd(i,e=1){return e-Math.abs(Ta(i,e*2)-e)}function Kd(i,e,t){return i<=e?0:i>=t?1:(i=(i-e)/(t-e),i*i*(3-2*i))}function jd(i,e,t){return i<=e?0:i>=t?1:(i=(i-e)/(t-e),i*i*i*(i*(i*6-15)+10))}function Qd(i,e){return i+Math.floor(Math.random()*(e-i+1))}function ep(i,e){return i+Math.random()*(e-i)}function tp(i){return i*(.5-Math.random())}function np(i){i!==void 0&&(Dc=i);let e=Dc+=1831565813;return e=Math.imul(e^e>>>15,e|1),e^=e+Math.imul(e^e>>>7,e|61),((e^e>>>14)>>>0)/4294967296}function ip(i){return i*cu}function sp(i){return i*ba}function rp(i){return i>0&&Number.isInteger(i)&&2**Math.round(Math.log2(i))===i}function op(i){return Math.pow(2,Math.ceil(Math.log(i)/Math.LN2))}function uu(i){return Math.pow(2,Math.floor(Math.log(i)/Math.LN2))}function ap(i,e,t,n,s){let r=Math.cos,o=Math.sin,a=r(t/2),l=o(t/2),c=r((e+n)/2),u=o((e+n)/2),f=r((e-n)/2),h=o((e-n)/2),d=r((n-e)/2),p=o((n-e)/2);switch(s){case"XYX":i.set(a*u,l*f,l*h,a*c);break;case"YZY":i.set(l*h,a*u,l*f,a*c);break;case"ZXZ":i.set(l*f,l*h,a*u,a*c);break;case"XZX":i.set(a*u,l*p,l*d,a*c);break;case"YXY":i.set(l*d,a*u,l*p,a*c);break;case"ZYZ":i.set(l*p,l*d,a*u,a*c);break;default:be("MathUtils: .setQuaternionFromProperEuler() encountered an unknown order: "+s)}}function Ea(i){switch(i.constructor){case Uint32Array:return 4294967295;case Uint16Array:return 65535;case Uint8Array:case Uint8ClampedArray:return 255;case Int32Array:return 2147483647;case Int16Array:return 32767;case Int8Array:return 127;default:return}}function hu(i,e){if(e.constructor===Float32Array)return i;let t=Ea(e);if(t===void 0)throw new Error("THREE.MathUtils: Invalid component type.");return Math.max(i/t,-1)}function fu(i,e){if(e.constructor===Float32Array)return i;let t=Ea(e);if(t===void 0)throw new Error("THREE.MathUtils: Invalid component type.");return Math.round(i*t)}var yr={DEG2RAD:cu,RAD2DEG:ba,generateUUID:rs,clamp:Y,euclideanModulo:Ta,mapLinear:Yd,inverseLerp:Zd,lerp:ts,damp:$d,pingpong:Jd,smoothstep:Kd,smootherstep:jd,randInt:Qd,randFloat:ep,randFloatSpread:tp,seededRandom:np,degToRad:ip,radToDeg:sp,isPowerOfTwo:rp,ceilPowerOfTwo:op,floorPowerOfTwo:uu,setQuaternionFromProperEuler:ap,normalize:fu,denormalize:hu},re=class{static{this.prototype.isVector2=!0}constructor(e=0,t=0){this.x=e,this.y=t}get width(){return this.x}set width(e){this.x=e}get height(){return this.y}set height(e){this.y=e}set(e,t){return this.x=e,this.y=t,this}setScalar(e){return this.x=e,this.y=e,this}setX(e){return this.x=e,this}setY(e){return this.y=e,this}setComponent(e,t){switch(e){case 0:this.x=t;break;case 1:this.y=t;break;default:throw new Error("THREE.Vector2: index is out of range: "+e)}return this}getComponent(e){switch(e){case 0:return this.x;case 1:return this.y;default:throw new Error("THREE.Vector2: index is out of range: "+e)}}clone(){return new this.constructor(this.x,this.y)}copy(e){return this.x=e.x,this.y=e.y,this}add(e){return this.x+=e.x,this.y+=e.y,this}addScalar(e){return this.x+=e,this.y+=e,this}addVectors(e,t){return this.x=e.x+t.x,this.y=e.y+t.y,this}addScaledVector(e,t){return this.x+=e.x*t,this.y+=e.y*t,this}sub(e){return this.x-=e.x,this.y-=e.y,this}subScalar(e){return this.x-=e,this.y-=e,this}subVectors(e,t){return this.x=e.x-t.x,this.y=e.y-t.y,this}multiply(e){return this.x*=e.x,this.y*=e.y,this}multiplyScalar(e){return this.x*=e,this.y*=e,this}divide(e){return this.x/=e.x,this.y/=e.y,this}divideScalar(e){return this.multiplyScalar(1/e)}applyMatrix3(e){let t=this.x,n=this.y,s=e.elements;return this.x=s[0]*t+s[3]*n+s[6],this.y=s[1]*t+s[4]*n+s[7],this}min(e){return this.x=Math.min(this.x,e.x),this.y=Math.min(this.y,e.y),this}max(e){return this.x=Math.max(this.x,e.x),this.y=Math.max(this.y,e.y),this}clamp(e,t){return this.x=Y(this.x,e.x,t.x),this.y=Y(this.y,e.y,t.y),this}clampScalar(e,t){return this.x=Y(this.x,e,t),this.y=Y(this.y,e,t),this}clampLength(e,t){let n=this.length();return this.divideScalar(n||1).multiplyScalar(Y(n,e,t))}floor(){return this.x=Math.floor(this.x),this.y=Math.floor(this.y),this}ceil(){return this.x=Math.ceil(this.x),this.y=Math.ceil(this.y),this}round(){return this.x=Math.round(this.x),this.y=Math.round(this.y),this}roundToZero(){return this.x=Math.trunc(this.x),this.y=Math.trunc(this.y),this}negate(){return this.x=-this.x,this.y=-this.y,this}dot(e){return this.x*e.x+this.y*e.y}cross(e){return this.x*e.y-this.y*e.x}lengthSq(){return this.x*this.x+this.y*this.y}length(){return Math.sqrt(this.x*this.x+this.y*this.y)}manhattanLength(){return Math.abs(this.x)+Math.abs(this.y)}normalize(){return this.divideScalar(this.length()||1)}angle(){return Math.atan2(-this.y,-this.x)+Math.PI}angleTo(e){let t=Math.sqrt(this.lengthSq()*e.lengthSq());if(t===0)return Math.PI/2;let n=this.dot(e)/t;return Math.acos(Y(n,-1,1))}distanceTo(e){return Math.sqrt(this.distanceToSquared(e))}distanceToSquared(e){let t=this.x-e.x,n=this.y-e.y;return t*t+n*n}manhattanDistanceTo(e){return Math.abs(this.x-e.x)+Math.abs(this.y-e.y)}setLength(e){return this.normalize().multiplyScalar(e)}lerp(e,t){return this.x+=(e.x-this.x)*t,this.y+=(e.y-this.y)*t,this}lerpVectors(e,t,n){return this.x=e.x+(t.x-e.x)*n,this.y=e.y+(t.y-e.y)*n,this}equals(e){return e.x===this.x&&e.y===this.y}fromArray(e,t=0){return this.x=e[t],this.y=e[t+1],this}toArray(e=[],t=0){return e[t]=this.x,e[t+1]=this.y,e}fromBufferAttribute(e,t){return this.x=e.getX(t),this.y=e.getY(t),this}rotateAround(e,t){let n=Math.cos(t),s=Math.sin(t),r=this.x-e.x,o=this.y-e.y;return this.x=r*n-o*s+e.x,this.y=r*s+o*n+e.y,this}random(){return this.x=Math.random(),this.y=Math.random(),this}*[Symbol.iterator](){yield this.x,yield this.y}},Bt=class{constructor(e=0,t=0,n=0,s=1){this.isQuaternion=!0,this._x=e,this._y=t,this._z=n,this._w=s}static slerpFlat(e,t,n,s,r,o,a){let l=n[s+0],c=n[s+1],u=n[s+2],f=n[s+3],h=r[o+0],d=r[o+1],p=r[o+2],g=r[o+3];if(f!==g||l!==h||c!==d||u!==p){let m=l*h+c*d+u*p+f*g;m<0&&(h=-h,d=-d,p=-p,g=-g,m=-m);let _=1-a;if(m<.9995){let x=Math.acos(m),v=Math.sin(x);_=Math.sin(_*x)/v,a=Math.sin(a*x)/v,l=l*_+h*a,c=c*_+d*a,u=u*_+p*a,f=f*_+g*a}else{l=l*_+h*a,c=c*_+d*a,u=u*_+p*a,f=f*_+g*a;let x=1/Math.sqrt(l*l+c*c+u*u+f*f);l*=x,c*=x,u*=x,f*=x}}e[t]=l,e[t+1]=c,e[t+2]=u,e[t+3]=f}static multiplyQuaternionsFlat(e,t,n,s,r,o){let a=n[s],l=n[s+1],c=n[s+2],u=n[s+3],f=r[o],h=r[o+1],d=r[o+2],p=r[o+3];return e[t]=a*p+u*f+l*d-c*h,e[t+1]=l*p+u*h+c*f-a*d,e[t+2]=c*p+u*d+a*h-l*f,e[t+3]=u*p-a*f-l*h-c*d,e}get x(){return this._x}set x(e){this._x=e,this._onChangeCallback()}get y(){return this._y}set y(e){this._y=e,this._onChangeCallback()}get z(){return this._z}set z(e){this._z=e,this._onChangeCallback()}get w(){return this._w}set w(e){this._w=e,this._onChangeCallback()}set(e,t,n,s){return this._x=e,this._y=t,this._z=n,this._w=s,this._onChangeCallback(),this}clone(){return new this.constructor(this._x,this._y,this._z,this._w)}copy(e){return this._x=e.x,this._y=e.y,this._z=e.z,this._w=e.w,this._onChangeCallback(),this}setFromEuler(e,t=!0){let n=e._x,s=e._y,r=e._z,o=e._order,a=Math.cos,l=Math.sin,c=a(n/2),u=a(s/2),f=a(r/2),h=l(n/2),d=l(s/2),p=l(r/2);switch(o){case"XYZ":this._x=h*u*f+c*d*p,this._y=c*d*f-h*u*p,this._z=c*u*p+h*d*f,this._w=c*u*f-h*d*p;break;case"YXZ":this._x=h*u*f+c*d*p,this._y=c*d*f-h*u*p,this._z=c*u*p-h*d*f,this._w=c*u*f+h*d*p;break;case"ZXY":this._x=h*u*f-c*d*p,this._y=c*d*f+h*u*p,this._z=c*u*p+h*d*f,this._w=c*u*f-h*d*p;break;case"ZYX":this._x=h*u*f-c*d*p,this._y=c*d*f+h*u*p,this._z=c*u*p-h*d*f,this._w=c*u*f+h*d*p;break;case"YZX":this._x=h*u*f+c*d*p,this._y=c*d*f+h*u*p,this._z=c*u*p-h*d*f,this._w=c*u*f-h*d*p;break;case"XZY":this._x=h*u*f-c*d*p,this._y=c*d*f-h*u*p,this._z=c*u*p+h*d*f,this._w=c*u*f+h*d*p;break;default:be("Quaternion: .setFromEuler() encountered an unknown order: "+o)}return t===!0&&this._onChangeCallback(),this}setFromAxisAngle(e,t){let n=t/2,s=Math.sin(n);return this._x=e.x*s,this._y=e.y*s,this._z=e.z*s,this._w=Math.cos(n),this._onChangeCallback(),this}setFromRotationMatrix(e){let t=e.elements,n=t[0],s=t[4],r=t[8],o=t[1],a=t[5],l=t[9],c=t[2],u=t[6],f=t[10],h=n+a+f;if(h>0){let d=.5/Math.sqrt(h+1);this._w=.25/d,this._x=(u-l)*d,this._y=(r-c)*d,this._z=(o-s)*d}else if(n>a&&n>f){let d=2*Math.sqrt(1+n-a-f);this._w=(u-l)/d,this._x=.25*d,this._y=(s+o)/d,this._z=(r+c)/d}else if(a>f){let d=2*Math.sqrt(1+a-n-f);this._w=(r-c)/d,this._x=(s+o)/d,this._y=.25*d,this._z=(l+u)/d}else{let d=2*Math.sqrt(1+f-n-a);this._w=(o-s)/d,this._x=(r+c)/d,this._y=(l+u)/d,this._z=.25*d}return this._onChangeCallback(),this}setFromUnitVectors(e,t){let n=e.dot(t)+1;return n<1e-8?(n=0,Math.abs(e.x)>Math.abs(e.z)?(this._x=-e.y,this._y=e.x,this._z=0,this._w=n):(this._x=0,this._y=-e.z,this._z=e.y,this._w=n)):(this._x=e.y*t.z-e.z*t.y,this._y=e.z*t.x-e.x*t.z,this._z=e.x*t.y-e.y*t.x,this._w=n),this.normalize()}angleTo(e){return 2*Math.acos(Math.abs(Y(this.dot(e),-1,1)))}rotateTowards(e,t){let n=this.angleTo(e);if(n===0)return this;let s=Math.min(1,t/n);return this.slerp(e,s),this}identity(){return this.set(0,0,0,1)}invert(){return this.conjugate()}conjugate(){return this._x*=-1,this._y*=-1,this._z*=-1,this._onChangeCallback(),this}dot(e){return this._x*e._x+this._y*e._y+this._z*e._z+this._w*e._w}lengthSq(){return this._x*this._x+this._y*this._y+this._z*this._z+this._w*this._w}length(){return Math.sqrt(this._x*this._x+this._y*this._y+this._z*this._z+this._w*this._w)}normalize(){let e=this.length();return e===0?(this._x=0,this._y=0,this._z=0,this._w=1):(e=1/e,this._x=this._x*e,this._y=this._y*e,this._z=this._z*e,this._w=this._w*e),this._onChangeCallback(),this}multiply(e){return this.multiplyQuaternions(this,e)}premultiply(e){return this.multiplyQuaternions(e,this)}multiplyQuaternions(e,t){let n=e._x,s=e._y,r=e._z,o=e._w,a=t._x,l=t._y,c=t._z,u=t._w;return this._x=n*u+o*a+s*c-r*l,this._y=s*u+o*l+r*a-n*c,this._z=r*u+o*c+n*l-s*a,this._w=o*u-n*a-s*l-r*c,this._onChangeCallback(),this}slerp(e,t){let n=e._x,s=e._y,r=e._z,o=e._w,a=this.dot(e);a<0&&(n=-n,s=-s,r=-r,o=-o,a=-a);let l=1-t;if(a<.9995){let c=Math.acos(a),u=Math.sin(c);l=Math.sin(l*c)/u,t=Math.sin(t*c)/u,this._x=this._x*l+n*t,this._y=this._y*l+s*t,this._z=this._z*l+r*t,this._w=this._w*l+o*t,this._onChangeCallback()}else this._x=this._x*l+n*t,this._y=this._y*l+s*t,this._z=this._z*l+r*t,this._w=this._w*l+o*t,this.normalize();return this}slerpQuaternions(e,t,n){return this.copy(e).slerp(t,n)}random(){let e=2*Math.PI*Math.random(),t=2*Math.PI*Math.random(),n=Math.random(),s=Math.sqrt(1-n),r=Math.sqrt(n);return this.set(s*Math.sin(e),s*Math.cos(e),r*Math.sin(t),r*Math.cos(t))}equals(e){return e._x===this._x&&e._y===this._y&&e._z===this._z&&e._w===this._w}fromArray(e,t=0){return this._x=e[t],this._y=e[t+1],this._z=e[t+2],this._w=e[t+3],this._onChangeCallback(),this}toArray(e=[],t=0){return e[t]=this._x,e[t+1]=this._y,e[t+2]=this._z,e[t+3]=this._w,e}fromBufferAttribute(e,t){return this._x=e.getX(t),this._y=e.getY(t),this._z=e.getZ(t),this._w=e.getW(t),this._onChangeCallback(),this}toJSON(){return this.toArray()}_onChange(e){return this._onChangeCallback=e,this}_onChangeCallback(){}*[Symbol.iterator](){yield this._x,yield this._y,yield this._z,yield this._w}},b=class{static{this.prototype.isVector3=!0}constructor(e=0,t=0,n=0){this.x=e,this.y=t,this.z=n}set(e,t,n){return n===void 0&&(n=this.z),this.x=e,this.y=t,this.z=n,this}setScalar(e){return this.x=e,this.y=e,this.z=e,this}setX(e){return this.x=e,this}setY(e){return this.y=e,this}setZ(e){return this.z=e,this}setComponent(e,t){switch(e){case 0:this.x=t;break;case 1:this.y=t;break;case 2:this.z=t;break;default:throw new Error("THREE.Vector3: index is out of range: "+e)}return this}getComponent(e){switch(e){case 0:return this.x;case 1:return this.y;case 2:return this.z;default:throw new Error("THREE.Vector3: index is out of range: "+e)}}clone(){return new this.constructor(this.x,this.y,this.z)}copy(e){return this.x=e.x,this.y=e.y,this.z=e.z,this}add(e){return this.x+=e.x,this.y+=e.y,this.z+=e.z,this}addScalar(e){return this.x+=e,this.y+=e,this.z+=e,this}addVectors(e,t){return this.x=e.x+t.x,this.y=e.y+t.y,this.z=e.z+t.z,this}addScaledVector(e,t){return this.x+=e.x*t,this.y+=e.y*t,this.z+=e.z*t,this}sub(e){return this.x-=e.x,this.y-=e.y,this.z-=e.z,this}subScalar(e){return this.x-=e,this.y-=e,this.z-=e,this}subVectors(e,t){return this.x=e.x-t.x,this.y=e.y-t.y,this.z=e.z-t.z,this}multiply(e){return this.x*=e.x,this.y*=e.y,this.z*=e.z,this}multiplyScalar(e){return this.x*=e,this.y*=e,this.z*=e,this}multiplyVectors(e,t){return this.x=e.x*t.x,this.y=e.y*t.y,this.z=e.z*t.z,this}applyEuler(e){return this.applyQuaternion(Uc.setFromEuler(e))}applyAxisAngle(e,t){return this.applyQuaternion(Uc.setFromAxisAngle(e,t))}applyMatrix3(e){let t=this.x,n=this.y,s=this.z,r=e.elements;return this.x=r[0]*t+r[3]*n+r[6]*s,this.y=r[1]*t+r[4]*n+r[7]*s,this.z=r[2]*t+r[5]*n+r[8]*s,this}applyNormalMatrix(e){return this.applyMatrix3(e).normalize()}applyMatrix4(e){let t=this.x,n=this.y,s=this.z,r=e.elements,o=1/(r[3]*t+r[7]*n+r[11]*s+r[15]);return this.x=(r[0]*t+r[4]*n+r[8]*s+r[12])*o,this.y=(r[1]*t+r[5]*n+r[9]*s+r[13])*o,this.z=(r[2]*t+r[6]*n+r[10]*s+r[14])*o,this}applyQuaternion(e){let t=this.x,n=this.y,s=this.z,r=e.x,o=e.y,a=e.z,l=e.w,c=2*(o*s-a*n),u=2*(a*t-r*s),f=2*(r*n-o*t);return this.x=t+l*c+o*f-a*u,this.y=n+l*u+a*c-r*f,this.z=s+l*f+r*u-o*c,this}project(e){return this.applyMatrix4(e.matrixWorldInverse).applyMatrix4(e.projectionMatrix)}unproject(e){return this.applyMatrix4(e.projectionMatrixInverse).applyMatrix4(e.matrixWorld)}transformDirection(e){let t=this.x,n=this.y,s=this.z,r=e.elements;return this.x=r[0]*t+r[4]*n+r[8]*s,this.y=r[1]*t+r[5]*n+r[9]*s,this.z=r[2]*t+r[6]*n+r[10]*s,this.normalize()}divide(e){return this.x/=e.x,this.y/=e.y,this.z/=e.z,this}divideScalar(e){return this.multiplyScalar(1/e)}min(e){return this.x=Math.min(this.x,e.x),this.y=Math.min(this.y,e.y),this.z=Math.min(this.z,e.z),this}max(e){return this.x=Math.max(this.x,e.x),this.y=Math.max(this.y,e.y),this.z=Math.max(this.z,e.z),this}clamp(e,t){return this.x=Y(this.x,e.x,t.x),this.y=Y(this.y,e.y,t.y),this.z=Y(this.z,e.z,t.z),this}clampScalar(e,t){return this.x=Y(this.x,e,t),this.y=Y(this.y,e,t),this.z=Y(this.z,e,t),this}clampLength(e,t){let n=this.length();return this.divideScalar(n||1).multiplyScalar(Y(n,e,t))}floor(){return this.x=Math.floor(this.x),this.y=Math.floor(this.y),this.z=Math.floor(this.z),this}ceil(){return this.x=Math.ceil(this.x),this.y=Math.ceil(this.y),this.z=Math.ceil(this.z),this}round(){return this.x=Math.round(this.x),this.y=Math.round(this.y),this.z=Math.round(this.z),this}roundToZero(){return this.x=Math.trunc(this.x),this.y=Math.trunc(this.y),this.z=Math.trunc(this.z),this}negate(){return this.x=-this.x,this.y=-this.y,this.z=-this.z,this}dot(e){return this.x*e.x+this.y*e.y+this.z*e.z}lengthSq(){return this.x*this.x+this.y*this.y+this.z*this.z}length(){return Math.sqrt(this.x*this.x+this.y*this.y+this.z*this.z)}manhattanLength(){return Math.abs(this.x)+Math.abs(this.y)+Math.abs(this.z)}normalize(){return this.divideScalar(this.length()||1)}setLength(e){return this.normalize().multiplyScalar(e)}lerp(e,t){return this.x+=(e.x-this.x)*t,this.y+=(e.y-this.y)*t,this.z+=(e.z-this.z)*t,this}lerpVectors(e,t,n){return this.x=e.x+(t.x-e.x)*n,this.y=e.y+(t.y-e.y)*n,this.z=e.z+(t.z-e.z)*n,this}cross(e){return this.crossVectors(this,e)}crossVectors(e,t){let n=e.x,s=e.y,r=e.z,o=t.x,a=t.y,l=t.z;return this.x=s*l-r*a,this.y=r*o-n*l,this.z=n*a-s*o,this}projectOnVector(e){let t=e.lengthSq();if(t===0)return this.set(0,0,0);let n=e.dot(this)/t;return this.copy(e).multiplyScalar(n)}projectOnPlane(e){return Ro.copy(this).projectOnVector(e),this.sub(Ro)}reflect(e){return this.sub(Ro.copy(e).multiplyScalar(2*this.dot(e)))}angleTo(e){let t=Math.sqrt(this.lengthSq()*e.lengthSq());if(t===0)return Math.PI/2;let n=this.dot(e)/t;return Math.acos(Y(n,-1,1))}distanceTo(e){return Math.sqrt(this.distanceToSquared(e))}distanceToSquared(e){let t=this.x-e.x,n=this.y-e.y,s=this.z-e.z;return t*t+n*n+s*s}manhattanDistanceTo(e){return Math.abs(this.x-e.x)+Math.abs(this.y-e.y)+Math.abs(this.z-e.z)}setFromSpherical(e){return this.setFromSphericalCoords(e.radius,e.phi,e.theta)}setFromSphericalCoords(e,t,n){let s=Math.sin(t)*e;return this.x=s*Math.sin(n),this.y=Math.cos(t)*e,this.z=s*Math.cos(n),this}setFromCylindrical(e){return this.setFromCylindricalCoords(e.radius,e.theta,e.y)}setFromCylindricalCoords(e,t,n){return this.x=e*Math.sin(t),this.y=n,this.z=e*Math.cos(t),this}setFromMatrixPosition(e){let t=e.elements;return this.x=t[12],this.y=t[13],this.z=t[14],this}setFromMatrixScale(e){let t=this.setFromMatrixColumn(e,0).length(),n=this.setFromMatrixColumn(e,1).length(),s=this.setFromMatrixColumn(e,2).length();return this.x=t,this.y=n,this.z=s,this}setFromMatrixColumn(e,t){return this.fromArray(e.elements,t*4)}setFromMatrix3Column(e,t){return this.fromArray(e.elements,t*3)}setFromEuler(e){return this.x=e._x,this.y=e._y,this.z=e._z,this}setFromColor(e){return this.x=e.r,this.y=e.g,this.z=e.b,this}equals(e){return e.x===this.x&&e.y===this.y&&e.z===this.z}fromArray(e,t=0){return this.x=e[t],this.y=e[t+1],this.z=e[t+2],this}toArray(e=[],t=0){return e[t]=this.x,e[t+1]=this.y,e[t+2]=this.z,e}fromBufferAttribute(e,t){return this.x=e.getX(t),this.y=e.getY(t),this.z=e.getZ(t),this}random(){return this.x=Math.random(),this.y=Math.random(),this.z=Math.random(),this}randomDirection(){let e=Math.random()*Math.PI*2,t=Math.random()*2-1,n=Math.sqrt(1-t*t);return this.x=n*Math.cos(e),this.y=t,this.z=n*Math.sin(e),this}*[Symbol.iterator](){yield this.x,yield this.y,yield this.z}},Ro=new b,Uc=new Bt,X=class{static{this.prototype.isMatrix3=!0}constructor(e,t,n,s,r,o,a,l,c){this.elements=[1,0,0,0,1,0,0,0,1],e!==void 0&&this.set(e,t,n,s,r,o,a,l,c)}set(e,t,n,s,r,o,a,l,c){let u=this.elements;return u[0]=e,u[1]=s,u[2]=a,u[3]=t,u[4]=r,u[5]=l,u[6]=n,u[7]=o,u[8]=c,this}identity(){return this.set(1,0,0,0,1,0,0,0,1),this}copy(e){let t=this.elements,n=e.elements;return t[0]=n[0],t[1]=n[1],t[2]=n[2],t[3]=n[3],t[4]=n[4],t[5]=n[5],t[6]=n[6],t[7]=n[7],t[8]=n[8],this}extractBasis(e,t,n){return e.setFromMatrix3Column(this,0),t.setFromMatrix3Column(this,1),n.setFromMatrix3Column(this,2),this}setFromMatrix4(e){let t=e.elements;return this.set(t[0],t[4],t[8],t[1],t[5],t[9],t[2],t[6],t[10]),this}multiply(e){return this.multiplyMatrices(this,e)}premultiply(e){return this.multiplyMatrices(e,this)}multiplyMatrices(e,t){let n=e.elements,s=t.elements,r=this.elements,o=n[0],a=n[3],l=n[6],c=n[1],u=n[4],f=n[7],h=n[2],d=n[5],p=n[8],g=s[0],m=s[3],_=s[6],x=s[1],v=s[4],y=s[7],S=s[2],A=s[5],T=s[8];return r[0]=o*g+a*x+l*S,r[3]=o*m+a*v+l*A,r[6]=o*_+a*y+l*T,r[1]=c*g+u*x+f*S,r[4]=c*m+u*v+f*A,r[7]=c*_+u*y+f*T,r[2]=h*g+d*x+p*S,r[5]=h*m+d*v+p*A,r[8]=h*_+d*y+p*T,this}multiplyScalar(e){let t=this.elements;return t[0]*=e,t[3]*=e,t[6]*=e,t[1]*=e,t[4]*=e,t[7]*=e,t[2]*=e,t[5]*=e,t[8]*=e,this}determinant(){let e=this.elements,t=e[0],n=e[1],s=e[2],r=e[3],o=e[4],a=e[5],l=e[6],c=e[7],u=e[8];return t*o*u-t*a*c-n*r*u+n*a*l+s*r*c-s*o*l}invert(){let e=this.elements,t=e[0],n=e[1],s=e[2],r=e[3],o=e[4],a=e[5],l=e[6],c=e[7],u=e[8],f=u*o-a*c,h=a*l-u*r,d=c*r-o*l,p=t*f+n*h+s*d;if(p===0)return this.set(0,0,0,0,0,0,0,0,0);let g=1/p;return e[0]=f*g,e[1]=(s*c-u*n)*g,e[2]=(a*n-s*o)*g,e[3]=h*g,e[4]=(u*t-s*l)*g,e[5]=(s*r-a*t)*g,e[6]=d*g,e[7]=(n*l-c*t)*g,e[8]=(o*t-n*r)*g,this}transpose(){let e,t=this.elements;return e=t[1],t[1]=t[3],t[3]=e,e=t[2],t[2]=t[6],t[6]=e,e=t[5],t[5]=t[7],t[7]=e,this}getNormalMatrix(e){return this.setFromMatrix4(e).invert().transpose()}transposeIntoArray(e){let t=this.elements;return e[0]=t[0],e[1]=t[3],e[2]=t[6],e[3]=t[1],e[4]=t[4],e[5]=t[7],e[6]=t[2],e[7]=t[5],e[8]=t[8],this}setUvTransform(e,t,n,s,r,o,a){let l=Math.cos(r),c=Math.sin(r);return this.set(n*l,n*c,-n*(l*o+c*a)+o+e,-s*c,s*l,-s*(-c*o+l*a)+a+t,0,0,1),this}scale(e,t){return Qs("Matrix3: .scale() is deprecated. Use .makeScale() instead."),this.premultiply(Co.makeScale(e,t)),this}rotate(e){return Qs("Matrix3: .rotate() is deprecated. Use .makeRotation() instead."),this.premultiply(Co.makeRotation(-e)),this}translate(e,t){return Qs("Matrix3: .translate() is deprecated. Use .makeTranslation() instead."),this.premultiply(Co.makeTranslation(e,t)),this}makeTranslation(e,t){return e.isVector2?this.set(1,0,e.x,0,1,e.y,0,0,1):this.set(1,0,e,0,1,t,0,0,1),this}makeRotation(e){let t=Math.cos(e),n=Math.sin(e);return this.set(t,-n,0,n,t,0,0,0,1),this}makeScale(e,t){return this.set(e,0,0,0,t,0,0,0,1),this}equals(e){let t=this.elements,n=e.elements;for(let s=0;s<9;s++)if(t[s]!==n[s])return!1;return!0}fromArray(e,t=0){for(let n=0;n<9;n++)this.elements[n]=e[n+t];return this}toArray(e=[],t=0){let n=this.elements;return e[t]=n[0],e[t+1]=n[1],e[t+2]=n[2],e[t+3]=n[3],e[t+4]=n[4],e[t+5]=n[5],e[t+6]=n[6],e[t+7]=n[7],e[t+8]=n[8],e}clone(){return new this.constructor().fromArray(this.elements)}},Co=new X,Oc=new X().set(.4123908,.3575843,.1804808,.212639,.7151687,.0721923,.0193308,.1191948,.9505322),Fc=new X().set(3.2409699,-1.5373832,-.4986108,-.9692436,1.8759675,.0415551,.0556301,-.203977,1.0569715);function lp(){let i={enabled:!0,workingColorSpace:aa,spaces:{},convert:function(s,r,o){return this.enabled===!1||r===o||!r||!o||(this.spaces[r].transfer===js&&(s.r=Ft(s.r),s.g=Ft(s.g),s.b=Ft(s.b)),this.spaces[r].primaries!==this.spaces[o].primaries&&(s.applyMatrix3(this.spaces[r].toXYZ),s.applyMatrix3(this.spaces[o].fromXYZ)),this.spaces[o].transfer===js&&(s.r=ai(s.r),s.g=ai(s.g),s.b=ai(s.b))),s},workingToColorSpace:function(s,r){return this.convert(s,this.workingColorSpace,r)},colorSpaceToWorking:function(s,r){return this.convert(s,r,this.workingColorSpace)},getPrimaries:function(s){return this.spaces[s].primaries},getTransfer:function(s){return s===Ma?la:this.spaces[s].transfer},getToneMappingMode:function(s){return this.spaces[s].outputColorSpaceConfig.toneMappingMode||"standard"},getLuminanceCoefficients:function(s,r=this.workingColorSpace){return s.fromArray(this.spaces[r].luminanceCoefficients)},define:function(s){Object.assign(this.spaces,s)},_getMatrix:function(s,r,o){return s.copy(this.spaces[o].fromXYZ).multiply(this.spaces[r].toXYZ)},_getDrawingBufferColorSpace:function(s){return this.spaces[s].outputColorSpaceConfig.drawingBufferColorSpace},_getUnpackColorSpace:function(s=this.workingColorSpace){return this.spaces[s].workingColorSpaceConfig.unpackColorSpace}},e=[.64,.33,.3,.6,.15,.06],t=[.2126,.7152,.0722],n=[.3127,.329];return i.define({[aa]:{primaries:e,whitePoint:n,transfer:la,toXYZ:Oc,fromXYZ:Fc,luminanceCoefficients:t,workingColorSpaceConfig:{unpackColorSpace:it},outputColorSpaceConfig:{drawingBufferColorSpace:it}},[it]:{primaries:e,whitePoint:n,transfer:js,toXYZ:Oc,fromXYZ:Fc,luminanceCoefficients:t,outputColorSpaceConfig:{drawingBufferColorSpace:it}}}),i}var nt=lp();function Ft(i){return i<.04045?i*.0773993808:Math.pow(i*.9478672986+.0521327014,2.4)}function ai(i){return i<.0031308?i*12.92:1.055*Math.pow(i,.41666)-.055}var Zn,nr=class{static getDataURL(e,t="image/png"){if(/^data:/i.test(e.src)||typeof HTMLCanvasElement>"u")return e.src;let n;if(e instanceof HTMLCanvasElement)n=e;else{Zn===void 0&&(Zn=ua("canvas")),Zn.width=e.width,Zn.height=e.height;let s=Zn.getContext("2d");e instanceof ImageData?s.putImageData(e,0,0):s.drawImage(e,0,0,e.width,e.height),n=Zn}return n.toDataURL(t)}static sRGBToLinear(e){if(typeof HTMLImageElement<"u"&&e instanceof HTMLImageElement||typeof HTMLCanvasElement<"u"&&e instanceof HTMLCanvasElement||typeof ImageBitmap<"u"&&e instanceof ImageBitmap){let t=ua("canvas");t.width=e.width,t.height=e.height;let n=t.getContext("2d");n.drawImage(e,0,0,e.width,e.height);let s=n.getImageData(0,0,e.width,e.height),r=s.data;for(let o=0;o<r.length;o++)r[o]=Ft(r[o]/255)*255;return n.putImageData(s,0,0),t}else if(e.data){let t=e.data.slice(0);for(let n=0;n<t.length;n++)t instanceof Uint8Array||t instanceof Uint8ClampedArray?t[n]=Math.floor(Ft(t[n]/255)*255):t[n]=Ft(t[n]);return{data:t,width:e.width,height:e.height}}else return be("ImageUtils.sRGBToLinear(): Unsupported image type. No color space conversion applied."),e}},cp=0,ir=class{constructor(e=null){this.isTextureSource=!0,Object.defineProperty(this,"id",{value:cp++}),this.uuid=rs(),this.data=e,this.dataReady=!0,this.version=0}getSize(e){let t=this.data;return typeof HTMLVideoElement<"u"&&t instanceof HTMLVideoElement?e.set(t.videoWidth,t.videoHeight,0):typeof VideoFrame<"u"&&t instanceof VideoFrame?e.set(t.displayWidth,t.displayHeight,0):t!==null?e.set(t.width||0,t.height||0,t.depth||0):e.set(0,0,0),e}set needsUpdate(e){e===!0&&this.version++}toJSON(e){let t=e===void 0||typeof e=="string";if(!t&&e.images[this.uuid]!==void 0)return e.images[this.uuid];let n={uuid:this.uuid,url:""},s=this.data;if(s!==null){let r;if(Array.isArray(s)){r=[];for(let o=0,a=s.length;o<a;o++)s[o].isDataTexture?r.push(Po(s[o].image)):r.push(Po(s[o]))}else r=Po(s);n.url=r}return t||(e.images[this.uuid]=n),n}};function Po(i){return typeof HTMLImageElement<"u"&&i instanceof HTMLImageElement||typeof HTMLCanvasElement<"u"&&i instanceof HTMLCanvasElement||typeof ImageBitmap<"u"&&i instanceof ImageBitmap?nr.getDataURL(i):i.data?{data:Array.from(i.data),width:i.width,height:i.height,type:i.data.constructor.name}:(be("Texture: Unable to serialize Texture."),{})}var up=0,Io=new b,li=class i extends Sn{constructor(e=i.DEFAULT_IMAGE,t=i.DEFAULT_MAPPING,n=Qi,s=Qi,r=nu,o=iu,a=ou,l=su,c=i.DEFAULT_ANISOTROPY,u=Ma){super(),this.isTexture=!0,Object.defineProperty(this,"id",{value:up++}),this.uuid=rs(),this.name="",this.source=new ir(e),this.mipmaps=[],this.mapping=t,this.channel=0,this.wrapS=n,this.wrapT=s,this.magFilter=r,this.minFilter=o,this.anisotropy=c,this.format=a,this.internalFormat=null,this.type=l,this.offset=new re(0,0),this.repeat=new re(1,1),this.center=new re(0,0),this.rotation=0,this.matrixAutoUpdate=!0,this.matrix=new X,this.generateMipmaps=!0,this.mipmapsAutoUpdate=!0,this.premultiplyAlpha=!1,this.flipY=!0,this.unpackAlignment=4,this.colorSpace=u,this.userData={},this.updateRanges=[],this.version=0,this.onUpdate=null,this.renderTarget=null,this.isRenderTargetTexture=!1,this.isArrayTexture=!!(e&&e.depth&&e.depth>1),this.pmremVersion=0,this.isPMREMTexture=!1,this.normalized=!1}get width(){return this.source.getSize(Io).x}get height(){return this.source.getSize(Io).y}get depth(){return this.source.getSize(Io).z}get image(){return this.source.data}set image(e){this.source.data=e}updateMatrix(){this.matrix.setUvTransform(this.offset.x,this.offset.y,this.repeat.x,this.repeat.y,this.rotation,this.center.x,this.center.y)}addUpdateRange(e,t){this.updateRanges.push({start:e,count:t})}clearUpdateRanges(){this.updateRanges.length=0}clone(){return new this.constructor().copy(this)}copy(e){return this.name=e.name,this.source=e.source,this.mipmaps=e.mipmaps.slice(0),this.mapping=e.mapping,this.channel=e.channel,this.wrapS=e.wrapS,this.wrapT=e.wrapT,this.magFilter=e.magFilter,this.minFilter=e.minFilter,this.anisotropy=e.anisotropy,this.format=e.format,this.internalFormat=e.internalFormat,this.type=e.type,this.normalized=e.normalized,this.offset.copy(e.offset),this.repeat.copy(e.repeat),this.center.copy(e.center),this.rotation=e.rotation,this.matrixAutoUpdate=e.matrixAutoUpdate,this.matrix.copy(e.matrix),this.generateMipmaps=e.generateMipmaps,this.mipmapsAutoUpdate=e.mipmapsAutoUpdate,this.premultiplyAlpha=e.premultiplyAlpha,this.flipY=e.flipY,this.unpackAlignment=e.unpackAlignment,this.colorSpace=e.colorSpace,this.renderTarget=e.renderTarget,this.isRenderTargetTexture=e.isRenderTargetTexture,this.isPMREMTexture=e.isPMREMTexture,this.isArrayTexture=e.isArrayTexture,this.userData=JSON.parse(JSON.stringify(e.userData)),this.needsUpdate=!0,this}setValues(e){for(let t in e){let n=e[t];if(n===void 0){be(`Texture.setValues(): parameter '${t}' has value of undefined.`);continue}let s=this[t];if(s===void 0){be(`Texture.setValues(): property '${t}' does not exist.`);continue}s&&n&&s.isVector2&&n.isVector2||s&&n&&s.isVector3&&n.isVector3||s&&n&&s.isMatrix3&&n.isMatrix3?s.copy(n):this[t]=n}}toJSON(e){let t=e===void 0||typeof e=="string";if(!t&&e.textures[this.uuid]!==void 0)return e.textures[this.uuid];let n={metadata:{version:4.7,type:"Texture",generator:"Texture.toJSON"},uuid:this.uuid,name:this.name,image:this.source.toJSON(e).uuid,mapping:this.mapping,channel:this.channel,repeat:[this.repeat.x,this.repeat.y],offset:[this.offset.x,this.offset.y],center:[this.center.x,this.center.y],rotation:this.rotation,wrap:[this.wrapS,this.wrapT],format:this.format,internalFormat:this.internalFormat,type:this.type,normalized:this.normalized,colorSpace:this.colorSpace,minFilter:this.minFilter,magFilter:this.magFilter,anisotropy:this.anisotropy,flipY:this.flipY,generateMipmaps:this.generateMipmaps,mipmapsAutoUpdate:this.mipmapsAutoUpdate,premultiplyAlpha:this.premultiplyAlpha,unpackAlignment:this.unpackAlignment};return Object.keys(this.userData).length>0&&(n.userData=this.userData),t||(e.textures[this.uuid]=n),n}dispose(){this.dispatchEvent({type:"dispose"})}transformUv(e){if(this.mapping!==Sa)return e;if(e.applyMatrix3(this.matrix),e.x<0||e.x>1)switch(this.wrapS){case ta:e.x=e.x-Math.floor(e.x);break;case Qi:e.x=e.x<0?0:1;break;case na:Math.abs(Math.floor(e.x)%2)===1?e.x=Math.ceil(e.x)-e.x:e.x=e.x-Math.floor(e.x);break}if(e.y<0||e.y>1)switch(this.wrapT){case ta:e.y=e.y-Math.floor(e.y);break;case Qi:e.y=e.y<0?0:1;break;case na:Math.abs(Math.floor(e.y)%2)===1?e.y=Math.ceil(e.y)-e.y:e.y=e.y-Math.floor(e.y);break}return this.flipY&&(e.y=1-e.y),e}set needsUpdate(e){e===!0&&(this.version++,this.source.needsUpdate=!0)}set needsPMREMUpdate(e){e===!0&&this.pmremVersion++}};li.DEFAULT_IMAGE=null;li.DEFAULT_MAPPING=Sa;li.DEFAULT_ANISOTROPY=1;var ci=class{static{this.prototype.isVector4=!0}constructor(e=0,t=0,n=0,s=1){this.x=e,this.y=t,this.z=n,this.w=s}get width(){return this.z}set width(e){this.z=e}get height(){return this.w}set height(e){this.w=e}set(e,t,n,s){return this.x=e,this.y=t,this.z=n,this.w=s,this}setScalar(e){return this.x=e,this.y=e,this.z=e,this.w=e,this}setX(e){return this.x=e,this}setY(e){return this.y=e,this}setZ(e){return this.z=e,this}setW(e){return this.w=e,this}setComponent(e,t){switch(e){case 0:this.x=t;break;case 1:this.y=t;break;case 2:this.z=t;break;case 3:this.w=t;break;default:throw new Error("THREE.Vector4: index is out of range: "+e)}return this}getComponent(e){switch(e){case 0:return this.x;case 1:return this.y;case 2:return this.z;case 3:return this.w;default:throw new Error("THREE.Vector4: index is out of range: "+e)}}clone(){return new this.constructor(this.x,this.y,this.z,this.w)}copy(e){return this.x=e.x,this.y=e.y,this.z=e.z,this.w=e.w!==void 0?e.w:1,this}add(e){return this.x+=e.x,this.y+=e.y,this.z+=e.z,this.w+=e.w,this}addScalar(e){return this.x+=e,this.y+=e,this.z+=e,this.w+=e,this}addVectors(e,t){return this.x=e.x+t.x,this.y=e.y+t.y,this.z=e.z+t.z,this.w=e.w+t.w,this}addScaledVector(e,t){return this.x+=e.x*t,this.y+=e.y*t,this.z+=e.z*t,this.w+=e.w*t,this}sub(e){return this.x-=e.x,this.y-=e.y,this.z-=e.z,this.w-=e.w,this}subScalar(e){return this.x-=e,this.y-=e,this.z-=e,this.w-=e,this}subVectors(e,t){return this.x=e.x-t.x,this.y=e.y-t.y,this.z=e.z-t.z,this.w=e.w-t.w,this}multiply(e){return this.x*=e.x,this.y*=e.y,this.z*=e.z,this.w*=e.w,this}multiplyScalar(e){return this.x*=e,this.y*=e,this.z*=e,this.w*=e,this}applyMatrix4(e){let t=this.x,n=this.y,s=this.z,r=this.w,o=e.elements;return this.x=o[0]*t+o[4]*n+o[8]*s+o[12]*r,this.y=o[1]*t+o[5]*n+o[9]*s+o[13]*r,this.z=o[2]*t+o[6]*n+o[10]*s+o[14]*r,this.w=o[3]*t+o[7]*n+o[11]*s+o[15]*r,this}divide(e){return this.x/=e.x,this.y/=e.y,this.z/=e.z,this.w/=e.w,this}divideScalar(e){return this.multiplyScalar(1/e)}setAxisAngleFromQuaternion(e){this.w=2*Math.acos(e.w);let t=Math.sqrt(1-e.w*e.w);return t<1e-4?(this.x=1,this.y=0,this.z=0):(this.x=e.x/t,this.y=e.y/t,this.z=e.z/t),this}setAxisAngleFromRotationMatrix(e){let t,n,s,r,l=e.elements,c=l[0],u=l[4],f=l[8],h=l[1],d=l[5],p=l[9],g=l[2],m=l[6],_=l[10];if(Math.abs(u-h)<.01&&Math.abs(f-g)<.01&&Math.abs(p-m)<.01){if(Math.abs(u+h)<.1&&Math.abs(f+g)<.1&&Math.abs(p+m)<.1&&Math.abs(c+d+_-3)<.1)return this.set(1,0,0,0),this;t=Math.PI;let v=(c+1)/2,y=(d+1)/2,S=(_+1)/2,A=(u+h)/4,T=(f+g)/4,M=(p+m)/4;return v>y&&v>S?v<.01?(n=0,s=.707106781,r=.707106781):(n=Math.sqrt(v),s=A/n,r=T/n):y>S?y<.01?(n=.707106781,s=0,r=.707106781):(s=Math.sqrt(y),n=A/s,r=M/s):S<.01?(n=.707106781,s=.707106781,r=0):(r=Math.sqrt(S),n=T/r,s=M/r),this.set(n,s,r,t),this}let x=Math.sqrt((m-p)*(m-p)+(f-g)*(f-g)+(h-u)*(h-u));return Math.abs(x)<.001&&(x=1),this.x=(m-p)/x,this.y=(f-g)/x,this.z=(h-u)/x,this.w=Math.acos((c+d+_-1)/2),this}setFromMatrixPosition(e){let t=e.elements;return this.x=t[12],this.y=t[13],this.z=t[14],this.w=t[15],this}min(e){return this.x=Math.min(this.x,e.x),this.y=Math.min(this.y,e.y),this.z=Math.min(this.z,e.z),this.w=Math.min(this.w,e.w),this}max(e){return this.x=Math.max(this.x,e.x),this.y=Math.max(this.y,e.y),this.z=Math.max(this.z,e.z),this.w=Math.max(this.w,e.w),this}clamp(e,t){return this.x=Y(this.x,e.x,t.x),this.y=Y(this.y,e.y,t.y),this.z=Y(this.z,e.z,t.z),this.w=Y(this.w,e.w,t.w),this}clampScalar(e,t){return this.x=Y(this.x,e,t),this.y=Y(this.y,e,t),this.z=Y(this.z,e,t),this.w=Y(this.w,e,t),this}clampLength(e,t){let n=this.length();return this.divideScalar(n||1).multiplyScalar(Y(n,e,t))}floor(){return this.x=Math.floor(this.x),this.y=Math.floor(this.y),this.z=Math.floor(this.z),this.w=Math.floor(this.w),this}ceil(){return this.x=Math.ceil(this.x),this.y=Math.ceil(this.y),this.z=Math.ceil(this.z),this.w=Math.ceil(this.w),this}round(){return this.x=Math.round(this.x),this.y=Math.round(this.y),this.z=Math.round(this.z),this.w=Math.round(this.w),this}roundToZero(){return this.x=Math.trunc(this.x),this.y=Math.trunc(this.y),this.z=Math.trunc(this.z),this.w=Math.trunc(this.w),this}negate(){return this.x=-this.x,this.y=-this.y,this.z=-this.z,this.w=-this.w,this}dot(e){return this.x*e.x+this.y*e.y+this.z*e.z+this.w*e.w}lengthSq(){return this.x*this.x+this.y*this.y+this.z*this.z+this.w*this.w}length(){return Math.sqrt(this.x*this.x+this.y*this.y+this.z*this.z+this.w*this.w)}manhattanLength(){return Math.abs(this.x)+Math.abs(this.y)+Math.abs(this.z)+Math.abs(this.w)}normalize(){return this.divideScalar(this.length()||1)}setLength(e){return this.normalize().multiplyScalar(e)}lerp(e,t){return this.x+=(e.x-this.x)*t,this.y+=(e.y-this.y)*t,this.z+=(e.z-this.z)*t,this.w+=(e.w-this.w)*t,this}lerpVectors(e,t,n){return this.x=e.x+(t.x-e.x)*n,this.y=e.y+(t.y-e.y)*n,this.z=e.z+(t.z-e.z)*n,this.w=e.w+(t.w-e.w)*n,this}equals(e){return e.x===this.x&&e.y===this.y&&e.z===this.z&&e.w===this.w}fromArray(e,t=0){return this.x=e[t],this.y=e[t+1],this.z=e[t+2],this.w=e[t+3],this}toArray(e=[],t=0){return e[t]=this.x,e[t+1]=this.y,e[t+2]=this.z,e[t+3]=this.w,e}fromBufferAttribute(e,t){return this.x=e.getX(t),this.y=e.getY(t),this.z=e.getZ(t),this.w=e.getW(t),this}random(){return this.x=Math.random(),this.y=Math.random(),this.z=Math.random(),this.w=Math.random(),this}*[Symbol.iterator](){yield this.x,yield this.y,yield this.z,yield this.w}};var he=class i{static{this.prototype.isMatrix4=!0}constructor(e,t,n,s,r,o,a,l,c,u,f,h,d,p,g,m){this.elements=[1,0,0,0,0,1,0,0,0,0,1,0,0,0,0,1],e!==void 0&&this.set(e,t,n,s,r,o,a,l,c,u,f,h,d,p,g,m)}set(e,t,n,s,r,o,a,l,c,u,f,h,d,p,g,m){let _=this.elements;return _[0]=e,_[4]=t,_[8]=n,_[12]=s,_[1]=r,_[5]=o,_[9]=a,_[13]=l,_[2]=c,_[6]=u,_[10]=f,_[14]=h,_[3]=d,_[7]=p,_[11]=g,_[15]=m,this}identity(){return this.set(1,0,0,0,0,1,0,0,0,0,1,0,0,0,0,1),this}clone(){return new i().fromArray(this.elements)}copy(e){let t=this.elements,n=e.elements;return t[0]=n[0],t[1]=n[1],t[2]=n[2],t[3]=n[3],t[4]=n[4],t[5]=n[5],t[6]=n[6],t[7]=n[7],t[8]=n[8],t[9]=n[9],t[10]=n[10],t[11]=n[11],t[12]=n[12],t[13]=n[13],t[14]=n[14],t[15]=n[15],this}copyPosition(e){let t=this.elements,n=e.elements;return t[12]=n[12],t[13]=n[13],t[14]=n[14],this}setFromMatrix3(e){let t=e.elements;return this.set(t[0],t[3],t[6],0,t[1],t[4],t[7],0,t[2],t[5],t[8],0,0,0,0,1),this}extractBasis(e,t,n){return this.determinantAffine()===0?(e.set(1,0,0),t.set(0,1,0),n.set(0,0,1),this):(e.setFromMatrixColumn(this,0),t.setFromMatrixColumn(this,1),n.setFromMatrixColumn(this,2),this)}makeBasis(e,t,n){return this.set(e.x,t.x,n.x,0,e.y,t.y,n.y,0,e.z,t.z,n.z,0,0,0,0,1),this}extractRotation(e){if(e.determinantAffine()===0)return this.identity();let t=this.elements,n=e.elements,s=1/$n.setFromMatrixColumn(e,0).length(),r=1/$n.setFromMatrixColumn(e,1).length(),o=1/$n.setFromMatrixColumn(e,2).length();return t[0]=n[0]*s,t[1]=n[1]*s,t[2]=n[2]*s,t[3]=0,t[4]=n[4]*r,t[5]=n[5]*r,t[6]=n[6]*r,t[7]=0,t[8]=n[8]*o,t[9]=n[9]*o,t[10]=n[10]*o,t[11]=0,t[12]=0,t[13]=0,t[14]=0,t[15]=1,this}makeRotationFromEuler(e){let t=this.elements,n=e.x,s=e.y,r=e.z,o=Math.cos(n),a=Math.sin(n),l=Math.cos(s),c=Math.sin(s),u=Math.cos(r),f=Math.sin(r);if(e.order==="XYZ"){let h=o*u,d=o*f,p=a*u,g=a*f;t[0]=l*u,t[4]=-l*f,t[8]=c,t[1]=d+p*c,t[5]=h-g*c,t[9]=-a*l,t[2]=g-h*c,t[6]=p+d*c,t[10]=o*l}else if(e.order==="YXZ"){let h=l*u,d=l*f,p=c*u,g=c*f;t[0]=h+g*a,t[4]=p*a-d,t[8]=o*c,t[1]=o*f,t[5]=o*u,t[9]=-a,t[2]=d*a-p,t[6]=g+h*a,t[10]=o*l}else if(e.order==="ZXY"){let h=l*u,d=l*f,p=c*u,g=c*f;t[0]=h-g*a,t[4]=-o*f,t[8]=p+d*a,t[1]=d+p*a,t[5]=o*u,t[9]=g-h*a,t[2]=-o*c,t[6]=a,t[10]=o*l}else if(e.order==="ZYX"){let h=o*u,d=o*f,p=a*u,g=a*f;t[0]=l*u,t[4]=p*c-d,t[8]=h*c+g,t[1]=l*f,t[5]=g*c+h,t[9]=d*c-p,t[2]=-c,t[6]=a*l,t[10]=o*l}else if(e.order==="YZX"){let h=o*l,d=o*c,p=a*l,g=a*c;t[0]=l*u,t[4]=g-h*f,t[8]=p*f+d,t[1]=f,t[5]=o*u,t[9]=-a*u,t[2]=-c*u,t[6]=d*f+p,t[10]=h-g*f}else if(e.order==="XZY"){let h=o*l,d=o*c,p=a*l,g=a*c;t[0]=l*u,t[4]=-f,t[8]=c*u,t[1]=h*f+g,t[5]=o*u,t[9]=d*f-p,t[2]=p*f-d,t[6]=a*u,t[10]=g*f+h}return t[3]=0,t[7]=0,t[11]=0,t[12]=0,t[13]=0,t[14]=0,t[15]=1,this}makeRotationFromQuaternion(e){return this.compose(hp,e,fp)}lookAt(e,t,n){let s=this.elements;return Ye.subVectors(e,t),Ye.lengthSq()===0&&(Ye.z=1),Ye.normalize(),Yt.crossVectors(n,Ye),Yt.lengthSq()===0&&(Math.abs(n.z)===1?Ye.x+=1e-4:Ye.z+=1e-4,Ye.normalize(),Yt.crossVectors(n,Ye)),Yt.normalize(),zs.crossVectors(Ye,Yt),s[0]=Yt.x,s[4]=zs.x,s[8]=Ye.x,s[1]=Yt.y,s[5]=zs.y,s[9]=Ye.y,s[2]=Yt.z,s[6]=zs.z,s[10]=Ye.z,this}multiply(e){return this.multiplyMatrices(this,e)}premultiply(e){return this.multiplyMatrices(e,this)}multiplyMatrices(e,t){let n=e.elements,s=t.elements,r=this.elements,o=n[0],a=n[4],l=n[8],c=n[12],u=n[1],f=n[5],h=n[9],d=n[13],p=n[2],g=n[6],m=n[10],_=n[14],x=n[3],v=n[7],y=n[11],S=n[15],A=s[0],T=s[4],M=s[8],E=s[12],w=s[1],P=s[5],R=s[9],C=s[13],N=s[2],I=s[6],L=s[10],U=s[14],F=s[3],D=s[7],O=s[11],B=s[15];return r[0]=o*A+a*w+l*N+c*F,r[4]=o*T+a*P+l*I+c*D,r[8]=o*M+a*R+l*L+c*O,r[12]=o*E+a*C+l*U+c*B,r[1]=u*A+f*w+h*N+d*F,r[5]=u*T+f*P+h*I+d*D,r[9]=u*M+f*R+h*L+d*O,r[13]=u*E+f*C+h*U+d*B,r[2]=p*A+g*w+m*N+_*F,r[6]=p*T+g*P+m*I+_*D,r[10]=p*M+g*R+m*L+_*O,r[14]=p*E+g*C+m*U+_*B,r[3]=x*A+v*w+y*N+S*F,r[7]=x*T+v*P+y*I+S*D,r[11]=x*M+v*R+y*L+S*O,r[15]=x*E+v*C+y*U+S*B,this}multiplyScalar(e){let t=this.elements;return t[0]*=e,t[4]*=e,t[8]*=e,t[12]*=e,t[1]*=e,t[5]*=e,t[9]*=e,t[13]*=e,t[2]*=e,t[6]*=e,t[10]*=e,t[14]*=e,t[3]*=e,t[7]*=e,t[11]*=e,t[15]*=e,this}determinant(){let e=this.elements,t=e[0],n=e[4],s=e[8],r=e[12],o=e[1],a=e[5],l=e[9],c=e[13],u=e[2],f=e[6],h=e[10],d=e[14],p=e[3],g=e[7],m=e[11],_=e[15],x=l*d-c*h,v=a*d-c*f,y=a*h-l*f,S=o*d-c*u,A=o*h-l*u,T=o*f-a*u;return t*(g*x-m*v+_*y)-n*(p*x-m*S+_*A)+s*(p*v-g*S+_*T)-r*(p*y-g*A+m*T)}determinantAffine(){let e=this.elements,t=e[0],n=e[4],s=e[8],r=e[1],o=e[5],a=e[9],l=e[2],c=e[6],u=e[10];return t*(o*u-a*c)-n*(r*u-a*l)+s*(r*c-o*l)}transpose(){let e=this.elements,t;return t=e[1],e[1]=e[4],e[4]=t,t=e[2],e[2]=e[8],e[8]=t,t=e[6],e[6]=e[9],e[9]=t,t=e[3],e[3]=e[12],e[12]=t,t=e[7],e[7]=e[13],e[13]=t,t=e[11],e[11]=e[14],e[14]=t,this}setPosition(e,t,n){let s=this.elements;return e.isVector3?(s[12]=e.x,s[13]=e.y,s[14]=e.z):(s[12]=e,s[13]=t,s[14]=n),this}invert(){let e=this.elements,t=e[0],n=e[1],s=e[2],r=e[3],o=e[4],a=e[5],l=e[6],c=e[7],u=e[8],f=e[9],h=e[10],d=e[11],p=e[12],g=e[13],m=e[14],_=e[15],x=t*a-n*o,v=t*l-s*o,y=t*c-r*o,S=n*l-s*a,A=n*c-r*a,T=s*c-r*l,M=u*g-f*p,E=u*m-h*p,w=u*_-d*p,P=f*m-h*g,R=f*_-d*g,C=h*_-d*m,N=x*C-v*R+y*P+S*w-A*E+T*M;if(N===0)return this.set(0,0,0,0,0,0,0,0,0,0,0,0,0,0,0,0);let I=1/N;return e[0]=(a*C-l*R+c*P)*I,e[1]=(s*R-n*C-r*P)*I,e[2]=(g*T-m*A+_*S)*I,e[3]=(h*A-f*T-d*S)*I,e[4]=(l*w-o*C-c*E)*I,e[5]=(t*C-s*w+r*E)*I,e[6]=(m*y-p*T-_*v)*I,e[7]=(u*T-h*y+d*v)*I,e[8]=(o*R-a*w+c*M)*I,e[9]=(n*w-t*R-r*M)*I,e[10]=(p*A-g*y+_*x)*I,e[11]=(f*y-u*A-d*x)*I,e[12]=(a*E-o*P-l*M)*I,e[13]=(t*P-n*E+s*M)*I,e[14]=(g*v-p*S-m*x)*I,e[15]=(u*S-f*v+h*x)*I,this}scale(e){let t=this.elements,n=e.x,s=e.y,r=e.z;return t[0]*=n,t[4]*=s,t[8]*=r,t[1]*=n,t[5]*=s,t[9]*=r,t[2]*=n,t[6]*=s,t[10]*=r,t[3]*=n,t[7]*=s,t[11]*=r,this}getMaxScaleOnAxis(){let e=this.elements,t=e[0]*e[0]+e[1]*e[1]+e[2]*e[2],n=e[4]*e[4]+e[5]*e[5]+e[6]*e[6],s=e[8]*e[8]+e[9]*e[9]+e[10]*e[10];return Math.sqrt(Math.max(t,n,s))}makeTranslation(e,t,n){return e.isVector3?this.set(1,0,0,e.x,0,1,0,e.y,0,0,1,e.z,0,0,0,1):this.set(1,0,0,e,0,1,0,t,0,0,1,n,0,0,0,1),this}makeRotationX(e){let t=Math.cos(e),n=Math.sin(e);return this.set(1,0,0,0,0,t,-n,0,0,n,t,0,0,0,0,1),this}makeRotationY(e){let t=Math.cos(e),n=Math.sin(e);return this.set(t,0,n,0,0,1,0,0,-n,0,t,0,0,0,0,1),this}makeRotationZ(e){let t=Math.cos(e),n=Math.sin(e);return this.set(t,-n,0,0,n,t,0,0,0,0,1,0,0,0,0,1),this}makeRotationAxis(e,t){let n=Math.cos(t),s=Math.sin(t),r=1-n,o=e.x,a=e.y,l=e.z,c=r*o,u=r*a;return this.set(c*o+n,c*a-s*l,c*l+s*a,0,c*a+s*l,u*a+n,u*l-s*o,0,c*l-s*a,u*l+s*o,r*l*l+n,0,0,0,0,1),this}makeScale(e,t,n){return this.set(e,0,0,0,0,t,0,0,0,0,n,0,0,0,0,1),this}makeShear(e,t,n,s,r,o){return this.set(1,n,r,0,e,1,o,0,t,s,1,0,0,0,0,1),this}compose(e,t,n){let s=this.elements,r=t._x,o=t._y,a=t._z,l=t._w,c=r+r,u=o+o,f=a+a,h=r*c,d=r*u,p=r*f,g=o*u,m=o*f,_=a*f,x=l*c,v=l*u,y=l*f,S=n.x,A=n.y,T=n.z;return s[0]=(1-(g+_))*S,s[1]=(d+y)*S,s[2]=(p-v)*S,s[3]=0,s[4]=(d-y)*A,s[5]=(1-(h+_))*A,s[6]=(m+x)*A,s[7]=0,s[8]=(p+v)*T,s[9]=(m-x)*T,s[10]=(1-(h+g))*T,s[11]=0,s[12]=e.x,s[13]=e.y,s[14]=e.z,s[15]=1,this}decompose(e,t,n){let s=this.elements;e.x=s[12],e.y=s[13],e.z=s[14];let r=this.determinantAffine();if(r===0)return n.set(1,1,1),t.identity(),this;let o=$n.set(s[0],s[1],s[2]).length(),a=$n.set(s[4],s[5],s[6]).length(),l=$n.set(s[8],s[9],s[10]).length();r<0&&(o=-o),ut.copy(this);let c=1/o,u=1/a,f=1/l;return ut.elements[0]*=c,ut.elements[1]*=c,ut.elements[2]*=c,ut.elements[4]*=u,ut.elements[5]*=u,ut.elements[6]*=u,ut.elements[8]*=f,ut.elements[9]*=f,ut.elements[10]*=f,t.setFromRotationMatrix(ut),n.x=o,n.y=a,n.z=l,this}makePerspective(e,t,n,s,r,o,a=es,l=!1){let c=this.elements,u=2*r/(t-e),f=2*r/(n-s),h=(t+e)/(t-e),d=(n+s)/(n-s),p,g;if(l)p=r/(o-r),g=o*r/(o-r);else if(a===es)p=-(o+r)/(o-r),g=-2*o*r/(o-r);else if(a===ca)p=-o/(o-r),g=-o*r/(o-r);else throw new Error("THREE.Matrix4.makePerspective(): Invalid coordinate system: "+a);return c[0]=u,c[4]=0,c[8]=h,c[12]=0,c[1]=0,c[5]=f,c[9]=d,c[13]=0,c[2]=0,c[6]=0,c[10]=p,c[14]=g,c[3]=0,c[7]=0,c[11]=-1,c[15]=0,this}makeOrthographic(e,t,n,s,r,o,a=es,l=!1){let c=this.elements,u=2/(t-e),f=2/(n-s),h=-(t+e)/(t-e),d=-(n+s)/(n-s),p,g;if(l)p=1/(o-r),g=o/(o-r);else if(a===es)p=-2/(o-r),g=-(o+r)/(o-r);else if(a===ca)p=-1/(o-r),g=-r/(o-r);else throw new Error("THREE.Matrix4.makeOrthographic(): Invalid coordinate system: "+a);return c[0]=u,c[4]=0,c[8]=0,c[12]=h,c[1]=0,c[5]=f,c[9]=0,c[13]=d,c[2]=0,c[6]=0,c[10]=p,c[14]=g,c[3]=0,c[7]=0,c[11]=0,c[15]=1,this}equals(e){let t=this.elements,n=e.elements;for(let s=0;s<16;s++)if(t[s]!==n[s])return!1;return!0}fromArray(e,t=0){for(let n=0;n<16;n++)this.elements[n]=e[n+t];return this}toArray(e=[],t=0){let n=this.elements;return e[t]=n[0],e[t+1]=n[1],e[t+2]=n[2],e[t+3]=n[3],e[t+4]=n[4],e[t+5]=n[5],e[t+6]=n[6],e[t+7]=n[7],e[t+8]=n[8],e[t+9]=n[9],e[t+10]=n[10],e[t+11]=n[11],e[t+12]=n[12],e[t+13]=n[13],e[t+14]=n[14],e[t+15]=n[15],e}},$n=new b,ut=new he,hp=new b(0,0,0),fp=new b(1,1,1),Yt=new b,zs=new b,Ye=new b,Bc=new he,kc=new Bt,is=class i{constructor(e=0,t=0,n=0,s=i.DEFAULT_ORDER){this.isEuler=!0,this._x=e,this._y=t,this._z=n,this._order=s}get x(){return this._x}set x(e){this._x=e,this._onChangeCallback()}get y(){return this._y}set y(e){this._y=e,this._onChangeCallback()}get z(){return this._z}set z(e){this._z=e,this._onChangeCallback()}get order(){return this._order}set order(e){this._order=e,this._onChangeCallback()}set(e,t,n,s=this._order){return this._x=e,this._y=t,this._z=n,this._order=s,this._onChangeCallback(),this}clone(){return new this.constructor(this._x,this._y,this._z,this._order)}copy(e){return this._x=e._x,this._y=e._y,this._z=e._z,this._order=e._order,this._onChangeCallback(),this}setFromRotationMatrix(e,t=this._order,n=!0){let s=e.elements,r=s[0],o=s[4],a=s[8],l=s[1],c=s[5],u=s[9],f=s[2],h=s[6],d=s[10];switch(t){case"XYZ":this._y=Math.asin(Y(a,-1,1)),Math.abs(a)<.9999999?(this._x=Math.atan2(-u,d),this._z=Math.atan2(-o,r)):(this._x=Math.atan2(h,c),this._z=0);break;case"YXZ":this._x=Math.asin(-Y(u,-1,1)),Math.abs(u)<.9999999?(this._y=Math.atan2(a,d),this._z=Math.atan2(l,c)):(this._y=Math.atan2(-f,r),this._z=0);break;case"ZXY":this._x=Math.asin(Y(h,-1,1)),Math.abs(h)<.9999999?(this._y=Math.atan2(-f,d),this._z=Math.atan2(-o,c)):(this._y=0,this._z=Math.atan2(l,r));break;case"ZYX":this._y=Math.asin(-Y(f,-1,1)),Math.abs(f)<.9999999?(this._x=Math.atan2(h,d),this._z=Math.atan2(l,r)):(this._x=0,this._z=Math.atan2(-o,c));break;case"YZX":this._z=Math.asin(Y(l,-1,1)),Math.abs(l)<.9999999?(this._x=Math.atan2(-u,c),this._y=Math.atan2(-f,r)):(this._x=0,this._y=Math.atan2(a,d));break;case"XZY":this._z=Math.asin(-Y(o,-1,1)),Math.abs(o)<.9999999?(this._x=Math.atan2(h,c),this._y=Math.atan2(a,r)):(this._x=Math.atan2(-u,d),this._y=0);break;default:be("Euler: .setFromRotationMatrix() encountered an unknown order: "+t)}return this._order=t,n===!0&&this._onChangeCallback(),this}setFromQuaternion(e,t,n){return Bc.makeRotationFromQuaternion(e),this.setFromRotationMatrix(Bc,t,n)}setFromVector3(e,t=this._order){return this.set(e.x,e.y,e.z,t)}reorder(e){return kc.setFromEuler(this),this.setFromQuaternion(kc,e)}equals(e){return e._x===this._x&&e._y===this._y&&e._z===this._z&&e._order===this._order}fromArray(e){return this._x=e[0],this._y=e[1],this._z=e[2],e[3]!==void 0&&(this._order=e[3]),this._onChangeCallback(),this}toArray(e=[],t=0){return e[t]=this._x,e[t+1]=this._y,e[t+2]=this._z,e[t+3]=this._order,e}_onChange(e){return this._onChangeCallback=e,this}_onChangeCallback(){}*[Symbol.iterator](){yield this._x,yield this._y,yield this._z,yield this._order}};is.DEFAULT_ORDER="XYZ";var sr=class{constructor(){this.mask=1}set(e){this.mask=(1<<e|0)>>>0}enable(e){this.mask|=1<<e|0}enableAll(){this.mask=-1}toggle(e){this.mask^=1<<e|0}disable(e){this.mask&=~(1<<e|0)}disableAll(){this.mask=0}test(e){return(this.mask&e.mask)!==0}isEnabled(e){return(this.mask&(1<<e|0))!==0}},dp=0,zc=new b,Jn=new Bt,Nt=new he,Vs=new b,$i=new b,pp=new b,mp=new Bt,Vc=new b(1,0,0),Hc=new b(0,1,0),Gc=new b(0,0,1),Wc={type:"added"},gp={type:"removed"},Kn={type:"childadded",child:null},No={type:"childremoved",child:null},Mn=class i extends Sn{constructor(){super(),this.isObject3D=!0,Object.defineProperty(this,"id",{value:dp++}),this.uuid=rs(),this.name="",this.type="Object3D",this.parent=null,this.children=[],this.up=i.DEFAULT_UP.clone();let e=new b,t=new is,n=new Bt,s=new b(1,1,1);function r(){n.setFromEuler(t,!1)}function o(){t.setFromQuaternion(n,void 0,!1)}t._onChange(r),n._onChange(o),Object.defineProperties(this,{position:{configurable:!0,enumerable:!0,value:e},rotation:{configurable:!0,enumerable:!0,value:t},quaternion:{configurable:!0,enumerable:!0,value:n},scale:{configurable:!0,enumerable:!0,value:s},modelViewMatrix:{value:new he},normalMatrix:{value:new X}}),this.matrix=new he,this.matrixWorld=new he,this.matrixAutoUpdate=i.DEFAULT_MATRIX_AUTO_UPDATE,this.matrixWorldAutoUpdate=i.DEFAULT_MATRIX_WORLD_AUTO_UPDATE,this.matrixWorldNeedsUpdate=!1,this.layers=new sr,this.visible=!0,this.castShadow=!1,this.receiveShadow=!1,this.frustumCulled=!0,this.renderOrder=0,this.animations=[],this.customDepthMaterial=void 0,this.customDistanceMaterial=void 0,this.static=!1,this.userData={},this.pivot=null}onBeforeShadow(){}onAfterShadow(){}onBeforeRender(){}onAfterRender(){}applyMatrix4(e){this.matrixAutoUpdate&&this.updateMatrix(),this.matrix.premultiply(e),this.matrix.decompose(this.position,this.quaternion,this.scale),this.pivot!==null&&this.position.copy(this.pivot).applyMatrix4(this.matrix).sub(this.pivot)}applyQuaternion(e){return this.quaternion.premultiply(e),this}setRotationFromAxisAngle(e,t){this.quaternion.setFromAxisAngle(e,t)}setRotationFromEuler(e){this.quaternion.setFromEuler(e,!0)}setRotationFromMatrix(e){this.quaternion.setFromRotationMatrix(e)}setRotationFromQuaternion(e){this.quaternion.copy(e)}rotateOnAxis(e,t){return Jn.setFromAxisAngle(e,t),this.quaternion.multiply(Jn),this}rotateOnWorldAxis(e,t){return Jn.setFromAxisAngle(e,t),this.quaternion.premultiply(Jn),this}rotateX(e){return this.rotateOnAxis(Vc,e)}rotateY(e){return this.rotateOnAxis(Hc,e)}rotateZ(e){return this.rotateOnAxis(Gc,e)}translateOnAxis(e,t){return zc.copy(e).applyQuaternion(this.quaternion),this.position.add(zc.multiplyScalar(t)),this}translateX(e){return this.translateOnAxis(Vc,e)}translateY(e){return this.translateOnAxis(Hc,e)}translateZ(e){return this.translateOnAxis(Gc,e)}localToWorld(e){return this.updateWorldMatrix(!0,!1),e.applyMatrix4(this.matrixWorld)}worldToLocal(e){return this.updateWorldMatrix(!0,!1),e.applyMatrix4(Nt.copy(this.matrixWorld).invert())}lookAt(e,t,n){e.isVector3?Vs.copy(e):Vs.set(e,t,n);let s=this.parent;this.updateWorldMatrix(!0,!1),$i.setFromMatrixPosition(this.matrixWorld),this.isCamera||this.isLight?Nt.lookAt($i,Vs,this.up):Nt.lookAt(Vs,$i,this.up),this.quaternion.setFromRotationMatrix(Nt),s&&(Nt.extractRotation(s.matrixWorld),Jn.setFromRotationMatrix(Nt),this.quaternion.premultiply(Jn.invert()))}add(e){if(arguments.length>1){for(let t=0;t<arguments.length;t++)this.add(arguments[t]);return this}return e===this?(pe("Object3D.add: object can't be added as a child of itself.",e),this):(e&&e.isObject3D?(e.removeFromParent(),e.parent=this,this.children.push(e),e.dispatchEvent(Wc),Kn.child=e,this.dispatchEvent(Kn),Kn.child=null):pe("Object3D.add: object not an instance of THREE.Object3D.",e),this)}remove(e){if(arguments.length>1){for(let n=0;n<arguments.length;n++)this.remove(arguments[n]);return this}let t=this.children.indexOf(e);return t!==-1&&(e.parent=null,this.children.splice(t,1),e.dispatchEvent(gp),No.child=e,this.dispatchEvent(No),No.child=null),this}removeFromParent(){let e=this.parent;return e!==null&&e.remove(this),this}clear(){return this.remove(...this.children)}attach(e){return this.updateWorldMatrix(!0,!1),Nt.copy(this.matrixWorld).invert(),e.parent!==null&&(e.parent.updateWorldMatrix(!0,!1),Nt.multiply(e.parent.matrixWorld)),e.applyMatrix4(Nt),e.removeFromParent(),e.parent=this,this.children.push(e),e.updateWorldMatrix(!1,!0),e.dispatchEvent(Wc),Kn.child=e,this.dispatchEvent(Kn),Kn.child=null,this}getObjectById(e){return this.getObjectByProperty("id",e)}getObjectByName(e){return this.getObjectByProperty("name",e)}getObjectByProperty(e,t){if(this[e]===t)return this;for(let n=0,s=this.children.length;n<s;n++){let o=this.children[n].getObjectByProperty(e,t);if(o!==void 0)return o}}getObjectsByProperty(e,t,n=[]){this[e]===t&&n.push(this);let s=this.children;for(let r=0,o=s.length;r<o;r++)s[r].getObjectsByProperty(e,t,n);return n}getWorldPosition(e){return this.updateWorldMatrix(!0,!1),e.setFromMatrixPosition(this.matrixWorld)}getWorldQuaternion(e){return this.updateWorldMatrix(!0,!1),this.matrixWorld.decompose($i,e,pp),e}getWorldScale(e){return this.updateWorldMatrix(!0,!1),this.matrixWorld.decompose($i,mp,e),e}getWorldDirection(e){this.updateWorldMatrix(!0,!1);let t=this.matrixWorld.elements;return e.set(t[8],t[9],t[10]).normalize()}raycast(){}intersectsFrustum(){return!0}traverse(e){e(this);let t=this.children;for(let n=0,s=t.length;n<s;n++)t[n].traverse(e)}traverseVisible(e){if(this.visible===!1)return;e(this);let t=this.children;for(let n=0,s=t.length;n<s;n++)t[n].traverseVisible(e)}traverseAncestors(e){let t=this.parent;t!==null&&(e(t),t.traverseAncestors(e))}updateMatrix(){this.matrix.compose(this.position,this.quaternion,this.scale);let e=this.pivot;if(e!==null){let t=e.x,n=e.y,s=e.z,r=this.matrix.elements;r[12]+=t-r[0]*t-r[4]*n-r[8]*s,r[13]+=n-r[1]*t-r[5]*n-r[9]*s,r[14]+=s-r[2]*t-r[6]*n-r[10]*s}this.matrixWorldNeedsUpdate=!0}updateMatrixWorld(e){this.matrixAutoUpdate&&this.updateMatrix(),(this.matrixWorldNeedsUpdate||e)&&(this.matrixWorldAutoUpdate===!0&&(this.parent===null?this.matrixWorld.copy(this.matrix):this.matrixWorld.multiplyMatrices(this.parent.matrixWorld,this.matrix)),this.matrixWorldNeedsUpdate=!1,e=!0);let t=this.children;for(let n=0,s=t.length;n<s;n++)t[n].updateMatrixWorld(e)}updateWorldMatrix(e,t,n=!1){let s=this.parent;if(e===!0&&s!==null&&s.updateWorldMatrix(!0,!1),this.matrixAutoUpdate&&this.updateMatrix(),(this.matrixWorldNeedsUpdate||n)&&(this.matrixWorldAutoUpdate===!0&&(this.parent===null?this.matrixWorld.copy(this.matrix):this.matrixWorld.multiplyMatrices(this.parent.matrixWorld,this.matrix)),this.matrixWorldNeedsUpdate=!1,n=!0),t===!0){let r=this.children;for(let o=0,a=r.length;o<a;o++)r[o].updateWorldMatrix(!1,!0,n)}}toJSON(e){let t=e===void 0||typeof e=="string",n={};t&&(e={geometries:{},materials:{},textures:{},images:{},shapes:{},skeletons:{},animations:{},nodes:{}},n.metadata={version:4.7,type:"Object",generator:"Object3D.toJSON"});let s={};s.uuid=this.uuid,s.type=this.type,s.name=this.name,s.castShadow=this.castShadow,s.receiveShadow=this.receiveShadow,s.visible=this.visible,s.frustumCulled=this.frustumCulled,s.renderOrder=this.renderOrder,s.static=this.static,s.matrixAutoUpdate=this.matrixAutoUpdate,Object.keys(this.userData).length>0&&(s.userData=this.userData),s.layers=this.layers.mask,s.matrix=this.matrix.toArray(),s.up=this.up.toArray(),this.pivot!==null&&(s.pivot=this.pivot.toArray()),this.morphTargetDictionary!==void 0&&(s.morphTargetDictionary=Object.assign({},this.morphTargetDictionary)),this.morphTargetInfluences!==void 0&&(s.morphTargetInfluences=this.morphTargetInfluences.slice()),this.isInstancedMesh&&(s.type="InstancedMesh",s.count=this.count,s.instanceMatrix=this.instanceMatrix.toJSON(),this.instanceColor!==null&&(s.instanceColor=this.instanceColor.toJSON())),this.isBatchedMesh&&(s.type="BatchedMesh",s.perObjectFrustumCulled=this.perObjectFrustumCulled,s.sortObjects=this.sortObjects,s.drawRanges=this._drawRanges,s.reservedRanges=this._reservedRanges,s.geometryInfo=this._geometryInfo.map(a=>({...a,boundingBox:a.boundingBox?a.boundingBox.toJSON():void 0,boundingSphere:a.boundingSphere?a.boundingSphere.toJSON():void 0})),s.instanceInfo=this._instanceInfo.map(a=>({...a})),s.availableInstanceIds=this._availableInstanceIds.slice(),s.availableGeometryIds=this._availableGeometryIds.slice(),s.nextIndexStart=this._nextIndexStart,s.nextVertexStart=this._nextVertexStart,s.geometryCount=this._geometryCount,s.maxInstanceCount=this._maxInstanceCount,s.maxVertexCount=this._maxVertexCount,s.maxIndexCount=this._maxIndexCount,s.geometryInitialized=this._geometryInitialized,s.matricesTexture=this._matricesTexture.toJSON(e),s.indirectTexture=this._indirectTexture.toJSON(e),this._colorsTexture!==null&&(s.colorsTexture=this._colorsTexture.toJSON(e)),this.boundingSphere!==null&&(s.boundingSphere=this.boundingSphere.toJSON()),this.boundingBox!==null&&(s.boundingBox=this.boundingBox.toJSON()));function r(a,l){return a[l.uuid]===void 0&&(a[l.uuid]=l.toJSON(e)),l.uuid}if(this.isScene)this.background&&(this.background.isColor?s.background=this.background.toJSON():this.background.isTexture&&(s.background=this.background.toJSON(e).uuid)),this.environment&&this.environment.isTexture&&this.environment.isRenderTargetTexture!==!0&&(s.environment=this.environment.toJSON(e).uuid);else if(this.isMesh||this.isLine||this.isPoints){s.geometry=r(e.geometries,this.geometry);let a=this.geometry.parameters;if(a!==void 0&&a.shapes!==void 0){let l=a.shapes;if(Array.isArray(l))for(let c=0,u=l.length;c<u;c++){let f=l[c];r(e.shapes,f)}else r(e.shapes,l)}}if(this.isSkinnedMesh&&(s.bindMode=this.bindMode,s.bindMatrix=this.bindMatrix.toArray(),this.skeleton!==void 0&&(r(e.skeletons,this.skeleton),s.skeleton=this.skeleton.uuid)),this.material!==void 0)if(Array.isArray(this.material)){let a=[];for(let l=0,c=this.material.length;l<c;l++)a.push(r(e.materials,this.material[l]));s.material=a}else s.material=r(e.materials,this.material);if(this.children.length>0){s.children=[];for(let a=0;a<this.children.length;a++)s.children.push(this.children[a].toJSON(e).object)}if(this.animations.length>0){s.animations=[];for(let a=0;a<this.animations.length;a++){let l=this.animations[a];s.animations.push(r(e.animations,l))}}if(t){let a=o(e.geometries),l=o(e.materials),c=o(e.textures),u=o(e.images),f=o(e.shapes),h=o(e.skeletons),d=o(e.animations),p=o(e.nodes);a.length>0&&(n.geometries=a),l.length>0&&(n.materials=l),c.length>0&&(n.textures=c),u.length>0&&(n.images=u),f.length>0&&(n.shapes=f),h.length>0&&(n.skeletons=h),d.length>0&&(n.animations=d),p.length>0&&(n.nodes=p)}return n.object=s,n;function o(a){let l=[];for(let c in a){let u=a[c];delete u.metadata,l.push(u)}return l}}clone(e){return new this.constructor().copy(this,e)}copy(e,t=!0){if(this.name=e.name,this.up.copy(e.up),this.position.copy(e.position),this.rotation.order=e.rotation.order,this.quaternion.copy(e.quaternion),this.scale.copy(e.scale),this.pivot=e.pivot!==null?e.pivot.clone():null,this.matrix.copy(e.matrix),this.matrixWorld.copy(e.matrixWorld),this.matrixAutoUpdate=e.matrixAutoUpdate,this.matrixWorldAutoUpdate=e.matrixWorldAutoUpdate,this.matrixWorldNeedsUpdate=e.matrixWorldNeedsUpdate,this.layers.mask=e.layers.mask,this.visible=e.visible,this.castShadow=e.castShadow,this.receiveShadow=e.receiveShadow,this.frustumCulled=e.frustumCulled,this.renderOrder=e.renderOrder,this.static=e.static,this.animations=e.animations.slice(),this.userData=JSON.parse(JSON.stringify(e.userData)),t===!0)for(let n=0;n<e.children.length;n++){let s=e.children[n];this.add(s.clone())}return this}dispose(){this.dispatchEvent({type:"dispose"})}};Mn.DEFAULT_UP=new b(0,1,0);Mn.DEFAULT_MATRIX_AUTO_UPDATE=!0;Mn.DEFAULT_MATRIX_WORLD_AUTO_UPDATE=!0;var du={aliceblue:15792383,antiquewhite:16444375,aqua:65535,aquamarine:8388564,azure:15794175,beige:16119260,bisque:16770244,black:0,blanchedalmond:16772045,blue:255,blueviolet:9055202,brown:10824234,burlywood:14596231,cadetblue:6266528,chartreuse:8388352,chocolate:13789470,coral:16744272,cornflowerblue:6591981,cornsilk:16775388,crimson:14423100,cyan:65535,darkblue:139,darkcyan:35723,darkgoldenrod:12092939,darkgray:11119017,darkgreen:25600,darkgrey:11119017,darkkhaki:12433259,darkmagenta:9109643,darkolivegreen:5597999,darkorange:16747520,darkorchid:10040012,darkred:9109504,darksalmon:15308410,darkseagreen:9419919,darkslateblue:4734347,darkslategray:3100495,darkslategrey:3100495,darkturquoise:52945,darkviolet:9699539,deeppink:16716947,deepskyblue:49151,dimgray:6908265,dimgrey:6908265,dodgerblue:2003199,firebrick:11674146,floralwhite:16775920,forestgreen:2263842,fuchsia:16711935,gainsboro:14474460,ghostwhite:16316671,gold:16766720,goldenrod:14329120,gray:8421504,green:32768,greenyellow:11403055,grey:8421504,honeydew:15794160,hotpink:16738740,indianred:13458524,indigo:4915330,ivory:16777200,khaki:15787660,lavender:15132410,lavenderblush:16773365,lawngreen:8190976,lemonchiffon:16775885,lightblue:11393254,lightcoral:15761536,lightcyan:14745599,lightgoldenrodyellow:16448210,lightgray:13882323,lightgreen:9498256,lightgrey:13882323,lightpink:16758465,lightsalmon:16752762,lightseagreen:2142890,lightskyblue:8900346,lightslategray:7833753,lightslategrey:7833753,lightsteelblue:11584734,lightyellow:16777184,lime:65280,limegreen:3329330,linen:16445670,magenta:16711935,maroon:8388608,mediumaquamarine:6737322,mediumblue:205,mediumorchid:12211667,mediumpurple:9662683,mediumseagreen:3978097,mediumslateblue:8087790,mediumspringgreen:64154,mediumturquoise:4772300,mediumvioletred:13047173,midnightblue:1644912,mintcream:16121850,mistyrose:16770273,moccasin:16770229,navajowhite:16768685,navy:128,oldlace:16643558,olive:8421376,olivedrab:7048739,orange:16753920,orangered:16729344,orchid:14315734,palegoldenrod:15657130,palegreen:10025880,paleturquoise:11529966,palevioletred:14381203,papayawhip:16773077,peachpuff:16767673,peru:13468991,pink:16761035,plum:14524637,powderblue:11591910,purple:8388736,rebeccapurple:6697881,red:16711680,rosybrown:12357519,royalblue:4286945,saddlebrown:9127187,salmon:16416882,sandybrown:16032864,seagreen:3050327,seashell:16774638,sienna:10506797,silver:12632256,skyblue:8900331,slateblue:6970061,slategray:7372944,slategrey:7372944,snow:16775930,springgreen:65407,steelblue:4620980,tan:13808780,teal:32896,thistle:14204888,tomato:16737095,turquoise:4251856,violet:15631086,wheat:16113331,white:16777215,whitesmoke:16119285,yellow:16776960,yellowgreen:10145074},Zt={h:0,s:0,l:0},Hs={h:0,s:0,l:0};function Lo(i,e,t){return t<0&&(t+=1),t>1&&(t-=1),t<1/6?i+(e-i)*6*t:t<1/2?e:t<2/3?i+(e-i)*6*(2/3-t):i}var we=class{constructor(e,t,n){return this.isColor=!0,this.r=1,this.g=1,this.b=1,this.set(e,t,n)}set(e,t,n){if(t===void 0&&n===void 0){let s=e;s&&s.isColor?this.copy(s):typeof s=="number"?this.setHex(s):typeof s=="string"&&this.setStyle(s)}else this.setRGB(e,t,n);return this}setScalar(e){return this.r=e,this.g=e,this.b=e,this}setHex(e,t=it){return e=Math.floor(e),this.r=(e>>16&255)/255,this.g=(e>>8&255)/255,this.b=(e&255)/255,nt.colorSpaceToWorking(this,t),this}setRGB(e,t,n,s=nt.workingColorSpace){return this.r=e,this.g=t,this.b=n,nt.colorSpaceToWorking(this,s),this}setHSL(e,t,n,s=nt.workingColorSpace){if(e=Ta(e,1),t=Y(t,0,1),n=Y(n,0,1),t===0)this.r=this.g=this.b=n;else{let r=n<=.5?n*(1+t):n+t-n*t,o=2*n-r;this.r=Lo(o,r,e+1/3),this.g=Lo(o,r,e),this.b=Lo(o,r,e-1/3)}return nt.colorSpaceToWorking(this,s),this}setStyle(e,t=it){function n(r){r!==void 0&&parseFloat(r)<1&&be("Color: Alpha component of "+e+" will be ignored.")}let s;if(s=/^(\w+)\(([^\)]*)\)/.exec(e)){let r,o=s[1],a=s[2];switch(o){case"rgb":case"rgba":if(r=/^\s*(\d+)\s*,\s*(\d+)\s*,\s*(\d+)\s*(?:,\s*(\d+(?:\.\d+)?|\.\d+)\s*)?$/.exec(a))return n(r[4]),this.setRGB(Math.min(255,parseInt(r[1],10))/255,Math.min(255,parseInt(r[2],10))/255,Math.min(255,parseInt(r[3],10))/255,t);if(r=/^\s*(\d+(?:\.\d+)?|\.\d+)\%\s*,\s*(\d+(?:\.\d+)?|\.\d+)\%\s*,\s*(\d+(?:\.\d+)?|\.\d+)\%\s*(?:,\s*(\d+(?:\.\d+)?|\.\d+)\s*)?$/.exec(a))return n(r[4]),this.setRGB(Math.min(100,parseFloat(r[1]))/100,Math.min(100,parseFloat(r[2]))/100,Math.min(100,parseFloat(r[3]))/100,t);break;case"hsl":case"hsla":if(r=/^\s*([+-]?(?:\d+(?:\.\d+)?|\.\d+))\s*,\s*(\d+(?:\.\d+)?|\.\d+)\%\s*,\s*(\d+(?:\.\d+)?|\.\d+)\%\s*(?:,\s*(\d+(?:\.\d+)?|\.\d+)\s*)?$/.exec(a))return n(r[4]),this.setHSL(parseFloat(r[1])/360,parseFloat(r[2])/100,parseFloat(r[3])/100,t);break;default:be("Color: Unknown color model "+e)}}else if(s=/^\#([A-Fa-f\d]+)$/.exec(e)){let r=s[1],o=r.length;if(o===3)return this.setRGB(parseInt(r.charAt(0),16)/15,parseInt(r.charAt(1),16)/15,parseInt(r.charAt(2),16)/15,t);if(o===6)return this.setHex(parseInt(r,16),t);be("Color: Invalid hex color "+e)}else if(e&&e.length>0)return this.setColorName(e,t);return this}setColorName(e,t=it){let n=du[e.toLowerCase()];return n!==void 0?this.setHex(n,t):be("Color: Unknown color "+e),this}clone(){return new this.constructor(this.r,this.g,this.b)}copy(e){return this.r=e.r,this.g=e.g,this.b=e.b,this}copySRGBToLinear(e){return this.r=Ft(e.r),this.g=Ft(e.g),this.b=Ft(e.b),this}copyLinearToSRGB(e){return this.r=ai(e.r),this.g=ai(e.g),this.b=ai(e.b),this}convertSRGBToLinear(){return this.copySRGBToLinear(this),this}convertLinearToSRGB(){return this.copyLinearToSRGB(this),this}getHex(e=it){return nt.workingToColorSpace(De.copy(this),e),Math.round(Y(De.r*255,0,255))*65536+Math.round(Y(De.g*255,0,255))*256+Math.round(Y(De.b*255,0,255))}getHexString(e=it){return("000000"+this.getHex(e).toString(16)).slice(-6)}getHSL(e,t=nt.workingColorSpace){nt.workingToColorSpace(De.copy(this),t);let n=De.r,s=De.g,r=De.b,o=Math.max(n,s,r),a=Math.min(n,s,r),l,c,u=(a+o)/2;if(a===o)l=0,c=0;else{let f=o-a;switch(c=u<=.5?f/(o+a):f/(2-o-a),o){case n:l=(s-r)/f+(s<r?6:0);break;case s:l=(r-n)/f+2;break;case r:l=(n-s)/f+4;break}l/=6}return e.h=l,e.s=c,e.l=u,e}getRGB(e,t=nt.workingColorSpace){return nt.workingToColorSpace(De.copy(this),t),e.r=De.r,e.g=De.g,e.b=De.b,e}getStyle(e=it){nt.workingToColorSpace(De.copy(this),e);let t=De.r,n=De.g,s=De.b;return e!==it?`color(${e} ${t.toFixed(3)} ${n.toFixed(3)} ${s.toFixed(3)})`:`rgb(${Math.round(t*255)},${Math.round(n*255)},${Math.round(s*255)})`}offsetHSL(e,t,n){return this.getHSL(Zt),this.setHSL(Zt.h+e,Zt.s+t,Zt.l+n)}add(e){return this.r+=e.r,this.g+=e.g,this.b+=e.b,this}addColors(e,t){return this.r=e.r+t.r,this.g=e.g+t.g,this.b=e.b+t.b,this}addScalar(e){return this.r+=e,this.g+=e,this.b+=e,this}sub(e){return this.r=Math.max(0,this.r-e.r),this.g=Math.max(0,this.g-e.g),this.b=Math.max(0,this.b-e.b),this}multiply(e){return this.r*=e.r,this.g*=e.g,this.b*=e.b,this}multiplyScalar(e){return this.r*=e,this.g*=e,this.b*=e,this}lerp(e,t){return this.r+=(e.r-this.r)*t,this.g+=(e.g-this.g)*t,this.b+=(e.b-this.b)*t,this}lerpColors(e,t,n){return this.r=e.r+(t.r-e.r)*n,this.g=e.g+(t.g-e.g)*n,this.b=e.b+(t.b-e.b)*n,this}lerpHSL(e,t){this.getHSL(Zt),e.getHSL(Hs);let n=ts(Zt.h,Hs.h,t),s=ts(Zt.s,Hs.s,t),r=ts(Zt.l,Hs.l,t);return this.setHSL(n,s,r),this}setFromVector3(e){return this.r=e.x,this.g=e.y,this.b=e.z,this}applyMatrix3(e){let t=this.r,n=this.g,s=this.b,r=e.elements;return this.r=r[0]*t+r[3]*n+r[6]*s,this.g=r[1]*t+r[4]*n+r[7]*s,this.b=r[2]*t+r[5]*n+r[8]*s,this}equals(e){return e.r===this.r&&e.g===this.g&&e.b===this.b}fromArray(e,t=0){return this.r=e[t],this.g=e[t+1],this.b=e[t+2],this}toArray(e=[],t=0){return e[t]=this.r,e[t+1]=this.g,e[t+2]=this.b,e}fromBufferAttribute(e,t){return this.r=e.getX(t),this.g=e.getY(t),this.b=e.getZ(t),this}toJSON(){return this.getHex()}*[Symbol.iterator](){yield this.r,yield this.g,yield this.b}},De=new we;we.NAMES=du;var ht=new b,Lt=new b,Do=new b,Dt=new b,jn=new b,Qn=new b,Xc=new b,Uo=new b,Oo=new b,Fo=new b,Bo=new ci,ko=new ci,zo=new ci,dt=class i{constructor(e=new b,t=new b,n=new b){this.a=e,this.b=t,this.c=n}static getNormal(e,t,n,s){s.subVectors(n,t),ht.subVectors(e,t),s.cross(ht);let r=s.lengthSq();return r>0?s.multiplyScalar(1/Math.sqrt(r)):s.set(0,0,0)}static getBarycoord(e,t,n,s,r){ht.subVectors(s,t),Lt.subVectors(n,t),Do.subVectors(e,t);let o=ht.dot(ht),a=ht.dot(Lt),l=ht.dot(Do),c=Lt.dot(Lt),u=Lt.dot(Do),f=o*c-a*a;if(f===0)return r.set(0,0,0),null;let h=1/f,d=(c*l-a*u)*h,p=(o*u-a*l)*h;return r.set(1-d-p,p,d)}static containsPoint(e,t,n,s){return this.getBarycoord(e,t,n,s,Dt)===null?!1:Dt.x>=0&&Dt.y>=0&&Dt.x+Dt.y<=1}static getInterpolation(e,t,n,s,r,o,a,l){return this.getBarycoord(e,t,n,s,Dt)===null?(l.x=0,l.y=0,"z"in l&&(l.z=0),"w"in l&&(l.w=0),null):(l.setScalar(0),l.addScaledVector(r,Dt.x),l.addScaledVector(o,Dt.y),l.addScaledVector(a,Dt.z),l)}static getInterpolatedAttribute(e,t,n,s,r,o){return Bo.setScalar(0),ko.setScalar(0),zo.setScalar(0),Bo.fromBufferAttribute(e,t),ko.fromBufferAttribute(e,n),zo.fromBufferAttribute(e,s),o.setScalar(0),o.addScaledVector(Bo,r.x),o.addScaledVector(ko,r.y),o.addScaledVector(zo,r.z),o}static isFrontFacing(e,t,n,s){return ht.subVectors(n,t),Lt.subVectors(e,t),ht.cross(Lt).dot(s)<0}set(e,t,n){return this.a.copy(e),this.b.copy(t),this.c.copy(n),this}setFromPointsAndIndices(e,t,n,s){return this.a.copy(e[t]),this.b.copy(e[n]),this.c.copy(e[s]),this}setFromAttributeAndIndices(e,t,n,s){return this.a.fromBufferAttribute(e,t),this.b.fromBufferAttribute(e,n),this.c.fromBufferAttribute(e,s),this}clone(){return new this.constructor().copy(this)}copy(e){return this.a.copy(e.a),this.b.copy(e.b),this.c.copy(e.c),this}getArea(){return ht.subVectors(this.c,this.b),Lt.subVectors(this.a,this.b),ht.cross(Lt).length()*.5}getMidpoint(e){return e.addVectors(this.a,this.b).add(this.c).multiplyScalar(1/3)}getNormal(e){return i.getNormal(this.a,this.b,this.c,e)}getPlane(e){return e.setFromCoplanarPoints(this.a,this.b,this.c)}getBarycoord(e,t){return i.getBarycoord(e,this.a,this.b,this.c,t)}getInterpolation(e,t,n,s,r){return i.getInterpolation(e,this.a,this.b,this.c,t,n,s,r)}containsPoint(e){return i.containsPoint(e,this.a,this.b,this.c)}isFrontFacing(e){return i.isFrontFacing(this.a,this.b,this.c,e)}intersectsBox(e){return e.intersectsTriangle(this)}closestPointToPoint(e,t){let n=this.a,s=this.b,r=this.c,o,a;jn.subVectors(s,n),Qn.subVectors(r,n),Uo.subVectors(e,n);let l=jn.dot(Uo),c=Qn.dot(Uo);if(l<=0&&c<=0)return t.copy(n);Oo.subVectors(e,s);let u=jn.dot(Oo),f=Qn.dot(Oo);if(u>=0&&f<=u)return t.copy(s);let h=l*f-u*c;if(h<=0&&l>=0&&u<=0&&l-u>0)return o=l/(l-u),t.copy(n).addScaledVector(jn,o);Fo.subVectors(e,r);let d=jn.dot(Fo),p=Qn.dot(Fo);if(p>=0&&d<=p)return t.copy(r);let g=d*c-l*p;if(g<=0&&c>=0&&p<=0)return a=c/(c-p),t.copy(n).addScaledVector(Qn,a);let m=u*p-d*f;if(m<=0&&f-u>=0&&d-p>=0)return Xc.subVectors(r,s),a=(f-u)/(f-u+(d-p)),t.copy(s).addScaledVector(Xc,a);let _=1/(m+g+h);return o=g*_,a=h*_,t.copy(n).addScaledVector(jn,o).addScaledVector(Qn,a)}equals(e){return e.a.equals(this.a)&&e.b.equals(this.b)&&e.c.equals(this.c)}},J=class{constructor(e=new b(1/0,1/0,1/0),t=new b(-1/0,-1/0,-1/0)){this.isBox3=!0,this.min=e,this.max=t}set(e,t){return this.min.copy(e),this.max.copy(t),this}setFromArray(e){this.makeEmpty();for(let t=0,n=e.length;t<n;t+=3)this.expandByPoint(ft.fromArray(e,t));return this}setFromBufferAttribute(e){this.makeEmpty();for(let t=0,n=e.count;t<n;t++)this.expandByPoint(ft.fromBufferAttribute(e,t));return this}setFromPoints(e){this.makeEmpty();for(let t=0,n=e.length;t<n;t++)this.expandByPoint(e[t]);return this}setFromCenterAndSize(e,t){let n=ft.copy(t).multiplyScalar(.5);return this.min.copy(e).sub(n),this.max.copy(e).add(n),this}setFromObject(e,t=!1){return this.makeEmpty(),this.expandByObject(e,t)}clone(){return new this.constructor().copy(this)}copy(e){return this.min.copy(e.min),this.max.copy(e.max),this}makeEmpty(){return this.min.x=this.min.y=this.min.z=1/0,this.max.x=this.max.y=this.max.z=-1/0,this}isEmpty(){return this.max.x<this.min.x||this.max.y<this.min.y||this.max.z<this.min.z}getCenter(e){return this.isEmpty()?e.set(0,0,0):e.addVectors(this.min,this.max).multiplyScalar(.5)}getSize(e){return this.isEmpty()?e.set(0,0,0):e.subVectors(this.max,this.min)}expandByPoint(e){return this.min.min(e),this.max.max(e),this}expandByVector(e){return this.min.sub(e),this.max.add(e),this}expandByScalar(e){return this.min.addScalar(-e),this.max.addScalar(e),this}expandByObject(e,t=!1){e.updateWorldMatrix(!1,!1);let n=e.geometry;if(n!==void 0){let r=n.getAttribute("position");if(t===!0&&r!==void 0&&e.isInstancedMesh!==!0&&e.isBatchedMesh!==!0)for(let o=0,a=r.count;o<a;o++)e.isMesh===!0?e.getVertexPosition(o,ft):ft.fromBufferAttribute(r,o),ft.applyMatrix4(e.matrixWorld),this.expandByPoint(ft);else e.boundingBox!==void 0?(e.boundingBox===null&&e.computeBoundingBox(),Gs.copy(e.boundingBox)):(n.boundingBox===null&&n.computeBoundingBox(),Gs.copy(n.boundingBox)),Gs.applyMatrix4(e.matrixWorld),this.union(Gs)}let s=e.children;for(let r=0,o=s.length;r<o;r++)this.expandByObject(s[r],t);return this}containsPoint(e){return e.x>=this.min.x&&e.x<=this.max.x&&e.y>=this.min.y&&e.y<=this.max.y&&e.z>=this.min.z&&e.z<=this.max.z}containsBox(e){return this.min.x<=e.min.x&&e.max.x<=this.max.x&&this.min.y<=e.min.y&&e.max.y<=this.max.y&&this.min.z<=e.min.z&&e.max.z<=this.max.z}getParameter(e,t){return t.set((e.x-this.min.x)/(this.max.x-this.min.x),(e.y-this.min.y)/(this.max.y-this.min.y),(e.z-this.min.z)/(this.max.z-this.min.z))}intersectsBox(e){return e.max.x>=this.min.x&&e.min.x<=this.max.x&&e.max.y>=this.min.y&&e.min.y<=this.max.y&&e.max.z>=this.min.z&&e.min.z<=this.max.z}intersectsSphere(e){return this.clampPoint(e.center,ft),ft.distanceToSquared(e.center)<=e.radius*e.radius}intersectsPlane(e){let t,n;return e.normal.x>0?(t=e.normal.x*this.min.x,n=e.normal.x*this.max.x):(t=e.normal.x*this.max.x,n=e.normal.x*this.min.x),e.normal.y>0?(t+=e.normal.y*this.min.y,n+=e.normal.y*this.max.y):(t+=e.normal.y*this.max.y,n+=e.normal.y*this.min.y),e.normal.z>0?(t+=e.normal.z*this.min.z,n+=e.normal.z*this.max.z):(t+=e.normal.z*this.max.z,n+=e.normal.z*this.min.z),t<=-e.constant&&n>=-e.constant}intersectsTriangle(e){if(this.isEmpty())return!1;this.getCenter(Ji),Ws.subVectors(this.max,Ji),ei.subVectors(e.a,Ji),ti.subVectors(e.b,Ji),ni.subVectors(e.c,Ji),$t.subVectors(ti,ei),Jt.subVectors(ni,ti),yn.subVectors(ei,ni);let t=[0,-$t.z,$t.y,0,-Jt.z,Jt.y,0,-yn.z,yn.y,$t.z,0,-$t.x,Jt.z,0,-Jt.x,yn.z,0,-yn.x,-$t.y,$t.x,0,-Jt.y,Jt.x,0,-yn.y,yn.x,0];return!Vo(t,ei,ti,ni,Ws)||(t=[1,0,0,0,1,0,0,0,1],!Vo(t,ei,ti,ni,Ws))?!1:(Xs.crossVectors($t,Jt),t=[Xs.x,Xs.y,Xs.z],Vo(t,ei,ti,ni,Ws))}clampPoint(e,t){return t.copy(e).clamp(this.min,this.max)}distanceToPoint(e){return this.clampPoint(e,ft).distanceTo(e)}getBoundingSphere(e){return this.isEmpty()?e.makeEmpty():(this.getCenter(e.center),e.radius=this.getSize(ft).length()*.5),e}intersect(e){return this.min.max(e.min),this.max.min(e.max),this.isEmpty()&&this.makeEmpty(),this}union(e){return this.min.min(e.min),this.max.max(e.max),this}applyMatrix4(e){return this.isEmpty()?this:(Ut[0].set(this.min.x,this.min.y,this.min.z).applyMatrix4(e),Ut[1].set(this.min.x,this.min.y,this.max.z).applyMatrix4(e),Ut[2].set(this.min.x,this.max.y,this.min.z).applyMatrix4(e),Ut[3].set(this.min.x,this.max.y,this.max.z).applyMatrix4(e),Ut[4].set(this.max.x,this.min.y,this.min.z).applyMatrix4(e),Ut[5].set(this.max.x,this.min.y,this.max.z).applyMatrix4(e),Ut[6].set(this.max.x,this.max.y,this.min.z).applyMatrix4(e),Ut[7].set(this.max.x,this.max.y,this.max.z).applyMatrix4(e),this.setFromPoints(Ut),this)}translate(e){return this.min.add(e),this.max.add(e),this}equals(e){return e.min.equals(this.min)&&e.max.equals(this.max)}toJSON(){return{min:this.min.toArray(),max:this.max.toArray()}}fromJSON(e){return this.min.fromArray(e.min),this.max.fromArray(e.max),this}},Ut=[new b,new b,new b,new b,new b,new b,new b,new b],ft=new b,Gs=new J,ei=new b,ti=new b,ni=new b,$t=new b,Jt=new b,yn=new b,Ji=new b,Ws=new b,Xs=new b,vn=new b;function Vo(i,e,t,n,s){for(let r=0,o=i.length-3;r<=o;r+=3){vn.fromArray(i,r);let a=s.x*Math.abs(vn.x)+s.y*Math.abs(vn.y)+s.z*Math.abs(vn.z),l=e.dot(vn),c=t.dot(vn),u=n.dot(vn);if(Math.max(-Math.max(l,c,u),Math.min(l,c,u))>a)return!1}return!0}var Me=new b,qs=new re,_p=0,Ce=class extends Sn{constructor(e,t,n=!1){if(super(),Array.isArray(e))throw new TypeError("THREE.BufferAttribute: array should be a Typed Array.");this.isBufferAttribute=!0,Object.defineProperty(this,"id",{value:_p++}),this.name="",this.array=e,this.itemSize=t,this.count=e!==void 0?e.length/t:0,this.normalized=n,this.usage=au,this.updateRanges=[],this.gpuType=ru,this.version=0,this._normalizationScale=e!==void 0?Ea(e):void 0}onUploadCallback(){}set needsUpdate(e){e===!0&&this.version++}setUsage(e){return this.usage=e,this}addUpdateRange(e,t){this.updateRanges.push({start:e,count:t})}clearUpdateRanges(){this.updateRanges.length=0}copy(e){return this.name=e.name,this.array=new e.array.constructor(e.array),this.itemSize=e.itemSize,this.count=e.count,this.normalized=e.normalized,this.usage=e.usage,this.gpuType=e.gpuType,this._normalizationScale=e._normalizationScale,this}copyAt(e,t,n){e*=this.itemSize,n*=t.itemSize;for(let s=0,r=this.itemSize;s<r;s++)this.array[e+s]=t.array[n+s];return this}copyArray(e){return this.array.set(e),this}applyMatrix3(e){if(this.itemSize===2)for(let t=0,n=this.count;t<n;t++)qs.fromBufferAttribute(this,t),qs.applyMatrix3(e),this.setXY(t,qs.x,qs.y);else if(this.itemSize===3)for(let t=0,n=this.count;t<n;t++)Me.fromBufferAttribute(this,t),Me.applyMatrix3(e),this.setXYZ(t,Me.x,Me.y,Me.z);return this}applyMatrix4(e){for(let t=0,n=this.count;t<n;t++)Me.fromBufferAttribute(this,t),Me.applyMatrix4(e),this.setXYZ(t,Me.x,Me.y,Me.z);return this}applyNormalMatrix(e){for(let t=0,n=this.count;t<n;t++)Me.fromBufferAttribute(this,t),Me.applyNormalMatrix(e),this.setXYZ(t,Me.x,Me.y,Me.z);return this}transformDirection(e){for(let t=0,n=this.count;t<n;t++)Me.fromBufferAttribute(this,t),Me.transformDirection(e),this.setXYZ(t,Me.x,Me.y,Me.z);return this}set(e,t=0){return this.array.set(e,t),this}getComponent(e,t){let n=this.array[e*this.itemSize+t];return this.normalized&&(n=this._denormalize(n)),n}setComponent(e,t,n){return this.normalized&&(n=this._normalize(n)),this.array[e*this.itemSize+t]=n,this}getX(e){let t=this.array[e*this.itemSize];return this.normalized&&(t=this._denormalize(t)),t}setX(e,t){return this.normalized&&(t=this._normalize(t)),this.array[e*this.itemSize]=t,this}getY(e){let t=this.array[e*this.itemSize+1];return this.normalized&&(t=this._denormalize(t)),t}setY(e,t){return this.normalized&&(t=this._normalize(t)),this.array[e*this.itemSize+1]=t,this}getZ(e){let t=this.array[e*this.itemSize+2];return this.normalized&&(t=this._denormalize(t)),t}setZ(e,t){return this.normalized&&(t=this._normalize(t)),this.array[e*this.itemSize+2]=t,this}getW(e){let t=this.array[e*this.itemSize+3];return this.normalized&&(t=this._denormalize(t)),t}setW(e,t){return this.normalized&&(t=this._normalize(t)),this.array[e*this.itemSize+3]=t,this}setXY(e,t,n){return e*=this.itemSize,this.normalized&&(t=this._normalize(t),n=this._normalize(n)),this.array[e+0]=t,this.array[e+1]=n,this}setXYZ(e,t,n,s){return e*=this.itemSize,this.normalized&&(t=this._normalize(t),n=this._normalize(n),s=this._normalize(s)),this.array[e+0]=t,this.array[e+1]=n,this.array[e+2]=s,this}setXYZW(e,t,n,s,r){return e*=this.itemSize,this.normalized&&(t=this._normalize(t),n=this._normalize(n),s=this._normalize(s),r=this._normalize(r)),this.array[e+0]=t,this.array[e+1]=n,this.array[e+2]=s,this.array[e+3]=r,this}onUpload(e){return this.onUploadCallback=e,this}clone(){return new this.constructor(this.array,this.itemSize).copy(this)}toJSON(){let e={itemSize:this.itemSize,type:this.array.constructor.name,array:Array.from(this.array),normalized:this.normalized};return e.name=this.name,e.usage=this.usage,e.gpuType=this.gpuType,e}dispose(){this.dispatchEvent({type:"dispose"})}_denormalize(e){let t=this._normalizationScale;return t!==void 0?Math.max(e/t,-1):hu(e,this.array)}_normalize(e){let t=this._normalizationScale;return t!==void 0?Math.round(e*t):fu(e,this.array)}};var rr=class extends Ce{constructor(e,t,n){super(new Uint16Array(e),t,n)}};var or=class extends Ce{constructor(e,t,n){super(new Uint32Array(e),t,n)}};var Kt=class extends Ce{constructor(e,t,n){super(new Float32Array(e),t,n)}},xp=new J,Ki=new b,Ho=new b,ar=class{constructor(e=new b,t=-1){this.isSphere=!0,this.center=e,this.radius=t}set(e,t){return this.center.copy(e),this.radius=t,this}setFromPoints(e,t){let n=this.center;t!==void 0?n.copy(t):xp.setFromPoints(e).getCenter(n);let s=0;for(let r=0,o=e.length;r<o;r++)s=Math.max(s,n.distanceToSquared(e[r]));return this.radius=Math.sqrt(s),this}copy(e){return this.center.copy(e.center),this.radius=e.radius,this}isEmpty(){return this.radius<0}makeEmpty(){return this.center.set(0,0,0),this.radius=-1,this}containsPoint(e){return e.distanceToSquared(this.center)<=this.radius*this.radius}distanceToPoint(e){return e.distanceTo(this.center)-this.radius}intersectsSphere(e){let t=this.radius+e.radius;return e.center.distanceToSquared(this.center)<=t*t}intersectsBox(e){return e.intersectsSphere(this)}intersectsPlane(e){return Math.abs(e.distanceToPoint(this.center))<=this.radius}clampPoint(e,t){let n=this.center.distanceToSquared(e);return t.copy(e),n>this.radius*this.radius&&(t.sub(this.center).normalize(),t.multiplyScalar(this.radius).add(this.center)),t}getBoundingBox(e){return this.isEmpty()?(e.makeEmpty(),e):(e.set(this.center,this.center),e.expandByScalar(this.radius),e)}applyMatrix4(e){return this.center.applyMatrix4(e),this.radius=this.radius*e.getMaxScaleOnAxis(),this}translate(e){return this.center.add(e),this}expandByPoint(e){if(this.isEmpty())return this.center.copy(e),this.radius=0,this;Ki.subVectors(e,this.center);let t=Ki.lengthSq();if(t>this.radius*this.radius){let n=Math.sqrt(t),s=(n-this.radius)*.5;this.center.addScaledVector(Ki,s/n),this.radius+=s}return this}union(e){return e.isEmpty()?this:this.isEmpty()?(this.copy(e),this):(this.center.equals(e.center)===!0?this.radius=Math.max(this.radius,e.radius):(Ho.subVectors(e.center,this.center).setLength(e.radius),this.expandByPoint(Ki.copy(e.center).add(Ho)),this.expandByPoint(Ki.copy(e.center).sub(Ho))),this)}equals(e){return e.center.equals(this.center)&&e.radius===this.radius}clone(){return new this.constructor().copy(this)}toJSON(){return{radius:this.radius,center:this.center.toArray()}}fromJSON(e){return this.radius=e.radius,this.center.fromArray(e.center),this}},yp=0,tt=new he,Go=new Mn,ii=new b,Ze=new J,ji=new J,Ee=new b,pt=class i extends Sn{constructor(){super(),this.isBufferGeometry=!0,Object.defineProperty(this,"id",{value:yp++}),this.uuid=rs(),this.name="",this.type="BufferGeometry",this.index=null,this.indirect=null,this.indirectOffset=0,this.attributes={},this.morphAttributes={},this.morphTargetsRelative=!1,this.groups=[],this.boundingBox=null,this.boundingSphere=null,this.drawRange={start:0,count:1/0},this.userData={},this._transformed=!1}getIndex(){return this.index}setIndex(e){return Array.isArray(e)?this.index=new(Wd(e)?or:rr)(e,1):this.index=e,this}setIndirect(e,t=0){return this.indirect=e,this.indirectOffset=t,this}getIndirect(){return this.indirect}getAttribute(e){return this.attributes[e]}setAttribute(e,t){return this.attributes[e]=t,this}deleteAttribute(e){return delete this.attributes[e],this}hasAttribute(e){return this.attributes[e]!==void 0}addGroup(e,t,n=0){this.groups.push({start:e,count:t,materialIndex:n})}clearGroups(){this.groups=[]}setDrawRange(e,t){this.drawRange.start=e,this.drawRange.count=t}applyMatrix4(e){let t=this.attributes.position;t!==void 0&&(t.applyMatrix4(e),t.needsUpdate=!0);let n=this.attributes.normal;if(n!==void 0){let r=new X().getNormalMatrix(e);n.applyNormalMatrix(r),n.needsUpdate=!0}let s=this.attributes.tangent;return s!==void 0&&(s.transformDirection(e),s.needsUpdate=!0),this.boundingBox!==null&&this.computeBoundingBox(),this.boundingSphere!==null&&this.computeBoundingSphere(),this._transformed=!0,this}applyQuaternion(e){return tt.makeRotationFromQuaternion(e),this.applyMatrix4(tt),this}rotateX(e){return tt.makeRotationX(e),this.applyMatrix4(tt),this}rotateY(e){return tt.makeRotationY(e),this.applyMatrix4(tt),this}rotateZ(e){return tt.makeRotationZ(e),this.applyMatrix4(tt),this}translate(e,t,n){return tt.makeTranslation(e,t,n),this.applyMatrix4(tt),this}scale(e,t,n){return tt.makeScale(e,t,n),this.applyMatrix4(tt),this}lookAt(e){return Go.lookAt(e),Go.updateMatrix(),this.applyMatrix4(Go.matrix),this}center(){return this.computeBoundingBox(),this.boundingBox.getCenter(ii).negate(),this.translate(ii.x,ii.y,ii.z),this}setFromPoints(e){let t=this.getAttribute("position");if(t===void 0){let n=[];for(let s=0,r=e.length;s<r;s++){let o=e[s];n.push(o.x,o.y,o.z||0)}this.setAttribute("position",new Kt(n,3))}else{let n=Math.min(e.length,t.count);for(let s=0;s<n;s++){let r=e[s];t.setXYZ(s,r.x,r.y,r.z||0)}e.length>t.count&&be("BufferGeometry: Buffer size too small for points data. Use .dispose() and create a new geometry."),t.needsUpdate=!0}return this}computeBoundingBox(){this.boundingBox===null&&(this.boundingBox=new J);let e=this.attributes.position,t=this.morphAttributes.position;if(e&&e.isGLBufferAttribute){pe("BufferGeometry.computeBoundingBox(): GLBufferAttribute requires a manual bounding box.",this),this.boundingBox.set(new b(-1/0,-1/0,-1/0),new b(1/0,1/0,1/0));return}if(e!==void 0){if(this.boundingBox.setFromBufferAttribute(e),t)for(let n=0,s=t.length;n<s;n++){let r=t[n];Ze.setFromBufferAttribute(r),this.morphTargetsRelative?(Ee.addVectors(this.boundingBox.min,Ze.min),this.boundingBox.expandByPoint(Ee),Ee.addVectors(this.boundingBox.max,Ze.max),this.boundingBox.expandByPoint(Ee)):(this.boundingBox.expandByPoint(Ze.min),this.boundingBox.expandByPoint(Ze.max))}}else this.boundingBox.makeEmpty();(isNaN(this.boundingBox.min.x)||isNaN(this.boundingBox.min.y)||isNaN(this.boundingBox.min.z))&&pe('BufferGeometry.computeBoundingBox(): Computed min/max have NaN values. The "position" attribute is likely to have NaN values.',this)}computeBoundingSphere(){this.boundingSphere===null&&(this.boundingSphere=new ar);let e=this.attributes.position,t=this.morphAttributes.position;if(e&&e.isGLBufferAttribute){pe("BufferGeometry.computeBoundingSphere(): GLBufferAttribute requires a manual bounding sphere.",this),this.boundingSphere.set(new b,1/0);return}if(e){let n=this.boundingSphere.center;if(Ze.setFromBufferAttribute(e),t)for(let r=0,o=t.length;r<o;r++){let a=t[r];ji.setFromBufferAttribute(a),this.morphTargetsRelative?(Ee.addVectors(Ze.min,ji.min),Ze.expandByPoint(Ee),Ee.addVectors(Ze.max,ji.max),Ze.expandByPoint(Ee)):(Ze.expandByPoint(ji.min),Ze.expandByPoint(ji.max))}Ze.getCenter(n);let s=0;for(let r=0,o=e.count;r<o;r++)Ee.fromBufferAttribute(e,r),s=Math.max(s,n.distanceToSquared(Ee));if(t)for(let r=0,o=t.length;r<o;r++){let a=t[r],l=this.morphTargetsRelative;for(let c=0,u=a.count;c<u;c++)Ee.fromBufferAttribute(a,c),l&&(ii.fromBufferAttribute(e,c),Ee.add(ii)),s=Math.max(s,n.distanceToSquared(Ee))}this.boundingSphere.radius=Math.sqrt(s),isNaN(this.boundingSphere.radius)&&pe('BufferGeometry.computeBoundingSphere(): Computed radius is NaN. The "position" attribute is likely to have NaN values.',this)}}computeTangents(){let e=this.index,t=this.attributes;if(e===null||t.position===void 0||t.normal===void 0||t.uv===void 0){pe("BufferGeometry: .computeTangents() failed. Missing required attributes (index, position, normal or uv)");return}let n=t.position,s=t.normal,r=t.uv,o=this.getAttribute("tangent");(o===void 0||o.count!==n.count)&&(o=new Ce(new Float32Array(4*n.count),4),this.setAttribute("tangent",o));let a=[],l=[],c=new Uint8Array(n.count);for(let E=0;E<n.count;E++)a[E]=new b,l[E]=new b;let u=new b,f=new b,h=new b,d=new re,p=new re,g=new re,m=new b,_=new b;function x(E,w,P){c[E]=c[w]=c[P]=1,u.fromBufferAttribute(n,E),f.fromBufferAttribute(n,w),h.fromBufferAttribute(n,P),d.fromBufferAttribute(r,E),p.fromBufferAttribute(r,w),g.fromBufferAttribute(r,P),f.sub(u),h.sub(u),p.sub(d),g.sub(d);let R=1/(p.x*g.y-g.x*p.y);isFinite(R)&&(m.copy(f).multiplyScalar(g.y).addScaledVector(h,-p.y).multiplyScalar(R),_.copy(h).multiplyScalar(p.x).addScaledVector(f,-g.x).multiplyScalar(R),a[E].add(m),a[w].add(m),a[P].add(m),l[E].add(_),l[w].add(_),l[P].add(_))}let v=this.groups;v.length===0&&(v=[{start:0,count:e.count}]);for(let E=0,w=v.length;E<w;++E){let P=v[E],R=P.start,C=P.count;for(let N=R,I=R+C;N<I;N+=3)x(e.getX(N+0),e.getX(N+1),e.getX(N+2))}let y=new b,S=new b,A=new b,T=new b;function M(E){A.fromBufferAttribute(s,E),T.copy(A);let w=a[E];y.copy(w),y.sub(A.multiplyScalar(A.dot(w))).normalize(),S.crossVectors(T,w);let R=S.dot(l[E])<0?-1:1;o.setXYZW(E,y.x,y.y,y.z,R)}for(let E=0,w=n.count;E<w;++E)c[E]&&M(E);this._transformed=!0}computeVertexNormals(){let e=this.index,t=this.getAttribute("position");if(t!==void 0){let n=this.getAttribute("normal");if(n===void 0||n.count!==t.count)n=new Ce(new Float32Array(t.count*3),3),this.setAttribute("normal",n);else for(let h=0,d=n.count;h<d;h++)n.setXYZ(h,0,0,0);let s=new b,r=new b,o=new b,a=new b,l=new b,c=new b,u=new b,f=new b;if(e)for(let h=0,d=e.count;h<d;h+=3){let p=e.getX(h+0),g=e.getX(h+1),m=e.getX(h+2);s.fromBufferAttribute(t,p),r.fromBufferAttribute(t,g),o.fromBufferAttribute(t,m),u.subVectors(o,r),f.subVectors(s,r),u.cross(f),a.fromBufferAttribute(n,p),l.fromBufferAttribute(n,g),c.fromBufferAttribute(n,m),a.add(u),l.add(u),c.add(u),n.setXYZ(p,a.x,a.y,a.z),n.setXYZ(g,l.x,l.y,l.z),n.setXYZ(m,c.x,c.y,c.z)}else for(let h=0,d=t.count;h<d;h+=3)s.fromBufferAttribute(t,h+0),r.fromBufferAttribute(t,h+1),o.fromBufferAttribute(t,h+2),u.subVectors(o,r),f.subVectors(s,r),u.cross(f),n.setXYZ(h+0,u.x,u.y,u.z),n.setXYZ(h+1,u.x,u.y,u.z),n.setXYZ(h+2,u.x,u.y,u.z);this.normalizeNormals(),n.needsUpdate=!0}}normalizeNormals(){let e=this.attributes.normal;for(let t=0,n=e.count;t<n;t++)Ee.fromBufferAttribute(e,t),Ee.normalize(),e.setXYZ(t,Ee.x,Ee.y,Ee.z)}toNonIndexed(){function e(a,l){let c=a.array,u=a.itemSize,f=a.normalized,h=new c.constructor(l.length*u),d=0,p=0;for(let g=0,m=l.length;g<m;g++){a.isInterleavedBufferAttribute?d=l[g]*a.data.stride+a.offset:d=l[g]*u;for(let _=0;_<u;_++)h[p++]=c[d++]}return new Ce(h,u,f)}if(this.index===null)return be("BufferGeometry.toNonIndexed(): BufferGeometry is already non-indexed."),this;let t=new i,n=this.index.array,s=this.attributes;for(let a in s){let l=s[a],c=e(l,n);t.setAttribute(a,c)}let r=this.morphAttributes;for(let a in r){let l=[],c=r[a];for(let u=0,f=c.length;u<f;u++){let h=c[u],d=e(h,n);l.push(d)}t.morphAttributes[a]=l}t.morphTargetsRelative=this.morphTargetsRelative;let o=this.groups;for(let a=0,l=o.length;a<l;a++){let c=o[a];t.addGroup(c.start,c.count,c.materialIndex)}return t}toJSON(){let e={metadata:{version:4.7,type:"BufferGeometry",generator:"BufferGeometry.toJSON"}};if(e.uuid=this.uuid,e.type=this.parameters!==void 0&&this._transformed===!0?"BufferGeometry":this.type,e.name=this.name,Object.keys(this.userData).length>0&&(e.userData=this.userData),this.parameters!==void 0&&this._transformed!==!0){let l=this.parameters;for(let c in l)l[c]!==void 0&&(e[c]=l[c]);return e}e.data={attributes:{}};let t=this.index;t!==null&&(e.data.index={type:t.array.constructor.name,array:Array.prototype.slice.call(t.array)});let n=this.attributes;for(let l in n){let c=n[l];e.data.attributes[l]=c.toJSON(e.data)}let s={},r=!1;for(let l in this.morphAttributes){let c=this.morphAttributes[l],u=[];for(let f=0,h=c.length;f<h;f++){let d=c[f];u.push(d.toJSON(e.data))}u.length>0&&(s[l]=u,r=!0)}r&&(e.data.morphAttributes=s,e.data.morphTargetsRelative=this.morphTargetsRelative);let o=this.groups;o.length>0&&(e.data.groups=JSON.parse(JSON.stringify(o)));let a=this.boundingSphere;return a!==null&&(e.data.boundingSphere=a.toJSON()),e}clone(){return new this.constructor().copy(this)}copy(e){this.index=null,this.attributes={},this.morphAttributes={},this.groups=[],this.boundingBox=null,this.boundingSphere=null;let t={};this.name=e.name;let n=e.index;n!==null&&this.setIndex(n.clone());let s=e.attributes;for(let c in s){let u=s[c];this.setAttribute(c,u.clone(t))}let r=e.morphAttributes;for(let c in r){let u=[],f=r[c];for(let h=0,d=f.length;h<d;h++)u.push(f[h].clone(t));this.morphAttributes[c]=u}this.morphTargetsRelative=e.morphTargetsRelative;let o=e.groups;for(let c=0,u=o.length;c<u;c++){let f=o[c];this.addGroup(f.start,f.count,f.materialIndex)}let a=e.boundingBox;a!==null&&(this.boundingBox=a.clone());let l=e.boundingSphere;return l!==null&&(this.boundingSphere=l.clone()),this.drawRange.start=e.drawRange.start,this.drawRange.count=e.drawRange.count,this.userData=e.userData,this._transformed=e._transformed,this}dispose(){this.dispatchEvent({type:"dispose"})}};var Wo=new b,vp=new b,Sp=new X,bn=class{constructor(e=new b(1,0,0),t=0){this.isPlane=!0,this.normal=e,this.constant=t}set(e,t){return this.normal.copy(e),this.constant=t,this}setComponents(e,t,n,s){return this.normal.set(e,t,n),this.constant=s,this}setFromNormalAndCoplanarPoint(e,t){return this.normal.copy(e),this.constant=-t.dot(this.normal),this}setFromCoplanarPoints(e,t,n){let s=Wo.subVectors(n,t).cross(vp.subVectors(e,t)).normalize();return this.setFromNormalAndCoplanarPoint(s,e),this}copy(e){return this.normal.copy(e.normal),this.constant=e.constant,this}normalize(){let e=1/this.normal.length();return this.normal.multiplyScalar(e),this.constant*=e,this}negate(){return this.constant*=-1,this.normal.negate(),this}distanceToPoint(e){return this.normal.dot(e)+this.constant}distanceToSphere(e){return this.distanceToPoint(e.center)-e.radius}projectPoint(e,t){return t.copy(e).addScaledVector(this.normal,-this.distanceToPoint(e))}intersectLine(e,t,n=!0){let s=e.delta(Wo),r=this.normal.dot(s);if(r===0)return this.distanceToPoint(e.start)===0?t.copy(e.start):null;let o=-(e.start.dot(this.normal)+this.constant)/r;return n===!0&&(o<0||o>1)?null:t.copy(e.start).addScaledVector(s,o)}intersectsLine(e){let t=this.distanceToPoint(e.start),n=this.distanceToPoint(e.end);return t<0&&n>0||n<0&&t>0}intersectsBox(e){return e.intersectsPlane(this)}intersectsSphere(e){return e.intersectsPlane(this)}coplanarPoint(e){return e.copy(this.normal).multiplyScalar(-this.constant)}applyMatrix4(e,t){let n=t||Sp.getNormalMatrix(e),s=this.coplanarPoint(Wo).applyMatrix4(e),r=this.normal.applyMatrix3(n).normalize();return this.constant=-s.dot(r),this}translate(e){return this.constant-=e.dot(this.normal),this}equals(e){return e.normal.equals(this.normal)&&e.constant===this.constant}clone(){return new this.constructor().copy(this)}toJSON(){return{normal:this.normal.toArray(),constant:this.constant}}fromJSON(e){return this.normal.fromArray(e.normal),this.constant=e.constant,this}};var Ot=new b,Xo=new b,Ys=new b,Zs=new b,st=class{constructor(e=new b,t=new b(0,0,-1)){this.origin=e,this.direction=t}set(e,t){return this.origin.copy(e),this.direction.copy(t),this}copy(e){return this.origin.copy(e.origin),this.direction.copy(e.direction),this}at(e,t){return t.copy(this.origin).addScaledVector(this.direction,e)}lookAt(e){return this.direction.copy(e).sub(this.origin).normalize(),this}recast(e){return this.origin.copy(this.at(e,Ot)),this}closestPointToPoint(e,t){t.subVectors(e,this.origin);let n=t.dot(this.direction);return n<0?t.copy(this.origin):t.copy(this.origin).addScaledVector(this.direction,n)}distanceToPoint(e){return Math.sqrt(this.distanceSqToPoint(e))}distanceSqToPoint(e){let t=Ot.subVectors(e,this.origin).dot(this.direction);return t<0?this.origin.distanceToSquared(e):(Ot.copy(this.origin).addScaledVector(this.direction,t),Ot.distanceToSquared(e))}distanceSqToSegment(e,t,n,s){Xo.copy(e).add(t).multiplyScalar(.5),Ys.copy(t).sub(e).normalize(),Zs.copy(this.origin).sub(Xo);let r=e.distanceTo(t)*.5,o=-this.direction.dot(Ys),a=Zs.dot(this.direction),l=-Zs.dot(Ys),c=Zs.lengthSq(),u=Math.abs(1-o*o),f,h,d,p;if(u>0)if(f=o*l-a,h=o*a-l,p=r*u,f>=0)if(h>=-p)if(h<=p){let g=1/u;f*=g,h*=g,d=f*(f+o*h+2*a)+h*(o*f+h+2*l)+c}else h=r,f=Math.max(0,-(o*h+a)),d=-f*f+h*(h+2*l)+c;else h=-r,f=Math.max(0,-(o*h+a)),d=-f*f+h*(h+2*l)+c;else h<=-p?(f=Math.max(0,-(-o*r+a)),h=f>0?-r:Math.min(Math.max(-r,-l),r),d=-f*f+h*(h+2*l)+c):h<=p?(f=0,h=Math.min(Math.max(-r,-l),r),d=h*(h+2*l)+c):(f=Math.max(0,-(o*r+a)),h=f>0?r:Math.min(Math.max(-r,-l),r),d=-f*f+h*(h+2*l)+c);else h=o>0?-r:r,f=Math.max(0,-(o*h+a)),d=-f*f+h*(h+2*l)+c;return n&&n.copy(this.origin).addScaledVector(this.direction,f),s&&s.copy(Xo).addScaledVector(Ys,h),d}intersectSphere(e,t){if(e.radius<0)return null;Ot.subVectors(e.center,this.origin);let n=Ot.dot(this.direction),s=Ot.dot(Ot)-n*n,r=e.radius*e.radius;if(s>r)return null;let o=Math.sqrt(r-s),a=n-o,l=n+o;return l<0?null:a<0?this.at(l,t):this.at(a,t)}intersectsSphere(e){return e.radius<0?!1:this.distanceSqToPoint(e.center)<=e.radius*e.radius}distanceToPlane(e){let t=e.normal.dot(this.direction);if(t===0)return e.distanceToPoint(this.origin)===0?0:null;let n=-(this.origin.dot(e.normal)+e.constant)/t;return n>=0?n:null}intersectPlane(e,t){let n=this.distanceToPlane(e);return n===null?null:this.at(n,t)}intersectsPlane(e){let t=e.distanceToPoint(this.origin);return t===0||e.normal.dot(this.direction)*t<0}intersectBox(e,t){let n,s,r,o,a,l,c=1/this.direction.x,u=1/this.direction.y,f=1/this.direction.z,h=this.origin;return c>=0?(n=(e.min.x-h.x)*c,s=(e.max.x-h.x)*c):(n=(e.max.x-h.x)*c,s=(e.min.x-h.x)*c),u>=0?(r=(e.min.y-h.y)*u,o=(e.max.y-h.y)*u):(r=(e.max.y-h.y)*u,o=(e.min.y-h.y)*u),n>o||r>s||((r>n||isNaN(n))&&(n=r),(o<s||isNaN(s))&&(s=o),f>=0?(a=(e.min.z-h.z)*f,l=(e.max.z-h.z)*f):(a=(e.max.z-h.z)*f,l=(e.min.z-h.z)*f),n>l||a>s)||((a>n||n!==n)&&(n=a),(l<s||s!==s)&&(s=l),s<0)?null:this.at(n>=0?n:s,t)}intersectsBox(e){return this.intersectBox(e,Ot)!==null}intersectTriangle(e,t,n,s,r){let o=this.origin,a=this.direction,l=a.x,c=a.y,u=a.z,f=e.x-o.x,h=e.y-o.y,d=e.z-o.z,p=t.x-o.x,g=t.y-o.y,m=t.z-o.z,_=n.x-o.x,x=n.y-o.y,v=n.z-o.z,y=Math.abs(l),S=Math.abs(c),A=Math.abs(u),T,M,E,w,P,R,C,N,I,L,U,F;if(y>=S&&y>=A?(E=l,R=f,I=p,F=_,l>=0?(T=c,M=u,w=h,P=d,C=g,N=m,L=x,U=v):(T=u,M=c,w=d,P=h,C=m,N=g,L=v,U=x)):S>=A?(E=c,R=h,I=g,F=x,c>=0?(T=u,M=l,w=d,P=f,C=m,N=p,L=v,U=_):(T=l,M=u,w=f,P=d,C=p,N=m,L=_,U=v)):(E=u,R=d,I=m,F=v,u>=0?(T=l,M=c,w=f,P=h,C=p,N=g,L=_,U=x):(T=c,M=l,w=h,P=f,C=g,N=p,L=x,U=_)),E===0)return null;let D=T/E,O=M/E,B=1/E,z=w-D*R,G=P-O*R,le=C-D*I,te=N-O*I,Be=L-D*F,lt=U-O*F,Re=Be*te-lt*le,St=z*lt-G*Be,Mt=le*G-te*z;if(s){if(Re<0||St<0||Mt<0)return null}else if((Re<0||St<0||Mt<0)&&(Re>0||St>0||Mt>0))return null;let Ui=Re+St+Mt;if(Ui===0)return null;let dn=B*(Re*R+St*I+Mt*F);return(Ui>0?dn<0:dn>0)?null:this.at(dn/Ui,r)}applyMatrix4(e){return this.origin.applyMatrix4(e),this.direction.transformDirection(e),this}equals(e){return e.origin.equals(this.origin)&&e.direction.equals(this.direction)}clone(){return new this.constructor().copy(this)}};var jt=class i extends pt{constructor(e=1,t=1,n=1,s=1,r=1,o=1){super(),this.type="BoxGeometry",this.parameters={width:e,height:t,depth:n,widthSegments:s,heightSegments:r,depthSegments:o};let a=this;s=Math.floor(s),r=Math.floor(r),o=Math.floor(o);let l=[],c=[],u=[],f=[],h=0,d=0;p("z","y","x",-1,-1,n,t,e,o,r,0),p("z","y","x",1,-1,n,t,-e,o,r,1),p("x","z","y",1,1,e,n,t,s,o,2),p("x","z","y",1,-1,e,n,-t,s,o,3),p("x","y","z",1,-1,e,t,n,s,r,4),p("x","y","z",-1,-1,e,t,-n,s,r,5),this.setIndex(l),this.setAttribute("position",new Kt(c,3)),this.setAttribute("normal",new Kt(u,3)),this.setAttribute("uv",new Kt(f,2));function p(g,m,_,x,v,y,S,A,T,M,E){let w=y/T,P=S/M,R=y/2,C=S/2,N=A/2,I=T+1,L=M+1,U=0,F=0,D=new b;for(let O=0;O<L;O++){let B=O*P-C;for(let z=0;z<I;z++){let G=z*w-R;D[g]=G*x,D[m]=B*v,D[_]=N,c.push(D.x,D.y,D.z),D[g]=0,D[m]=0,D[_]=A>0?1:-1,u.push(D.x,D.y,D.z),f.push(z/T),f.push(1-O/M),U+=1}}for(let O=0;O<M;O++)for(let B=0;B<T;B++){let z=h+B+I*O,G=h+B+I*(O+1),le=h+(B+1)+I*(O+1),te=h+(B+1)+I*O;l.push(z,G,te),l.push(G,le,te),F+=6}a.addGroup(d,F,E),d+=F,h+=U}}copy(e){return super.copy(e),this.parameters=Object.assign({},e.parameters),this}static fromJSON(e){return new i(e.width,e.height,e.depth,e.widthSegments,e.heightSegments,e.depthSegments)}};function pu(i){let e={};for(let t in i){e[t]={};for(let n in i[t]){let s=i[t][n];if(qc(s))s.isRenderTargetTexture?(be("UniformsUtils: Textures of render targets cannot be cloned via cloneUniforms() or mergeUniforms()."),e[t][n]=null):e[t][n]=s.clone();else if(Array.isArray(s))if(qc(s[0])){let r=[];for(let o=0,a=s.length;o<a;o++)r[o]=s[o].clone();e[t][n]=r}else e[t][n]=s.slice();else e[t][n]=s}}return e}function ze(i){let e={};for(let t=0;t<i.length;t++){let n=pu(i[t]);for(let s in n)e[s]=n[s]}return e}function qc(i){return i&&(i.isColor||i.isMatrix3||i.isMatrix4||i.isVector2||i.isVector3||i.isVector4||i.isTexture||i.isQuaternion)}function si(i,e){return!i||i.constructor===e?i:typeof e.BYTES_PER_ELEMENT=="number"?new e(i):Array.prototype.slice.call(i)}function $s(i){return i!==void 0&&i.inTangents!==void 0&&i.outTangents!==void 0}var Qt=class{constructor(e,t,n,s){this.parameterPositions=e,this._cachedIndex=0,this.resultBuffer=s!==void 0?s:new t.constructor(n),this.sampleValues=t,this.valueSize=n,this.settings=null,this.DefaultSettings_={}}evaluate(e){let t=this.parameterPositions,n=this._cachedIndex,s=t[n],r=t[n-1];n:{e:{let o;t:{i:if(!(e<s)){for(let a=n+2;;){if(s===void 0){if(e<r)break i;return n=t.length,this._cachedIndex=n,this.copySampleValue_(n-1)}if(n===a)break;if(r=s,s=t[++n],e<s)break e}o=t.length;break t}if(!(e>=r)){let a=t[1];e<a&&(n=2,r=a);for(let l=n-2;;){if(r===void 0)return this._cachedIndex=0,this.copySampleValue_(0);if(n===l)break;if(s=r,r=t[--n-1],e>=r)break e}o=n,n=0;break t}break n}for(;n<o;){let a=n+o>>>1;e<t[a]?o=a:n=a+1}if(s=t[n],r=t[n-1],r===void 0)return this._cachedIndex=0,this.copySampleValue_(0);if(s===void 0)return n=t.length,this._cachedIndex=n,this.copySampleValue_(n-1)}this._cachedIndex=n,this.intervalChanged_(n,r,s)}return this.interpolate_(n,r,e,s)}getSettings_(){return this.settings||this.DefaultSettings_}copySampleValue_(e){let t=this.resultBuffer,n=this.sampleValues,s=this.valueSize,r=e*s;for(let o=0;o!==s;++o)t[o]=n[r+o];return t}interpolate_(){throw new Error("THREE.Interpolant: Call to abstract method.")}intervalChanged_(){}},lr=class extends Qt{constructor(e,t,n,s){super(e,t,n,s),this._weightPrev=-0,this._offsetPrev=-0,this._weightNext=-0,this._offsetNext=-0,this.DefaultSettings_={endingStart:sa,endingEnd:sa}}intervalChanged_(e,t,n){let s=this.parameterPositions,r=e-2,o=e+1,a=s[r],l=s[o];if(a===void 0)switch(this.getSettings_().endingStart){case ra:r=e,a=2*t-n;break;case oa:r=s.length-2,a=t+s[r]-s[r+1];break;default:r=e,a=n}if(l===void 0)switch(this.getSettings_().endingEnd){case ra:o=e,l=2*n-t;break;case oa:o=1,l=n+s[1]-s[0];break;default:o=e-1,l=t}let c=(n-t)*.5,u=this.valueSize;this._weightPrev=c/(t-a),this._weightNext=c/(l-n),this._offsetPrev=r*u,this._offsetNext=o*u}interpolate_(e,t,n,s){let r=this.resultBuffer,o=this.sampleValues,a=this.valueSize,l=e*a,c=l-a,u=this._offsetPrev,f=this._offsetNext,h=this._weightPrev,d=this._weightNext,p=(n-t)/(s-t),g=p*p,m=g*p,_=-h*m+2*h*g-h*p,x=(1+h)*m+(-1.5-2*h)*g+(-.5+h)*p+1,v=(-1-d)*m+(1.5+d)*g+.5*p,y=d*m-d*g;for(let S=0;S!==a;++S)r[S]=_*o[u+S]+x*o[c+S]+v*o[l+S]+y*o[f+S];return r}},cr=class extends Qt{constructor(e,t,n,s){super(e,t,n,s)}interpolate_(e,t,n,s){let r=this.resultBuffer,o=this.sampleValues,a=this.valueSize,l=e*a,c=l-a,u=(n-t)/(s-t),f=1-u;for(let h=0;h!==a;++h)r[h]=o[c+h]*f+o[l+h]*u;return r}},ur=class extends Qt{constructor(e,t,n,s){super(e,t,n,s)}interpolate_(e){return this.copySampleValue_(e-1)}},hr=class extends Qt{interpolate_(e,t,n,s){let r=this.resultBuffer,o=this.sampleValues,a=this.valueSize,l=e*a,c=l-a,u=this.inTangents,f=this.outTangents;if(!u||!f){let p=(n-t)/(s-t),g=1-p;for(let m=0;m!==a;++m)r[m]=o[c+m]*g+o[l+m]*p;return r}let h=a*2,d=e-1;for(let p=0;p!==a;++p){let g=o[c+p],m=o[l+p],_=d*h+p*2,x=f[_],v=f[_+1],y=e*h+p*2,S=u[y],A=u[y+1],T=bp(n,t,x,S,s);r[p]=mu(T,g,v,A,m)}return r}};function mu(i,e,t,n,s){let r=1-i;return r*r*r*e+3*r*r*i*t+3*r*i*i*n+i*i*i*s}function Mp(i,e,t,n,s){let r=1-i;return 3*r*r*(t-e)+6*r*i*(n-t)+3*i*i*(s-n)}function bp(i,e,t,n,s){let r=(i-e)/(s-e);for(let o=0;o<8;o++){let a=mu(r,e,t,n,s)-i;if(Math.abs(a)<1e-10)break;let l=Mp(r,e,t,n,s);if(Math.abs(l)<1e-10)break;r=Math.max(0,Math.min(1,r-a/l))}return r}var $e=class{constructor(e,t,n,s){if(e===void 0)throw new Error("THREE.KeyframeTrack: track name is undefined");if(t===void 0||t.length===0)throw new Error("THREE.KeyframeTrack: no keyframes in track named "+e);this.name=e,this.times=si(t,this.TimeBufferType),this.values=si(n,this.ValueBufferType),this.setInterpolation(s||this.DefaultInterpolation)}static toJSON(e){let t=e.constructor,n;if(t.toJSON!==this.toJSON)n=t.toJSON(e);else{n={name:e.name,times:si(e.times,Array),values:si(e.values,Array)};let s=e.getInterpolation();s!==e.DefaultInterpolation&&(n.interpolation=s),$s(e.settings)&&(n.settings={inTangents:si(e.settings.inTangents,Array),outTangents:si(e.settings.outTangents,Array)})}return n.type=e.ValueTypeName,n}InterpolantFactoryMethodDiscrete(e){return new ur(this.times,this.values,this.getValueSize(),e)}InterpolantFactoryMethodLinear(e){return new cr(this.times,this.values,this.getValueSize(),e)}InterpolantFactoryMethodSmooth(e){return new lr(this.times,this.values,this.getValueSize(),e)}InterpolantFactoryMethodBezier(e){let t=new hr(this.times,this.values,this.getValueSize(),e);return this.settings&&(t.inTangents=this.settings.inTangents,t.outTangents=this.settings.outTangents),t}setInterpolation(e){let t;switch(e){case ns:t=this.InterpolantFactoryMethodDiscrete;break;case er:t=this.InterpolantFactoryMethodLinear;break;case Ks:t=this.InterpolantFactoryMethodSmooth;break;case ia:t=this.InterpolantFactoryMethodBezier;break}if(t===void 0){let n="unsupported interpolation for "+this.ValueTypeName+" keyframe track named "+this.name;if(this.createInterpolant===void 0)if(e!==this.DefaultInterpolation)this.setInterpolation(this.DefaultInterpolation);else throw new Error(n);return be("KeyframeTrack:",n),this}return this.createInterpolant=t,this}getInterpolation(){switch(this.createInterpolant){case this.InterpolantFactoryMethodDiscrete:return ns;case this.InterpolantFactoryMethodLinear:return er;case this.InterpolantFactoryMethodSmooth:return Ks;case this.InterpolantFactoryMethodBezier:return ia}}getValueSize(){return this.values.length/this.times.length}shift(e){if(e!==0){let t=this.times;for(let n=0,s=t.length;n!==s;++n)t[n]+=e;$s(this.settings)&&(Yc(this.settings.inTangents,e),Yc(this.settings.outTangents,e))}return this}scale(e){if(e!==1){let t=this.times;for(let n=0,s=t.length;n!==s;++n)t[n]*=e;$s(this.settings)&&(Zc(this.settings.inTangents,e),Zc(this.settings.outTangents,e))}return this}trim(e,t){let n=this.times,s=n.length,r=0,o=s-1;for(;r!==s&&n[r]<e;)++r;for(;o!==-1&&n[o]>t;)--o;if(++o,r!==0||o!==s){r>=o&&(o=Math.max(o,1),r=o-1);let a=this.getValueSize();this.times=n.slice(r,o),this.values=this.values.slice(r*a,o*a)}return this}validate(){let e=!0,t=this.getValueSize();t-Math.floor(t)!==0&&(pe("KeyframeTrack: Invalid value size in track.",this),e=!1);let n=this.times,s=this.values,r=n.length;r===0&&(pe("KeyframeTrack: Track is empty.",this),e=!1);let o=null;for(let a=0;a!==r;a++){let l=n[a];if(typeof l=="number"&&isNaN(l)){pe("KeyframeTrack: Time is not a valid number.",this,a,l),e=!1;break}if(o!==null&&o>l){pe("KeyframeTrack: Out of order keys.",this,a,l,o),e=!1;break}o=l}if(s!==void 0&&Xd(s))for(let a=0,l=s.length;a!==l;++a){let c=s[a];if(isNaN(c)){pe("KeyframeTrack: Value is not a valid number.",this,a,c),e=!1;break}}return e}optimize(){let e=this.times.slice(),t=this.values.slice(),n=this.getValueSize(),s=this.getInterpolation()===Ks,r=e.length-1,o=1;for(let a=1;a<r;++a){let l=!1,c=e[a],u=e[a+1];if(c!==u&&(a!==1||c!==e[0]))if(s)l=!0;else{let f=a*n,h=f-n,d=f+n;for(let p=0;p!==n;++p){let g=t[f+p];if(g!==t[h+p]||g!==t[d+p]){l=!0;break}}}if(l){if(a!==o){e[o]=e[a];let f=a*n,h=o*n;for(let d=0;d!==n;++d)t[h+d]=t[f+d]}++o}}if(r>0){e[o]=e[r];for(let a=r*n,l=o*n,c=0;c!==n;++c)t[l+c]=t[a+c];++o}return o!==e.length?(this.times=e.slice(0,o),this.values=t.slice(0,o*n)):(this.times=e,this.values=t),this}clone(){let e=this.times.slice(),t=this.values.slice(),n=this.constructor,s=new n(this.name,e,t);return s.createInterpolant=this.createInterpolant,$s(this.settings)&&(s.settings={inTangents:this.settings.inTangents.slice(),outTangents:this.settings.outTangents.slice()}),s}};function Yc(i,e){for(let t=0,n=i.length;t!==n;t+=2)i[t]+=e}function Zc(i,e){for(let t=0,n=i.length;t!==n;t+=2)i[t]*=e}$e.prototype.ValueTypeName="";$e.prototype.TimeBufferType=Float32Array;$e.prototype.ValueBufferType=Float32Array;$e.prototype.DefaultInterpolation=er;var en=class extends $e{constructor(e,t,n){super(e,t,n)}};en.prototype.ValueTypeName="bool";en.prototype.ValueBufferType=Array;en.prototype.DefaultInterpolation=ns;en.prototype.InterpolantFactoryMethodLinear=void 0;en.prototype.InterpolantFactoryMethodSmooth=void 0;var fr=class extends $e{constructor(e,t,n,s){super(e,t,n,s)}};fr.prototype.ValueTypeName="color";var dr=class extends $e{constructor(e,t,n,s){super(e,t,n,s)}};dr.prototype.ValueTypeName="number";var pr=class extends Qt{constructor(e,t,n,s){super(e,t,n,s)}interpolate_(e,t,n,s){let r=this.resultBuffer,o=this.sampleValues,a=this.valueSize,l=(n-t)/(s-t),c=e*a;for(let u=c+a;c!==u;c+=4)Bt.slerpFlat(r,0,o,c-a,o,c,l);return r}},ss=class extends $e{constructor(e,t,n,s){super(e,t,n,s)}InterpolantFactoryMethodLinear(e){return new pr(this.times,this.values,this.getValueSize(),e)}};ss.prototype.ValueTypeName="quaternion";ss.prototype.InterpolantFactoryMethodSmooth=void 0;var tn=class extends $e{constructor(e,t,n){super(e,t,n)}};tn.prototype.ValueTypeName="string";tn.prototype.ValueBufferType=Array;tn.prototype.DefaultInterpolation=ns;tn.prototype.InterpolantFactoryMethodLinear=void 0;tn.prototype.InterpolantFactoryMethodSmooth=void 0;var mr=class extends $e{constructor(e,t,n,s){super(e,t,n,s)}};mr.prototype.ValueTypeName="vector";var gr=class{constructor(e,t,n){let s=this,r=!1,o=0,a=0,l,c=[];this.onStart=void 0,this.onLoad=e,this.onProgress=t,this.onError=n,this._abortController=null,this.itemStart=function(u){a++,r===!1&&s.onStart!==void 0&&s.onStart(u,o,a),r=!0},this.itemEnd=function(u){o++,s.onProgress!==void 0&&s.onProgress(u,o,a),o===a&&(r=!1,s.onLoad!==void 0&&s.onLoad())},this.itemError=function(u){s.onError!==void 0&&s.onError(u)},this.resolveURL=function(u){return u=u.normalize("NFC"),l?l(u):u},this.setURLModifier=function(u){return l=u,this},this.addHandler=function(u,f){return c.push(u,f),this},this.removeHandler=function(u){let f=c.indexOf(u);return f!==-1&&c.splice(f,2),this},this.getHandler=function(u){for(let f=0,h=c.length;f<h;f+=2){let d=c[f],p=c[f+1];if(d.global&&(d.lastIndex=0),d.test(u))return p}return null},this.abort=function(){return this.abortController.abort(),this._abortController=null,this}}get abortController(){return this._abortController||(this._abortController=new AbortController),this._abortController}},gu=new gr,_r=class{constructor(e){this.manager=e!==void 0?e:gu,this.crossOrigin="anonymous",this.withCredentials=!1,this.path="",this.resourcePath="",this.requestHeader={},this.priority="auto",this.cache="default",typeof __THREE_DEVTOOLS__<"u"&&__THREE_DEVTOOLS__.dispatchEvent(new CustomEvent("observe",{detail:this}))}load(){}loadAsync(e,t){let n=this;return new Promise(function(s,r){n.load(e,s,t,r)})}parse(){}setCrossOrigin(e){return this.crossOrigin=e,this}setWithCredentials(e){return this.withCredentials=e,this}setPath(e){return this.path=e,this}setResourcePath(e){return this.resourcePath=e,this}setRequestHeader(e){return this.requestHeader=e,this}setPriority(e){return this.priority=e,this}setCache(e){return this.cache=e,this}abort(){return this}};_r.DEFAULT_MATERIAL_NAME="__DEFAULT";var wa="\\[\\]\\.:\\/",Tp=new RegExp("["+wa+"]","g"),Aa="[^"+wa+"]",Ep="[^"+wa.replace("\\.","")+"]",wp=/((?:WC+[\/:])*)/.source.replace("WC",Aa),Ap=/(WCOD+)?/.source.replace("WCOD",Ep),Rp=/(?:\.(WC+)(?:\[(.+)\])?)?/.source.replace("WC",Aa),Cp=/\.(WC+)(?:\[(.+)\])?/.source.replace("WC",Aa),Pp=new RegExp("^"+wp+Ap+Rp+Cp+"$"),Ip=["material","materials","bones","map"],ha=class{constructor(e,t,n){let s=n||ue.parseTrackName(t);this._targetGroup=e,this._bindings=e.subscribe_(t,s)}getValue(e,t){this.bind();let n=this._targetGroup.nCachedObjects_,s=this._bindings[n];s!==void 0&&s.getValue(e,t)}setValue(e,t){let n=this._bindings;for(let s=this._targetGroup.nCachedObjects_,r=n.length;s!==r;++s)n[s].setValue(e,t)}bind(){let e=this._bindings;for(let t=this._targetGroup.nCachedObjects_,n=e.length;t!==n;++t)e[t].bind()}unbind(){let e=this._bindings;for(let t=this._targetGroup.nCachedObjects_,n=e.length;t!==n;++t)e[t].unbind()}},ue=class i{constructor(e,t,n){this.path=t,this.parsedPath=n||i.parseTrackName(t),this.node=i.findNode(e,this.parsedPath.nodeName),this.rootNode=e,this.getValue=this._getValue_unbound,this.setValue=this._setValue_unbound}static create(e,t,n){return e&&e.isAnimationObjectGroup?new i.Composite(e,t,n):new i(e,t,n)}static sanitizeNodeName(e){return e.replace(/\s/g,"_").replace(Tp,"")}static parseTrackName(e){let t=Pp.exec(e);if(t===null)throw new Error("THREE.PropertyBinding: Cannot parse trackName: "+e);let n={nodeName:t[2],objectName:t[3],objectIndex:t[4],propertyName:t[5],propertyIndex:t[6]},s=n.nodeName&&n.nodeName.lastIndexOf(".");if(s!==void 0&&s!==-1){let r=n.nodeName.substring(s+1);Ip.indexOf(r)!==-1&&(n.nodeName=n.nodeName.substring(0,s),n.objectName=r)}if(n.propertyName===null||n.propertyName.length===0)throw new Error("THREE.PropertyBinding: can not parse propertyName from trackName: "+e);return n}static findNode(e,t){if(t===void 0||t===""||t==="."||t===-1||t===e.name||t===e.uuid)return e;if(e.skeleton){let n=e.skeleton.getBoneByName(t);if(n!==void 0)return n}if(e.children){let n=function(r){for(let o=0;o<r.length;o++){let a=r[o];if(a.name===t||a.uuid===t)return a;let l=n(a.children);if(l)return l}return null},s=n(e.children);if(s)return s}return null}_getValue_unavailable(){}_setValue_unavailable(){}_getValue_direct(e,t){e[t]=this.targetObject[this.propertyName]}_getValue_array(e,t){let n=this.resolvedProperty;for(let s=0,r=n.length;s!==r;++s)e[t++]=n[s]}_getValue_arrayElement(e,t){e[t]=this.resolvedProperty[this.propertyIndex]}_getValue_toArray(e,t){this.resolvedProperty.toArray(e,t)}_setValue_direct(e,t){this.targetObject[this.propertyName]=e[t]}_setValue_direct_setNeedsUpdate(e,t){this.targetObject[this.propertyName]=e[t],this.targetObject.needsUpdate=!0}_setValue_direct_setMatrixWorldNeedsUpdate(e,t){this.targetObject[this.propertyName]=e[t],this.targetObject.matrixWorldNeedsUpdate=!0}_setValue_array(e,t){let n=this.resolvedProperty;for(let s=0,r=n.length;s!==r;++s)n[s]=e[t++]}_setValue_array_setNeedsUpdate(e,t){let n=this.resolvedProperty;for(let s=0,r=n.length;s!==r;++s)n[s]=e[t++];this.targetObject.needsUpdate=!0}_setValue_array_setMatrixWorldNeedsUpdate(e,t){let n=this.resolvedProperty;for(let s=0,r=n.length;s!==r;++s)n[s]=e[t++];this.targetObject.matrixWorldNeedsUpdate=!0}_setValue_arrayElement(e,t){this.resolvedProperty[this.propertyIndex]=e[t]}_setValue_arrayElement_setNeedsUpdate(e,t){this.resolvedProperty[this.propertyIndex]=e[t],this.targetObject.needsUpdate=!0}_setValue_arrayElement_setMatrixWorldNeedsUpdate(e,t){this.resolvedProperty[this.propertyIndex]=e[t],this.targetObject.matrixWorldNeedsUpdate=!0}_setValue_fromArray(e,t){this.resolvedProperty.fromArray(e,t)}_setValue_fromArray_setNeedsUpdate(e,t){this.resolvedProperty.fromArray(e,t),this.targetObject.needsUpdate=!0}_setValue_fromArray_setMatrixWorldNeedsUpdate(e,t){this.resolvedProperty.fromArray(e,t),this.targetObject.matrixWorldNeedsUpdate=!0}_getValue_unbound(e,t){this.bind(),this.getValue(e,t)}_setValue_unbound(e,t){this.bind(),this.setValue(e,t)}bind(){let e=this.node,t=this.parsedPath,n=t.objectName,s=t.propertyName,r=t.propertyIndex;if(e||(e=i.findNode(this.rootNode,t.nodeName),this.node=e),this.getValue=this._getValue_unavailable,this.setValue=this._setValue_unavailable,!e){be("PropertyBinding: No target node found for track: "+this.path+".");return}if(n){let c=t.objectIndex;switch(n){case"materials":if(!e.material){pe("PropertyBinding: Can not bind to material as node does not have a material.",this);return}if(!e.material.materials){pe("PropertyBinding: Can not bind to material.materials as node.material does not have a materials array.",this);return}e=e.material.materials;break;case"bones":if(!e.skeleton){pe("PropertyBinding: Can not bind to bones as node does not have a skeleton.",this);return}e=e.skeleton.bones;for(let u=0;u<e.length;u++)if(e[u].name===c){c=u;break}break;case"map":if("map"in e){e=e.map;break}if(!e.material){pe("PropertyBinding: Can not bind to material as node does not have a material.",this);return}if(!e.material.map){pe("PropertyBinding: Can not bind to material.map as node.material does not have a map.",this);return}e=e.material.map;break;default:if(e[n]===void 0){pe("PropertyBinding: Can not bind to objectName of node undefined.",this);return}e=e[n]}if(c!==void 0){if(e[c]===void 0){pe("PropertyBinding: Trying to bind to objectIndex of objectName, but is undefined.",this,e);return}e=e[c]}}let o=e[s];if(o===void 0){let c=t.nodeName;pe("PropertyBinding: Trying to update property for track: "+c+"."+s+" but it wasn't found.",e);return}let a=this.Versioning.None;this.targetObject=e,e.isMaterial===!0?a=this.Versioning.NeedsUpdate:e.isObject3D===!0&&(a=this.Versioning.MatrixWorldNeedsUpdate);let l=this.BindingType.Direct;if(r!==void 0){if(s==="morphTargetInfluences"){if(!e.geometry){pe("PropertyBinding: Can not bind to morphTargetInfluences because node does not have a geometry.",this);return}if(!e.geometry.morphAttributes){pe("PropertyBinding: Can not bind to morphTargetInfluences because node does not have a geometry.morphAttributes.",this);return}e.morphTargetDictionary[r]!==void 0&&(r=e.morphTargetDictionary[r])}l=this.BindingType.ArrayElement,this.resolvedProperty=o,this.propertyIndex=r}else o.fromArray!==void 0&&o.toArray!==void 0?(l=this.BindingType.HasFromToArray,this.resolvedProperty=o):Array.isArray(o)?(l=this.BindingType.EntireArray,this.resolvedProperty=o):this.propertyName=s;this.getValue=this.GetterByBindingType[l],this.setValue=this.SetterByBindingTypeAndVersioning[l][a]}unbind(){this.node=null,this.getValue=this._getValue_unbound,this.setValue=this._setValue_unbound}};ue.Composite=ha;ue.prototype.BindingType={Direct:0,EntireArray:1,ArrayElement:2,HasFromToArray:3};ue.prototype.Versioning={None:0,NeedsUpdate:1,MatrixWorldNeedsUpdate:2};ue.prototype.GetterByBindingType=[ue.prototype._getValue_direct,ue.prototype._getValue_array,ue.prototype._getValue_arrayElement,ue.prototype._getValue_toArray];ue.prototype.SetterByBindingTypeAndVersioning=[[ue.prototype._setValue_direct,ue.prototype._setValue_direct_setNeedsUpdate,ue.prototype._setValue_direct_setMatrixWorldNeedsUpdate],[ue.prototype._setValue_array,ue.prototype._setValue_array_setNeedsUpdate,ue.prototype._setValue_array_setMatrixWorldNeedsUpdate],[ue.prototype._setValue_arrayElement,ue.prototype._setValue_arrayElement_setNeedsUpdate,ue.prototype._setValue_arrayElement_setMatrixWorldNeedsUpdate],[ue.prototype._setValue_fromArray,ue.prototype._setValue_fromArray_setNeedsUpdate,ue.prototype._setValue_fromArray_setMatrixWorldNeedsUpdate]];var Tx=new Float32Array(1);var fa=class{static{this.prototype.isMatrix2=!0}constructor(e,t,n,s){this.elements=[1,0,0,1],e!==void 0&&this.set(e,t,n,s)}identity(){return this.set(1,0,0,1),this}fromArray(e,t=0){for(let n=0;n<4;n++)this.elements[n]=e[n+t];return this}set(e,t,n,s){let r=this.elements;return r[0]=e,r[2]=t,r[1]=n,r[3]=s,this}};var $c=new b,Js=new b,ri=new b,oi=new b,qo=new b,Np=new b,Lp=new b,Pe=class{constructor(e=new b,t=new b){this.start=e,this.end=t}set(e,t){return this.start.copy(e),this.end.copy(t),this}copy(e){return this.start.copy(e.start),this.end.copy(e.end),this}getCenter(e){return e.addVectors(this.start,this.end).multiplyScalar(.5)}delta(e){return e.subVectors(this.end,this.start)}distanceSq(){return this.start.distanceToSquared(this.end)}distance(){return this.start.distanceTo(this.end)}at(e,t){return this.delta(t).multiplyScalar(e).add(this.start)}closestPointToPointParameter(e,t){$c.subVectors(e,this.start),Js.subVectors(this.end,this.start);let n=Js.dot(Js);if(n===0)return 0;let r=Js.dot($c)/n;return t&&(r=Y(r,0,1)),r}closestPointToPoint(e,t,n){let s=this.closestPointToPointParameter(e,t);return this.delta(n).multiplyScalar(s).add(this.start)}distanceSqToLine3(e,t=Np,n=Lp){let s=10000000000000001e-32,r,o,a=this.start,l=e.start,c=this.end,u=e.end;ri.subVectors(c,a),oi.subVectors(u,l),qo.subVectors(a,l);let f=ri.dot(ri),h=oi.dot(oi),d=oi.dot(qo);if(f<=s&&h<=s)return t.copy(a),n.copy(l),t.distanceToSquared(n);if(f<=s)r=0,o=d/h,o=Y(o,0,1);else{let p=ri.dot(qo);if(h<=s)o=0,r=Y(-p/f,0,1);else{let g=ri.dot(oi),m=f*h-g*g;m!==0?r=Y((g*d-p*h)/m,0,1):r=0,o=(g*r+d)/h,o<0?(o=0,r=Y(-p/f,0,1)):o>1&&(o=1,r=Y((g-p)/f,0,1))}}return t.copy(a).addScaledVector(ri,r),n.copy(l).addScaledVector(oi,o),t.distanceToSquared(n)}applyMatrix4(e){return this.start.applyMatrix4(e),this.end.applyMatrix4(e),this}equals(e){return e.start.equals(this.start)&&e.end.equals(this.end)}clone(){return new this.constructor().copy(this)}};typeof __THREE_DEVTOOLS__<"u"&&__THREE_DEVTOOLS__.dispatchEvent(new CustomEvent("register",{detail:{revision:"187"}}));typeof window<"u"&&(window.__THREE__?be("WARNING: Multiple instances of Three.js being imported."):window.__THREE__="187");var zp=`#ifdef USE_ALPHAHASH
	if ( diffuseColor.a < getAlphaHashThreshold( vPosition ) ) discard;
#endif`,Vp=`#ifdef USE_ALPHAHASH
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
#endif`,Hp=`#ifdef USE_ALPHAMAP
	diffuseColor.a *= texture2D( alphaMap, vAlphaMapUv ).g;
#endif`,Gp=`#ifdef USE_ALPHAMAP
	uniform sampler2D alphaMap;
#endif`,Wp=`#ifdef USE_ALPHATEST
	#ifdef ALPHA_TO_COVERAGE
	diffuseColor.a = smoothstep( alphaTest, alphaTest + fwidth( diffuseColor.a ), diffuseColor.a );
	if ( diffuseColor.a == 0.0 ) discard;
	#else
	if ( diffuseColor.a < alphaTest ) discard;
	#endif
#endif`,Xp=`#ifdef USE_ALPHATEST
	uniform float alphaTest;
#endif`,qp=`#ifdef USE_AOMAP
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
#endif`,Yp=`#ifdef USE_AOMAP
	uniform sampler2D aoMap;
	uniform float aoMapIntensity;
#endif`,Zp=`#ifdef USE_BATCHING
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
#endif`,$p=`#ifdef USE_BATCHING
	mat4 batchingMatrix = getBatchingMatrix( getIndirectIndex( gl_DrawID ) );
#endif`,Jp=`vec3 transformed = vec3( position );
#ifdef USE_ALPHAHASH
	vPosition = vec3( position );
#endif`,Kp=`vec3 objectNormal = vec3( normal );
#ifdef USE_TANGENT
	vec3 objectTangent = vec3( tangent.xyz );
#endif`,jp=`float G_BlinnPhong_Implicit( ) {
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
} // validated`,Qp=`#ifdef USE_IRIDESCENCE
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
#endif`,em=`#ifdef USE_BUMPMAP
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
#endif`,tm=`#if NUM_CLIPPING_PLANES > 0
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
#endif`,nm=`#if NUM_CLIPPING_PLANES > 0
	varying vec3 vClipPosition;
	uniform vec4 clippingPlanes[ NUM_CLIPPING_PLANES ];
#endif`,im=`#if NUM_CLIPPING_PLANES > 0
	varying vec3 vClipPosition;
#endif`,sm=`#if NUM_CLIPPING_PLANES > 0
	vClipPosition = - mvPosition.xyz;
#endif`,rm=`#if defined( USE_COLOR ) || defined( USE_COLOR_ALPHA )
	diffuseColor *= vColor;
#endif`,om=`#if defined( USE_COLOR ) || defined( USE_COLOR_ALPHA )
	varying vec4 vColor;
#endif`,am=`#if defined( USE_COLOR ) || defined( USE_COLOR_ALPHA ) || defined( USE_INSTANCING_COLOR ) || defined( USE_BATCHING_COLOR )
	varying vec4 vColor;
#endif`,lm=`#if defined( USE_COLOR ) || defined( USE_COLOR_ALPHA ) || defined( USE_INSTANCING_COLOR ) || defined( USE_BATCHING_COLOR )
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
#endif`,cm=`#define PI 3.141592653589793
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
} // validated`,um=`vec3 transformedNormal = objectNormal;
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
#endif`,hm=`#ifdef USE_DISPLACEMENTMAP
	uniform sampler2D displacementMap;
	uniform float displacementScale;
	uniform float displacementBias;
#endif`,fm=`#ifdef USE_DISPLACEMENTMAP
	transformed += normalize( objectNormal ) * ( texture2D( displacementMap, vDisplacementMapUv ).x * displacementScale + displacementBias );
#endif`,dm=`#ifdef USE_EMISSIVEMAP
	vec4 emissiveColor = texture2D( emissiveMap, vEmissiveMapUv );
	#ifdef DECODE_VIDEO_TEXTURE_EMISSIVE
		emissiveColor = sRGBTransferEOTF( emissiveColor );
	#endif
	totalEmissiveRadiance *= emissiveColor.rgb;
#endif`,pm=`#ifdef USE_EMISSIVEMAP
	uniform sampler2D emissiveMap;
#endif`,mm="gl_FragColor = linearToOutputTexel( gl_FragColor );",gm=`vec4 LinearTransferOETF( in vec4 value ) {
	return value;
}
vec4 sRGBTransferEOTF( in vec4 value ) {
	return vec4( mix( pow( value.rgb * 0.9478672986 + vec3( 0.0521327014 ), vec3( 2.4 ) ), value.rgb * 0.0773993808, vec3( lessThanEqual( value.rgb, vec3( 0.04045 ) ) ) ), value.a );
}
vec4 sRGBTransferOETF( in vec4 value ) {
	return vec4( mix( pow( value.rgb, vec3( 0.41666 ) ) * 1.055 - vec3( 0.055 ), value.rgb * 12.92, vec3( lessThanEqual( value.rgb, vec3( 0.0031308 ) ) ) ), value.a );
}`,_m=`#ifdef USE_ENVMAP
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
#endif`,xm=`#ifdef USE_ENVMAP
	uniform float envMapIntensity;
	uniform mat3 envMapRotation;
	uniform samplerCube envMap;
	#ifdef ENVMAP_TYPE_PMREM
		float roughnessToMip( const in float roughness ) {
			float r = clamp( roughness, 0.0, 1.0 );
			return ENVMAP_MAX_LOD * r * ( 2.0 - r );
		}
	#endif
#endif`,ym=`#ifdef USE_ENVMAP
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
#endif`,vm=`#ifdef USE_ENVMAP
	#if defined( USE_BUMPMAP ) || defined( USE_NORMALMAP ) || defined( PHONG ) || defined( LAMBERT )
		#define ENV_WORLDPOS
	#endif
	#ifdef ENV_WORLDPOS
		
		varying vec3 vWorldPosition;
	#else
		varying vec3 vReflect;
		uniform float refractionRatio;
	#endif
#endif`,Sm=`#ifdef USE_ENVMAP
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
#endif`,Mm=`#ifdef USE_FOG
	vFogDepth = - mvPosition.z;
#endif`,bm=`#ifdef USE_FOG
	varying float vFogDepth;
#endif`,Tm=`#ifdef USE_FOG
	#ifdef FOG_EXP2
		float fogFactor = 1.0 - exp( - fogDensity * fogDensity * vFogDepth * vFogDepth );
	#else
		float fogFactor = smoothstep( fogNear, fogFar, vFogDepth );
	#endif
	gl_FragColor.rgb = mix( gl_FragColor.rgb, fogColor, fogFactor );
#endif`,Em=`#ifdef USE_FOG
	uniform vec3 fogColor;
	varying float vFogDepth;
	#ifdef FOG_EXP2
		uniform float fogDensity;
	#else
		uniform float fogNear;
		uniform float fogFar;
	#endif
#endif`,wm=`#ifdef USE_GRADIENTMAP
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
}`,Am=`#ifdef USE_LIGHTMAP
	uniform sampler2D lightMap;
	uniform float lightMapIntensity;
#endif`,Rm=`LambertMaterial material;
material.diffuseColor = diffuseColor.rgb;
material.specularStrength = specularStrength;`,Cm=`varying vec3 vViewPosition;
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
#define RE_IndirectDiffuse		RE_IndirectDiffuse_Lambert`,Pm=`uniform bool receiveShadow;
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
#include <lightprobes_pars_fragment>`,Im=`#ifdef USE_ENVMAP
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
#endif`,Nm=`ToonMaterial material;
material.diffuseColor = diffuseColor.rgb;`,Lm=`varying vec3 vViewPosition;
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
#define RE_IndirectDiffuse		RE_IndirectDiffuse_Toon`,Dm=`BlinnPhongMaterial material;
material.diffuseColor = diffuseColor.rgb;
material.specularColor = specular;
material.specularShininess = shininess;
material.specularStrength = specularStrength;`,Um=`varying vec3 vViewPosition;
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
#define RE_IndirectDiffuse		RE_IndirectDiffuse_BlinnPhong`,Om=`PhysicalMaterial material;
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
#endif`,Fm=`uniform sampler2D dfgLUT;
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
}`,Bm=`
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
#endif`,km=`#if defined( RE_IndirectDiffuse )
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
#endif`,zm=`#if defined( RE_IndirectDiffuse )
	#if defined( LAMBERT ) || defined( PHONG )
		irradiance += iblIrradiance;
	#endif
	RE_IndirectDiffuse( irradiance, geometryPosition, geometryNormal, geometryViewDir, geometryClearcoatNormal, material, reflectedLight );
#endif
#if defined( RE_IndirectSpecular )
	RE_IndirectSpecular( radiance, iblIrradiance, clearcoatRadiance, geometryPosition, geometryNormal, geometryViewDir, geometryClearcoatNormal, material, reflectedLight );
#endif`,Vm=`#if NUM_LIGHT_PROBE_GRIDS > 0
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
#endif`,Hm=`#if defined( USE_LOGARITHMIC_DEPTH_BUFFER )
	gl_FragDepth = vIsPerspective == 0.0 ? gl_FragCoord.z : log2( vFragDepth ) * logDepthBufFC * 0.5;
#endif`,Gm=`#if defined( USE_LOGARITHMIC_DEPTH_BUFFER )
	uniform float logDepthBufFC;
	varying float vFragDepth;
	varying float vIsPerspective;
#endif`,Wm=`#ifdef USE_LOGARITHMIC_DEPTH_BUFFER
	varying float vFragDepth;
	varying float vIsPerspective;
#endif`,Xm=`#ifdef USE_LOGARITHMIC_DEPTH_BUFFER
	vFragDepth = 1.0 + gl_Position.w;
	vIsPerspective = float( isPerspectiveMatrix( projectionMatrix ) );
#endif`,qm=`#ifdef USE_MAP
	vec4 sampledDiffuseColor = texture2D( map, vMapUv );
	#ifdef DECODE_VIDEO_TEXTURE
		sampledDiffuseColor = sRGBTransferEOTF( sampledDiffuseColor );
	#endif
	diffuseColor *= sampledDiffuseColor;
#endif`,Ym=`#ifdef USE_MAP
	uniform sampler2D map;
#endif`,Zm=`#if defined( USE_MAP ) || defined( USE_ALPHAMAP )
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
#endif`,$m=`#if defined( USE_POINTS_UV )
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
#endif`,Jm=`float metalnessFactor = metalness;
#ifdef USE_METALNESSMAP
	vec4 texelMetalness = texture2D( metalnessMap, vMetalnessMapUv );
	metalnessFactor *= texelMetalness.b;
#endif`,Km=`#ifdef USE_METALNESSMAP
	uniform sampler2D metalnessMap;
#endif`,jm=`#ifdef USE_INSTANCING_MORPH
	float morphTargetInfluences[ MORPHTARGETS_COUNT ];
	float morphTargetBaseInfluence = texelFetch( morphTexture, ivec2( 0, gl_InstanceID ), 0 ).r;
	for ( int i = 0; i < MORPHTARGETS_COUNT; i ++ ) {
		morphTargetInfluences[i] =  texelFetch( morphTexture, ivec2( i + 1, gl_InstanceID ), 0 ).r;
	}
#endif`,Qm=`#if defined( USE_MORPHCOLORS )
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
#endif`,eg=`#ifdef USE_MORPHNORMALS
	objectNormal *= morphTargetBaseInfluence;
	for ( int i = 0; i < MORPHTARGETS_COUNT; i ++ ) {
		if ( morphTargetInfluences[ i ] != 0.0 ) objectNormal += getMorph( gl_VertexID, i, 1 ).xyz * morphTargetInfluences[ i ];
	}
#endif`,tg=`#ifdef USE_MORPHTARGETS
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
#endif`,ng=`#ifdef USE_MORPHTARGETS
	transformed *= morphTargetBaseInfluence;
	for ( int i = 0; i < MORPHTARGETS_COUNT; i ++ ) {
		if ( morphTargetInfluences[ i ] != 0.0 ) transformed += getMorph( gl_VertexID, i, 0 ).xyz * morphTargetInfluences[ i ];
	}
#endif`,ig=`float faceDirection = gl_FrontFacing ? 1.0 : - 1.0;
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
vec3 nonPerturbedNormal = normal;`,sg=`#ifdef USE_NORMALMAP_OBJECTSPACE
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
#endif`,rg=`#ifndef FLAT_SHADED
	varying vec3 vNormal;
	#ifdef USE_TANGENT
		varying vec3 vTangent;
		varying vec3 vBitangent;
	#endif
#endif`,og=`#ifndef FLAT_SHADED
	varying vec3 vNormal;
	#ifdef USE_TANGENT
		varying vec3 vTangent;
		varying vec3 vBitangent;
	#endif
#endif`,ag=`#ifndef FLAT_SHADED
	vNormal = normalize( transformedNormal );
	#ifdef USE_TANGENT
		vTangent = normalize( transformedTangent );
		vBitangent = normalize( cross( vNormal, vTangent ) * tangent.w );
		#ifdef FLIP_SIDED
			vBitangent = - vBitangent;
		#endif
	#endif
#endif`,lg=`#ifdef USE_NORMALMAP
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
#endif`,cg=`#ifdef USE_CLEARCOAT
	vec3 clearcoatNormal = nonPerturbedNormal;
#endif`,ug=`#ifdef USE_CLEARCOAT_NORMALMAP
	vec3 clearcoatMapN = texture2D( clearcoatNormalMap, vClearcoatNormalMapUv ).xyz * 2.0 - 1.0;
	clearcoatMapN.xy *= clearcoatNormalScale;
	clearcoatNormal = normalize( tbn2 * clearcoatMapN );
#endif`,hg=`#ifdef USE_CLEARCOATMAP
	uniform sampler2D clearcoatMap;
#endif
#ifdef USE_CLEARCOAT_NORMALMAP
	uniform sampler2D clearcoatNormalMap;
	uniform vec2 clearcoatNormalScale;
#endif
#ifdef USE_CLEARCOAT_ROUGHNESSMAP
	uniform sampler2D clearcoatRoughnessMap;
#endif`,fg=`#ifdef USE_IRIDESCENCEMAP
	uniform sampler2D iridescenceMap;
#endif
#ifdef USE_IRIDESCENCE_THICKNESSMAP
	uniform sampler2D iridescenceThicknessMap;
#endif`,dg=`#ifdef OPAQUE
diffuseColor.a = 1.0;
#endif
#ifdef USE_TRANSMISSION
diffuseColor.a *= material.transmissionAlpha;
#endif
gl_FragColor = vec4( outgoingLight, diffuseColor.a );`,pg=`vec3 packNormalToRGB( const in vec3 normal ) {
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
}`,mg=`#ifdef PREMULTIPLIED_ALPHA
	gl_FragColor.rgb *= gl_FragColor.a;
#endif`,gg=`vec4 mvPosition = vec4( transformed, 1.0 );
#ifdef USE_BATCHING
	mvPosition = batchingMatrix * mvPosition;
#endif
#ifdef USE_INSTANCING
	mvPosition = instanceMatrix * mvPosition;
#endif
mvPosition = modelViewMatrix * mvPosition;
gl_Position = projectionMatrix * mvPosition;`,_g=`#ifdef DITHERING
	gl_FragColor.rgb = dithering( gl_FragColor.rgb );
#endif`,xg=`#ifdef DITHERING
	vec3 dithering( vec3 color ) {
		float grid_position = rand( gl_FragCoord.xy );
		vec3 dither_shift_RGB = vec3( 0.25 / 255.0, -0.25 / 255.0, 0.25 / 255.0 );
		dither_shift_RGB = mix( 2.0 * dither_shift_RGB, -2.0 * dither_shift_RGB, grid_position );
		return color + dither_shift_RGB;
	}
#endif`,yg=`float roughnessFactor = roughness;
#ifdef USE_ROUGHNESSMAP
	vec4 texelRoughness = texture2D( roughnessMap, vRoughnessMapUv );
	roughnessFactor *= texelRoughness.g;
#endif`,vg=`#ifdef USE_ROUGHNESSMAP
	uniform sampler2D roughnessMap;
#endif`,Sg=`#if NUM_SPOT_LIGHT_COORDS > 0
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
#endif`,Mg=`#if NUM_SPOT_LIGHT_COORDS > 0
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
#endif`,bg=`#if ( defined( USE_SHADOWMAP ) && ( NUM_DIR_LIGHT_SHADOWS > 0 || NUM_SUN_LIGHT_SHADOWS > 0 || NUM_POINT_LIGHT_SHADOWS > 0 ) ) || ( NUM_SPOT_LIGHT_COORDS > 0 )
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
#endif`,Tg=`float getShadowMask() {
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
}`,Eg=`#ifdef USE_SKINNING
	mat4 boneMatX = getBoneMatrix( skinIndex.x );
	mat4 boneMatY = getBoneMatrix( skinIndex.y );
	mat4 boneMatZ = getBoneMatrix( skinIndex.z );
	mat4 boneMatW = getBoneMatrix( skinIndex.w );
#endif`,wg=`#ifdef USE_SKINNING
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
#endif`,Ag=`#ifdef USE_SKINNING
	vec4 skinVertex = bindMatrix * vec4( transformed, 1.0 );
	vec4 skinned = vec4( 0.0 );
	skinned += boneMatX * skinVertex * skinWeight.x;
	skinned += boneMatY * skinVertex * skinWeight.y;
	skinned += boneMatZ * skinVertex * skinWeight.z;
	skinned += boneMatW * skinVertex * skinWeight.w;
	transformed = ( bindMatrixInverse * skinned ).xyz;
#endif`,Rg=`#ifdef USE_SKINNING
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
#endif`,Cg=`float specularStrength;
#ifdef USE_SPECULARMAP
	vec4 texelSpecular = texture2D( specularMap, vSpecularMapUv );
	specularStrength = texelSpecular.r;
#else
	specularStrength = 1.0;
#endif`,Pg=`#ifdef USE_SPECULARMAP
	uniform sampler2D specularMap;
#endif`,Ig=`#if defined( TONE_MAPPING )
	gl_FragColor.rgb = toneMapping( gl_FragColor.rgb );
#endif`,Ng=`#ifndef saturate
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
vec3 CustomToneMapping( vec3 color ) { return color; }`,Lg=`#ifdef USE_TRANSMISSION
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
#endif`,Dg=`#ifdef USE_TRANSMISSION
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
#endif`,Ug=`#if defined( USE_UV ) || defined( USE_ANISOTROPY )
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
#endif`,Og=`#if defined( USE_UV ) || defined( USE_ANISOTROPY )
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
#endif`,Fg=`#if defined( USE_UV ) || defined( USE_ANISOTROPY )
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
#endif`,Bg=`#if defined( USE_ENVMAP ) || defined( DISTANCE ) || defined ( USE_SHADOWMAP ) || defined ( USE_TRANSMISSION ) || NUM_SPOT_LIGHT_COORDS > 0
	vec4 worldPosition = vec4( transformed, 1.0 );
	#ifdef USE_BATCHING
		worldPosition = batchingMatrix * worldPosition;
	#endif
	#ifdef USE_INSTANCING
		worldPosition = instanceMatrix * worldPosition;
	#endif
	worldPosition = modelMatrix * worldPosition;
#endif`,kg=`varying vec2 vUv;
uniform mat3 uvTransform;
void main() {
	vUv = ( uvTransform * vec3( uv, 1 ) ).xy;
	gl_Position = vec4( position.xy, 1.0, 1.0 );
}`,zg=`uniform sampler2D t2D;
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
}`,Vg=`varying vec3 vWorldDirection;
#include <common>
void main() {
	vWorldDirection = transformDirection( position, modelMatrix );
	#include <begin_vertex>
	#include <project_vertex>
	gl_Position.z = gl_Position.w;
}`,Hg=`uniform float backgroundBlurriness;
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
}`,Gg=`varying vec3 vWorldDirection;
#include <common>
void main() {
	vWorldDirection = transformDirection( position, modelMatrix );
	#include <begin_vertex>
	#include <project_vertex>
	gl_Position.z = gl_Position.w;
}`,Wg=`uniform samplerCube tCube;
uniform float tFlip;
uniform float opacity;
varying vec3 vWorldDirection;
void main() {
	vec4 texColor = textureCube( tCube, vec3( tFlip * vWorldDirection.x, vWorldDirection.yz ) );
	gl_FragColor = texColor;
	gl_FragColor.a *= opacity;
	#include <tonemapping_fragment>
	#include <colorspace_fragment>
}`,Xg=`#include <common>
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
}`,qg=`#if DEPTH_PACKING == 3200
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
}`,Yg=`#define DISTANCE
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
}`,Zg=`#define DISTANCE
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
}`,$g=`varying vec3 vWorldDirection;
#include <common>
void main() {
	vWorldDirection = transformDirection( position, modelMatrix );
	#include <begin_vertex>
	#include <project_vertex>
}`,Jg=`uniform sampler2D tEquirect;
varying vec3 vWorldDirection;
#include <common>
void main() {
	vec3 direction = normalize( vWorldDirection );
	vec2 sampleUV = equirectUv( direction );
	gl_FragColor = texture2D( tEquirect, sampleUV );
	#include <tonemapping_fragment>
	#include <colorspace_fragment>
}`,Kg=`uniform float scale;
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
}`,jg=`uniform vec3 diffuse;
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
}`,Qg=`#include <common>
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
}`,e0=`uniform vec3 diffuse;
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
}`,t0=`#define LAMBERT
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
}`,n0=`#define LAMBERT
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
}`,i0=`#define MATCAP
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
}`,s0=`#define MATCAP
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
}`,r0=`#define NORMAL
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
}`,o0=`#define NORMAL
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
}`,a0=`#define PHONG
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
}`,l0=`#define PHONG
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
}`,c0=`#define STANDARD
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
}`,u0=`#define STANDARD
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
}`,h0=`#define TOON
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
}`,f0=`#define TOON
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
}`,d0=`uniform float size;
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
}`,p0=`uniform vec3 diffuse;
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
}`,m0=`#include <common>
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
}`,g0=`uniform vec3 color;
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
}`,_0=`uniform float rotation;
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
}`,x0=`uniform vec3 diffuse;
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
}`,$={alphahash_fragment:zp,alphahash_pars_fragment:Vp,alphamap_fragment:Hp,alphamap_pars_fragment:Gp,alphatest_fragment:Wp,alphatest_pars_fragment:Xp,aomap_fragment:qp,aomap_pars_fragment:Yp,batching_pars_vertex:Zp,batching_vertex:$p,begin_vertex:Jp,beginnormal_vertex:Kp,bsdfs:jp,iridescence_fragment:Qp,bumpmap_pars_fragment:em,clipping_planes_fragment:tm,clipping_planes_pars_fragment:nm,clipping_planes_pars_vertex:im,clipping_planes_vertex:sm,color_fragment:rm,color_pars_fragment:om,color_pars_vertex:am,color_vertex:lm,common:cm,defaultnormal_vertex:um,displacementmap_pars_vertex:hm,displacementmap_vertex:fm,emissivemap_fragment:dm,emissivemap_pars_fragment:pm,colorspace_fragment:mm,colorspace_pars_fragment:gm,envmap_fragment:_m,envmap_common_pars_fragment:xm,envmap_pars_fragment:ym,envmap_pars_vertex:vm,envmap_physical_pars_fragment:Im,envmap_vertex:Sm,fog_vertex:Mm,fog_pars_vertex:bm,fog_fragment:Tm,fog_pars_fragment:Em,gradientmap_pars_fragment:wm,lightmap_pars_fragment:Am,lights_lambert_fragment:Rm,lights_lambert_pars_fragment:Cm,lights_pars_begin:Pm,lights_toon_fragment:Nm,lights_toon_pars_fragment:Lm,lights_phong_fragment:Dm,lights_phong_pars_fragment:Um,lights_physical_fragment:Om,lights_physical_pars_fragment:Fm,lights_fragment_begin:Bm,lights_fragment_maps:km,lights_fragment_end:zm,lightprobes_pars_fragment:Vm,logdepthbuf_fragment:Hm,logdepthbuf_pars_fragment:Gm,logdepthbuf_pars_vertex:Wm,logdepthbuf_vertex:Xm,map_fragment:qm,map_pars_fragment:Ym,map_particle_fragment:Zm,map_particle_pars_fragment:$m,metalnessmap_fragment:Jm,metalnessmap_pars_fragment:Km,morphinstance_vertex:jm,morphcolor_vertex:Qm,morphnormal_vertex:eg,morphtarget_pars_vertex:tg,morphtarget_vertex:ng,normal_fragment_begin:ig,normal_fragment_maps:sg,normal_pars_fragment:rg,normal_pars_vertex:og,normal_vertex:ag,normalmap_pars_fragment:lg,clearcoat_normal_fragment_begin:cg,clearcoat_normal_fragment_maps:ug,clearcoat_pars_fragment:hg,iridescence_pars_fragment:fg,opaque_fragment:dg,packing:pg,premultiplied_alpha_fragment:mg,project_vertex:gg,dithering_fragment:_g,dithering_pars_fragment:xg,roughnessmap_fragment:yg,roughnessmap_pars_fragment:vg,shadowmap_pars_fragment:Sg,shadowmap_pars_vertex:Mg,shadowmap_vertex:bg,shadowmask_pars_fragment:Tg,skinbase_vertex:Eg,skinning_pars_vertex:wg,skinning_vertex:Ag,skinnormal_vertex:Rg,specularmap_fragment:Cg,specularmap_pars_fragment:Pg,tonemapping_fragment:Ig,tonemapping_pars_fragment:Ng,transmission_fragment:Lg,transmission_pars_fragment:Dg,uv_pars_fragment:Ug,uv_pars_vertex:Og,uv_vertex:Fg,worldpos_vertex:Bg,background_vert:kg,background_frag:zg,backgroundCube_vert:Vg,backgroundCube_frag:Hg,cube_vert:Gg,cube_frag:Wg,depth_vert:Xg,depth_frag:qg,distance_vert:Yg,distance_frag:Zg,equirect_vert:$g,equirect_frag:Jg,linedashed_vert:Kg,linedashed_frag:jg,meshbasic_vert:Qg,meshbasic_frag:e0,meshlambert_vert:t0,meshlambert_frag:n0,meshmatcap_vert:i0,meshmatcap_frag:s0,meshnormal_vert:r0,meshnormal_frag:o0,meshphong_vert:a0,meshphong_frag:l0,meshphysical_vert:c0,meshphysical_frag:u0,meshtoon_vert:h0,meshtoon_frag:f0,points_vert:d0,points_frag:p0,shadow_vert:m0,shadow_frag:g0,sprite_vert:_0,sprite_frag:x0},k={common:{diffuse:{value:new we(16777215)},opacity:{value:1},map:{value:null},mapTransform:{value:new X},alphaMap:{value:null},alphaMapTransform:{value:new X},alphaTest:{value:0}},specularmap:{specularMap:{value:null},specularMapTransform:{value:new X}},envmap:{envMap:{value:null},envMapRotation:{value:new X},reflectivity:{value:1},ior:{value:1.5},refractionRatio:{value:.98},dfgLUT:{value:null}},aomap:{aoMap:{value:null},aoMapIntensity:{value:1},aoMapTransform:{value:new X}},lightmap:{lightMap:{value:null},lightMapIntensity:{value:1},lightMapTransform:{value:new X}},bumpmap:{bumpMap:{value:null},bumpMapTransform:{value:new X},bumpScale:{value:1}},normalmap:{normalMap:{value:null},normalMapTransform:{value:new X},normalScale:{value:new re(1,1)}},displacementmap:{displacementMap:{value:null},displacementMapTransform:{value:new X},displacementScale:{value:1},displacementBias:{value:0}},emissivemap:{emissiveMap:{value:null},emissiveMapTransform:{value:new X}},metalnessmap:{metalnessMap:{value:null},metalnessMapTransform:{value:new X}},roughnessmap:{roughnessMap:{value:null},roughnessMapTransform:{value:new X}},gradientmap:{gradientMap:{value:null}},fog:{fogDensity:{value:25e-5},fogNear:{value:1},fogFar:{value:2e3},fogColor:{value:new we(16777215)}},lights:{ambientLightColor:{value:[]},lightProbe:{value:[]},sunLights:{value:[],properties:{direction:{},color:{}}},sunLightShadows:{value:[],properties:{shadowIntensity:1,shadowBias:{},shadowNormalBias:{},shadowRadius:{},shadowMapSize:{}}},sunShadowMatrix:{value:[]},sunShadowCascade:{value:[]},directionalLights:{value:[],properties:{direction:{},color:{}}},directionalLightShadows:{value:[],properties:{shadowIntensity:1,shadowBias:{},shadowNormalBias:{},shadowRadius:{},shadowMapSize:{}}},directionalShadowMatrix:{value:[]},spotLights:{value:[],properties:{color:{},position:{},direction:{},distance:{},coneCos:{},penumbraCos:{},decay:{}}},spotLightShadows:{value:[],properties:{shadowIntensity:1,shadowBias:{},shadowNormalBias:{},shadowRadius:{},shadowMapSize:{}}},spotLightMap:{value:[]},spotLightMatrix:{value:[]},pointLights:{value:[],properties:{color:{},position:{},decay:{},distance:{}}},pointLightShadows:{value:[],properties:{shadowIntensity:1,shadowBias:{},shadowNormalBias:{},shadowRadius:{},shadowMapSize:{},shadowCameraNear:{},shadowCameraFar:{}}},pointShadowMatrix:{value:[]},hemisphereLights:{value:[],properties:{direction:{},skyColor:{},groundColor:{}}},rectAreaLights:{value:[],properties:{color:{},position:{},width:{},height:{}}},ltc_1:{value:null},ltc_2:{value:null},probesSH:{value:[]},probesMin:{value:[]},probesMax:{value:[]},probesResolution:{value:[]}},points:{diffuse:{value:new we(16777215)},opacity:{value:1},size:{value:1},scale:{value:1},map:{value:null},alphaMap:{value:null},alphaMapTransform:{value:new X},alphaTest:{value:0},uvTransform:{value:new X}},sprite:{diffuse:{value:new we(16777215)},opacity:{value:1},center:{value:new re(.5,.5)},rotation:{value:0},map:{value:null},mapTransform:{value:new X},alphaMap:{value:null},alphaMapTransform:{value:new X},alphaTest:{value:0}}},_u={basic:{uniforms:ze([k.common,k.specularmap,k.envmap,k.aomap,k.lightmap,k.fog]),vertexShader:$.meshbasic_vert,fragmentShader:$.meshbasic_frag},lambert:{uniforms:ze([k.common,k.specularmap,k.envmap,k.aomap,k.lightmap,k.emissivemap,k.bumpmap,k.normalmap,k.displacementmap,k.fog,k.lights,{emissive:{value:new we(0)},envMapIntensity:{value:1}}]),vertexShader:$.meshlambert_vert,fragmentShader:$.meshlambert_frag},phong:{uniforms:ze([k.common,k.specularmap,k.envmap,k.aomap,k.lightmap,k.emissivemap,k.bumpmap,k.normalmap,k.displacementmap,k.fog,k.lights,{emissive:{value:new we(0)},specular:{value:new we(1118481)},shininess:{value:30},envMapIntensity:{value:1}}]),vertexShader:$.meshphong_vert,fragmentShader:$.meshphong_frag},standard:{uniforms:ze([k.common,k.envmap,k.aomap,k.lightmap,k.emissivemap,k.bumpmap,k.normalmap,k.displacementmap,k.roughnessmap,k.metalnessmap,k.fog,k.lights,{emissive:{value:new we(0)},roughness:{value:1},metalness:{value:0},envMapIntensity:{value:1}}]),vertexShader:$.meshphysical_vert,fragmentShader:$.meshphysical_frag},toon:{uniforms:ze([k.common,k.aomap,k.lightmap,k.emissivemap,k.bumpmap,k.normalmap,k.displacementmap,k.gradientmap,k.fog,k.lights,{emissive:{value:new we(0)}}]),vertexShader:$.meshtoon_vert,fragmentShader:$.meshtoon_frag},matcap:{uniforms:ze([k.common,k.bumpmap,k.normalmap,k.displacementmap,k.fog,{matcap:{value:null}}]),vertexShader:$.meshmatcap_vert,fragmentShader:$.meshmatcap_frag},points:{uniforms:ze([k.points,k.fog]),vertexShader:$.points_vert,fragmentShader:$.points_frag},dashed:{uniforms:ze([k.common,k.fog,{scale:{value:1},dashSize:{value:1},totalSize:{value:2}}]),vertexShader:$.linedashed_vert,fragmentShader:$.linedashed_frag},depth:{uniforms:ze([k.common,k.displacementmap]),vertexShader:$.depth_vert,fragmentShader:$.depth_frag},normal:{uniforms:ze([k.common,k.bumpmap,k.normalmap,k.displacementmap,{opacity:{value:1}}]),vertexShader:$.meshnormal_vert,fragmentShader:$.meshnormal_frag},sprite:{uniforms:ze([k.sprite,k.fog]),vertexShader:$.sprite_vert,fragmentShader:$.sprite_frag},background:{uniforms:{uvTransform:{value:new X},t2D:{value:null},backgroundIntensity:{value:1}},vertexShader:$.background_vert,fragmentShader:$.background_frag},backgroundCube:{uniforms:{envMap:{value:null},backgroundBlurriness:{value:0},backgroundIntensity:{value:1},backgroundRotation:{value:new X}},vertexShader:$.backgroundCube_vert,fragmentShader:$.backgroundCube_frag},cube:{uniforms:{tCube:{value:null},tFlip:{value:-1},opacity:{value:1}},vertexShader:$.cube_vert,fragmentShader:$.cube_frag},equirect:{uniforms:{tEquirect:{value:null}},vertexShader:$.equirect_vert,fragmentShader:$.equirect_frag},distance:{uniforms:ze([k.common,k.displacementmap,{referencePosition:{value:new b},nearDistance:{value:1},farDistance:{value:1e3}}]),vertexShader:$.distance_vert,fragmentShader:$.distance_frag},shadow:{uniforms:ze([k.lights,k.fog,{color:{value:new we(0)},opacity:{value:1}}]),vertexShader:$.shadow_vert,fragmentShader:$.shadow_frag}};_u.physical={uniforms:ze([_u.standard.uniforms,{clearcoat:{value:0},clearcoatMap:{value:null},clearcoatMapTransform:{value:new X},clearcoatNormalMap:{value:null},clearcoatNormalMapTransform:{value:new X},clearcoatNormalScale:{value:new re(1,1)},clearcoatRoughness:{value:0},clearcoatRoughnessMap:{value:null},clearcoatRoughnessMapTransform:{value:new X},diffuseRoughness:{value:0},diffuseRoughnessMap:{value:null},diffuseRoughnessMapTransform:{value:new X},dispersion:{value:0},retroreflectivity:{value:0},iridescence:{value:0},iridescenceMap:{value:null},iridescenceMapTransform:{value:new X},iridescenceIOR:{value:1.3},iridescenceThicknessMinimum:{value:100},iridescenceThicknessMaximum:{value:400},iridescenceThicknessMap:{value:null},iridescenceThicknessMapTransform:{value:new X},sheen:{value:0},sheenColor:{value:new we(0)},sheenColorMap:{value:null},sheenColorMapTransform:{value:new X},sheenRoughness:{value:1},sheenRoughnessMap:{value:null},sheenRoughnessMapTransform:{value:new X},transmission:{value:0},transmissionMap:{value:null},transmissionMapTransform:{value:new X},transmissionSamplerSize:{value:new re},transmissionSamplerMap:{value:null},thickness:{value:0},thicknessMap:{value:null},thicknessMapTransform:{value:new X},attenuationDistance:{value:0},attenuationColor:{value:new we(0)},specularColor:{value:new we(1,1,1)},specularColorMap:{value:null},specularColorMapTransform:{value:new X},specularIntensity:{value:1},specularIntensityMap:{value:null},specularIntensityMapTransform:{value:new X},anisotropyVector:{value:new re},anisotropyMap:{value:null},anisotropyMapTransform:{value:new X}}]),vertexShader:$.meshphysical_vert,fragmentShader:$.meshphysical_frag};var y0=new X;y0.set(-1,0,0,0,1,0,0,0,1);var BT={[pa]:"LINEAR_TONE_MAPPING",[ma]:"REINHARD_TONE_MAPPING",[ga]:"CINEON_TONE_MAPPING",[_a]:"ACES_FILMIC_TONE_MAPPING",[ya]:"AGX_TONE_MAPPING",[va]:"NEUTRAL_TONE_MAPPING",[xa]:"CUSTOM_TONE_MAPPING"};var kT=new Float32Array(16),zT=new Float32Array(9),VT=new Float32Array(4);var HT={[pa]:"Linear",[ma]:"Reinhard",[ga]:"Cineon",[_a]:"ACESFilmic",[ya]:"AgX",[va]:"Neutral",[xa]:"Custom"};var GT={[Jc]:"SHADOWMAP_TYPE_PCF",[Kc]:"SHADOWMAP_TYPE_VSM"};var WT={[tu]:"ENVMAP_MODE_REFRACTION"};var XT={[jc]:"ENVMAP_BLENDING_MULTIPLY",[Qc]:"ENVMAP_BLENDING_MIX",[eu]:"ENVMAP_BLENDING_ADD"};var v0=new X;v0.set(-1,0,0,0,1,0,0,0,1);var qT=new Uint16Array([12469,15057,12620,14925,13266,14620,13807,14376,14323,13990,14545,13625,14713,13328,14840,12882,14931,12528,14996,12233,15039,11829,15066,11525,15080,11295,15085,10976,15082,10705,15073,10495,13880,14564,13898,14542,13977,14430,14158,14124,14393,13732,14556,13410,14702,12996,14814,12596,14891,12291,14937,11834,14957,11489,14958,11194,14943,10803,14921,10506,14893,10278,14858,9960,14484,14039,14487,14025,14499,13941,14524,13740,14574,13468,14654,13106,14743,12678,14818,12344,14867,11893,14889,11509,14893,11180,14881,10751,14852,10428,14812,10128,14765,9754,14712,9466,14764,13480,14764,13475,14766,13440,14766,13347,14769,13070,14786,12713,14816,12387,14844,11957,14860,11549,14868,11215,14855,10751,14825,10403,14782,10044,14729,9651,14666,9352,14599,9029,14967,12835,14966,12831,14963,12804,14954,12723,14936,12564,14917,12347,14900,11958,14886,11569,14878,11247,14859,10765,14828,10401,14784,10011,14727,9600,14660,9289,14586,8893,14508,8533,15111,12234,15110,12234,15104,12216,15092,12156,15067,12010,15028,11776,14981,11500,14942,11205,14902,10752,14861,10393,14812,9991,14752,9570,14682,9252,14603,8808,14519,8445,14431,8145,15209,11449,15208,11451,15202,11451,15190,11438,15163,11384,15117,11274,15055,10979,14994,10648,14932,10343,14871,9936,14803,9532,14729,9218,14645,8742,14556,8381,14461,8020,14365,7603,15273,10603,15272,10607,15267,10619,15256,10631,15231,10614,15182,10535,15118,10389,15042,10167,14963,9787,14883,9447,14800,9115,14710,8665,14615,8318,14514,7911,14411,7507,14279,7198,15314,9675,15313,9683,15309,9712,15298,9759,15277,9797,15229,9773,15166,9668,15084,9487,14995,9274,14898,8910,14800,8539,14697,8234,14590,7790,14479,7409,14367,7067,14178,6621,15337,8619,15337,8631,15333,8677,15325,8769,15305,8871,15264,8940,15202,8909,15119,8775,15022,8565,14916,8328,14804,8009,14688,7614,14569,7287,14448,6888,14321,6483,14088,6171,15350,7402,15350,7419,15347,7480,15340,7613,15322,7804,15287,7973,15229,8057,15148,8012,15046,7846,14933,7611,14810,7357,14682,7069,14552,6656,14421,6316,14251,5948,14007,5528,15356,5942,15356,5977,15353,6119,15348,6294,15332,6551,15302,6824,15249,7044,15171,7122,15070,7050,14949,6861,14818,6611,14679,6349,14538,6067,14398,5651,14189,5311,13935,4958,15359,4123,15359,4153,15356,4296,15353,4646,15338,5160,15311,5508,15263,5829,15188,6042,15088,6094,14966,6001,14826,5796,14678,5543,14527,5287,14377,4985,14133,4586,13869,4257,15360,1563,15360,1642,15358,2076,15354,2636,15341,3350,15317,4019,15273,4429,15203,4732,15105,4911,14981,4932,14836,4818,14679,4621,14517,4386,14359,4156,14083,3795,13808,3437,15360,122,15360,137,15358,285,15355,636,15344,1274,15322,2177,15281,2765,15215,3223,15120,3451,14995,3569,14846,3567,14681,3466,14511,3305,14344,3121,14037,2800,13753,2467,15360,0,15360,1,15359,21,15355,89,15346,253,15325,479,15287,796,15225,1148,15133,1492,15008,1749,14856,1882,14685,1886,14506,1783,14324,1608,13996,1398,13702,1183]);var nn=Math.PI*2,En=(i,e,t)=>i<e?e:i>t?t:i;var Ve=(i=1,e)=>e===void 0?Math.random()*i:i+Math.random()*(e-i),kt=i=>i[Math.random()*i.length|0],Tt=(i,e)=>{let t=(e-i)%nn;return t>Math.PI&&(t-=nn),t<-Math.PI&&(t+=nn),t},vr=i=>(i=Math.max(0,Math.ceil(i)),(i/60|0)+":"+String(i%60).padStart(2,"0")),_e=(i,e)=>Math.sqrt(i*i+e*e);var Sr={N:10,C:12,H:4.2,T:1,CEIL:10,OUTER:1,P:4.8};function xu(i,e,t,n,s,r){let o=new jt(n,s,r);o.translate(i,e+s/2,t);let a=o.index.array,l=[],c=[];for(let d of o.groups){if(d.materialIndex===3)continue;let p=d.materialIndex===2?c:l;for(let g=d.start;g<d.start+d.count;g++)p.push(a[g])}let u=d=>{let p=o.clone();return p.setIndex(d),p.clearGroups(),p.toNonIndexed()},f=u(l),h=u(c);return o.dispose(),{side:f,top:h}}function Ca(i,e){let t=i.attributes.position,n=i.attributes.normal,s=i.attributes.uv,r=new Float32Array(t.count*3);for(let o=0;o<t.count;o++){let a=t.getX(o),l=t.getY(o),c=t.getZ(o),u=Math.abs(n.getX(o)),f=Math.abs(n.getZ(o)),h=1;if(e==="side"){s.setXY(o,(u>f?c:a)/2.25,l/2.25);let d=Math.min(1,Math.max(0,l/3.4));h=.62+.38*d*d*(3-2*d)}else if(e==="paper"){s.setXY(o,(u>f?c:a)/3.7,l/3.48);let d=Math.min(1,Math.max(0,l/4));h=.7+.3*d*d*(3-2*d)}else e==="top"?(s.setXY(o,a/2,c/2),h=.9):e==="floor"?s.setXY(o,(a-Sr.P/2)/Sr.P+.5,(c-Sr.P/2)/Sr.P+.5):(s.setXY(o,(u>f?c:a)/1.2,l/1.2),h=.8+.2*Math.min(1,l/2));r[o*3]=r[o*3+1]=r[o*3+2]=h}return i.setAttribute("color",new Ce(r,3)),i}var rt=(i=0,e=0,t=0)=>new b(i,e,t),Rn={W:96,D:72,H:11.6,OFF:37,T:1,WALL:5.5,CEIL:14.5},S0=[[-48,19.8,-35,21],[-24,18.5,-22.8,36],[-12,22.8,-1,24],[-4,13.5,-1.3,22.8],[10,21,11.3,36],[24,22.75,36,24],[34.75,13.5,36,22.75],[-36,7.7,-22,9],[-36,-7.5,-34.65,7.7],[-23,.3,-22,7.7],[-11,.9,-7.4,4.5],[6,-.3,9.6,3.3],[19.5,-1.5,22.5,12],[22.5,-1.5,35.5,1.5],[-48,-19.4,-33,-18],[-22.5,-14.25,-19.75,-11.5],[-21.1,-25,-19.75,-14.25],[-9.5,-13.5,6,-11.5],[-9.5,-24,-7.5,-13.5],[15.75,-24,18.75,-11.5],[18.75,-13,24,-11.5],[35.25,-14.25,48,-13],[35.25,-26,36.5,-14.25],[-35.5,-36,-34,-29.5],[2,-36,3.25,-25]],wn=[{x:0,z:-Rn.OFF,rot:0},{x:0,z:Rn.OFF,rot:Math.PI}],An=(i,e,t)=>i.rot?[i.x-e,i.z-t]:[i.x+e,i.z+t],M0=[["pod",-27,-5,2.8],["stack",14,-6],["pod",-8,30,3],["stack",3,31],["loft",22,30],["stack",-42,-27],["pod",-28,-28,2.7],["stack",9,-30],["pod",42,5,3.1],["loft",27,-20],["stack",-30,14],["stack",-42,8],["tower",-14,-30],["stack",42,30],["pod",-42,-6,2.9]],yu=[-.7,2.2],b0=[[-44,30],[44,-32]],T0=[[-30,-32],[31,5],[-16,12],[14,16],[40,-20]];function vu(){let{T:i}=Rn,e=Rn.W/2,t=Rn.OFF*2,n=Rn.CEIL,s=Rn.WALL,r={},o={},a=[],l=[],c=[],u={monkey:[],monster:[],gun:[],coin:[],task:[],exit:[]},f=(L,U,F)=>(L[U]=L[U]||[]).push(F);function h(L,U,F,D,O,B,z="l0paper",G={}){if(D<=.01||B<=.01||O<=.01)return;if(G.collide!==!1){let St=new jt(D,O,B).toNonIndexed();St.translate(L,U+O/2,F);let Mt=new pt;Mt.setAttribute("position",St.attributes.position),a.push(Mt)}if(G.visual===!1)return;let le=G.bag||r,{side:te,top:Be}=xu(L,U,F,D,O,B);if(f(le,z,Ca(te,z==="carpet"?"floor":z==="cardboard"?"prop":z==="l0paper"?"paper":z==="l0base"?"prop":"side")),G.noTop){Be.dispose();return}let Re=G.top||(z==="carpet"?"carpet":z==="cardboard"?"cardboard":"wallTop");f(le,Re,Ca(Be,Re==="carpet"?"floor":Re==="cardboard"?"prop":"top"))}let d=(L,U,F,D,O=0,B=n)=>{h(L,O,U,F,B,D,"l0paper",{noTop:!0}),O<.01&&h(L,0,U,F+.06,.16,D+.06,"l0base",{collide:!1,noTop:!0})},p=[];for(let L of wn)for(let[U,F,D,O]of S0){let[B,z]=An(L,U,F),[G,le]=An(L,D,O),te=Math.min(B,G),Be=Math.max(B,G),lt=Math.min(z,le),Re=Math.max(z,le);h((te+Be)/2,0,(lt+Re)/2,Be-te,s,Re-lt,"l0paper",{bag:o,noTop:!0}),h((te+Be)/2,s-.12,(lt+Re)/2,Be-te+.1,.12,Re-lt+.1,"l0base",{collide:!1,top:"wallCap"}),p.push([te,lt,Be,Re])}let g=4.8,m=4.4,_=i,x=[{side:"n",x:20},{side:"s",x:-20}];d(-e-_/2,0,_,2*t+2*_),d(e+_/2,0,_,2*t+2*_);for(let L of x){let U=L.side==="n"?-1:1,F=U*(t+_/2),D=L.x,O=(G,le,te=0,Be=n)=>d((G+le)/2,F,le-G,_,te,Be);O(-e,D-m/2),O(D+m/2,e),O(D-m/2,D+m/2,g,n-g);let B=rt(0,0,U);u.exit.push({p:rt(D,0,F),out:B,w:m});let z=F+U*(_/2+3);h(D-m/2-.5,0,z,1,n,6,"exitWall",{noTop:!0}),h(D+m/2+.5,0,z,1,n,6,"exitWall",{noTop:!0}),h(D,0,F+U*(_/2+6.5),m+2,n,1,"exitWall",{noTop:!0}),h(D,-1,z,m+2,1,7,"carpet",{collide:!1}),l.push({type:"exitLight",p:rt(D,n-.05,z)}),c.push([D-m/2-1,z-3.5,D+m/2+1,z+3.5,n])}let v=[-38,-17,3,30],y=7,S=(L,U)=>{d(L,0,U,2,0,s),h(L,s-.12,0,U+.1,.12,2.1,"l0base",{collide:!1,top:"wallCap"})},A=-e;for(let L of v)S((A+L-y/2)/2,L-y/2-A),A=L+y/2;S((A+e)/2,e-A),h(0,-1,0,2*e,1,2,"carpet",{collide:!1}),c.push([-e,-1,e,1,n]),h(0,n,0,2*e+2*_,.5,2*t+2*_,"carpet",{visual:!1}),h(0,-1,0,2*e+2*_,1,2*t+2*_,"carpet",{visual:!1}),h(0,-1,0,2*e,1,2*t,"carpet",{collide:!1,bag:o});let T=(L,U,F,D,O=1)=>p.every(([B,z,G,le])=>Math.max(B-(L+F/2),L-F/2-G,z-(U+D/2),U-D/2-le)>=O)&&Math.abs(L)+F/2<=e-O&&Math.abs(U)+D/2<=t-O&&Math.abs(U)-D/2>=1+O,M=(L,U,F,D,O,B,z)=>{h(L,U,F,D,O,B,z),U<.1&&p.push([L-D/2,F-B/2,L+D/2,F+B/2])},E=[];for(let L of wn)for(let[U,F,D,O]of M0){let[B,z]=An(L,F,D),G=L.rot?-1:1;if(U==="pod"){if(!T(B-G*.65,z,4,2.6)){E.push(U+"@"+F+","+D);continue}M(B,0,z,2.6,O,2.6,"partition"),M(B-G*1.95,0,z,1.3,1.3,1.3,"cardboard")}else if(U==="loft"){if(!T(B-G*.6,z,6.2,5)){E.push(U+"@"+F+","+D);continue}M(B,0,z,5,3.5,5,"partition"),M(B-G*3.15,0,z,1.3,1.2,1.3,"cardboard"),h(B-G*3.05,1.2,z,1.1,.9,1.1,"cardboard"),u.gun.push(rt(B,3.55,z))}else if(U==="tower"){if(!T(B-G*.7,z,4.4,3)){E.push(U+"@"+F+","+D);continue}M(B,0,z,3,5.2,3,"partition"),M(B-G*2.2,0,z,1.4,1.6,1.4,"cardboard"),h(B-G*2.1,1.6,z,1.2,1.4,1.2,"cardboard")}else{if(!T(B+G*.4,z,3,1.6)){E.push(U+"@"+F+","+D);continue}M(B,0,z,1.4,1.1,1.4,"cardboard"),h(B+.08,1.1,z-.06,1.1,.9,1.1,"cardboard"),M(B+G*1.1,0,z,.8,.8,.8,"cardboard")}}let[w,P]=An(wn[0],...yu);for(let L=0;L<10;L++){let U=L/10*Math.PI*2;u.monkey.push(rt(w+Math.cos(U)*2.6,.1,P+Math.sin(U)*2.6))}let[R,C]=An(wn[1],...yu);u.monster.push(rt(R,.1,C));for(let L of wn)for(let[U,F]of b0){let[D,O]=An(L,U,F);u.task.push(rt(D,0,O))}for(let L of wn)for(let[U,F]of T0){let[D,O]=An(L,U,F);u.gun.push(rt(D,0,O))}let N=t+8,I=e+8;return{parts:r,fallback:o,coll:a,markers:u,deco:l,panels:[],ceilRects:c,ceil:n,look:"backrooms",name:"T\u1EA7ng 0",l0:{copies:wn,skipped:E,wall:s},climbMax:8,play:new J(rt(-I,-1,-N),rt(I,n+1,N)),bounds:new J(rt(-I,-1,-N),rt(I,n+.5,N))}}var ui=Math.pow(2,-24),os=Symbol("SKIP_GENERATION"),Mr={strategy:0,maxDepth:40,targetLeafSize:10,useSharedArrayBuffer:!1,setBoundingBox:!0,onProgress:null,indirect:!1,verbose:!0,range:null,[os]:!1};function se(i,e,t){return t.min.x=e[i],t.min.y=e[i+1],t.min.z=e[i+2],t.max.x=e[i+3],t.max.y=e[i+4],t.max.z=e[i+5],t}function as(i){let e=-1,t=-1/0;for(let n=0;n<3;n++){let s=i[n+3]-i[n];s>t&&(t=s,e=n)}return e}function Pa(i,e,t){for(let n=0;n<3;n++){let s=e[i+2*n],r=e[i+2*n+1],o=s-r,a=s+r;o<t[n]&&(t[n]=o),a>t[n+3]&&(t[n+3]=a)}}function br(i){let e=i[3]-i[0],t=i[4]-i[1],n=i[5]-i[2];return 2*(e*t+t*n+n*e)}function K(i,e){return e[i+15]===65535}function ne(i,e){return e[i+6]}function ie(i,e){return e[i+14]}function Q(i){return i+8}function ee(i,e){let t=e[i+6];return i+t*8}function hi(i,e){return e[i+7]}function Tr(i,e,t,n,s){let r=1/0,o=1/0,a=1/0,l=-1/0,c=-1/0,u=-1/0,f=1/0,h=1/0,d=1/0,p=-1/0,g=-1/0,m=-1/0,_=i.offset||0;for(let x=(e-_)*6,v=(e+t-_)*6;x<v;x+=6){let y=i[x+0],S=i[x+1],A=y-S,T=y+S;A<r&&(r=A),T>l&&(l=T),y<f&&(f=y),y>p&&(p=y);let M=i[x+2],E=i[x+3],w=M-E,P=M+E;w<o&&(o=w),P>c&&(c=P),M<h&&(h=M),M>g&&(g=M);let R=i[x+4],C=i[x+5],N=R-C,I=R+C;N<a&&(a=N),I>u&&(u=I),R<d&&(d=R),R>m&&(m=R)}n[0]=r,n[1]=o,n[2]=a,n[3]=l,n[4]=c,n[5]=u,s[0]=f,s[1]=h,s[2]=d,s[3]=p,s[4]=g,s[5]=m}var wt=8,Na=8,Ia=new Int32Array(wt),Et=new Float32Array(wt*6),fi=new Float32Array(wt*6),mt=new Float32Array(6),Er=new Float32Array(6),sn=new Int32Array(Na),Mu=new Float32Array(Na*6);function A0(i,e,t,n){for(let s=0;s<3;s++){let r=e[i+2*s],o=e[i+2*s+1],a=r-o,l=r+o;a<t[n+s]&&(t[n+s]=a),l>t[n+s+3]&&(t[n+s+3]=l)}}function bu(i,e){let t=i[e+3]-i[e],n=i[e+4]-i[e+1],s=i[e+5]-i[e+2];return 2*(t*n+n*s+s*t)}function Tu(i,e,t,n,s,r){let o=-1,a=0;if(r===0)o=as(e),o!==-1&&(a=(e[o]+e[o+3])/2);else if(r===1)o=as(i),o!==-1&&(a=R0(t,n,s,o));else if(r===2){let l=br(i),c=1.25*s,u=t.offset||0,f=(n-u)*6,h=(n+s-u)*6;for(let d=0;d<3;d++){let p=e[d],_=(e[d+3]-p)/wt;if(s<Na){for(let x=0;x<s;x++){let v=f+x*6,y=t[v+2*d],S=x;for(;S>0&&t[sn[S-1]+2*d]>y;)sn[S]=sn[S-1],S--;sn[S]=v}for(let x=0;x<3;x++)mt[x]=1/0,mt[x+3]=-1/0,Er[x]=1/0,Er[x+3]=-1/0;for(let x=s-1;x>=0;x--)Pa(sn[x],t,Er),Mu.set(Er,x*6);for(let x=0;x<s-1;x++){Pa(sn[x],t,mt);let v=t[sn[x+1]+2*d];if(t[sn[x]+2*d]===v)continue;let y=x+1,S=s-y,A=br(mt)/l,T=bu(Mu,y*6)/l,M=1+1.25*(A*y+T*S);M<c&&(o=d,c=M,a=v)}}else{for(let y=0;y<wt;y++){Ia[y]=0;for(let S=0;S<3;S++)Et[y*6+S]=1/0,Et[y*6+S+3]=-1/0}for(let y=f;y<h;y+=6){let T=~~((t[y+2*d]-p)/_);T>=wt&&(T=wt-1),Ia[T]++,A0(y,t,Et,T*6)}let x=(wt-1)*6;for(let y=0;y<6;y++)fi[x+y]=Et[x+y];for(let y=wt-2;y>=0;y--){let S=y*6,A=S+6;for(let T=0;T<3;T++)fi[S+T]=Math.min(Et[S+T],fi[A+T]),fi[S+T+3]=Math.max(Et[S+T+3],fi[A+T+3])}let v=0;for(let y=0;y<wt-1;y++){let S=y*6,A=Ia[y];if(A!==0)for(let P=0;P<3;P++)v===0?(mt[P]=Et[S+P],mt[P+3]=Et[S+P+3]):(mt[P]=Math.min(mt[P],Et[S+P]),mt[P+3]=Math.max(mt[P+3],Et[S+P+3]));v+=A;let T=0,M=0;v!==0&&(T=br(mt)/l);let E=s-v;E!==0&&(M=bu(fi,S+6)/l);let w=1+1.25*(T*v+M*E);w<c&&(o=d,c=w,a=p+_+y*_)}}}}else typeof r=="function"?{axis:o,pos:a}=r(i,e,t,n,s,t.offset):console.warn(`BVH: Invalid build strategy value ${r} used.`);return{axis:o,pos:a}}function R0(i,e,t,n){let s=0,r=i.offset;for(let o=e,a=e+t;o<a;o++)s+=i[(o-r)*6+n*2];return s/t}function Eu(i,e,t,n,s,r){let o=n,a=n+s-1,l=r.pos,c=r.axis*2,u=t.offset||0;for(;;){for(;o<=a&&t[(o-u)*6+c]<l;)o++;for(;o<=a&&t[(a-u)*6+c]>=l;)a--;if(o<a){for(let f=0;f<e;f++){let h=i[o*e+f];i[o*e+f]=i[a*e+f],i[a*e+f]=h}for(let f=0;f<6;f++){let h=o-u,d=a-u,p=t[h*6+f];t[h*6+f]=t[d*6+f],t[d*6+f]=p}o++,a--}else return o}}var C0=Math.pow(2,32),di=new Float32Array(6),wr=new Float32Array(6);function P0(i,e,t,n,s,r){let{maxDepth:o,verbose:a,targetLeafSize:l,_strictLeafSize:c=1/0,strategy:u,onProgress:f,useSharedArrayBuffer:h=!1}=s,d=i.primitiveBuffer,p=i.primitiveBufferStride,g=h?SharedArrayBuffer:ArrayBuffer,m=new g(32*Math.max(1,2*Math.ceil(n)-1)),_=new Float32Array(m),x=new Uint32Array(m),v=new Uint16Array(m),y=0,S=!1;return Tr(e,t,n,di,wr),M(t,n,0),m.slice(0,y*32);function A(E){f&&f((E-r.offset)/r.count)}function T(E,w,P){let R=E*2;x[E+6]=w,v[R+14]=P,v[R+15]=65535,A(w+P)}function M(E,w,P){let R=y++,C=R*8;_.set(di,C),!S&&P>=o&&(S=!0,a&&console.warn(`BVH: Max depth of ${o} reached when generating BVH. Consider increasing maxDepth.`));let N=w>c;if(w<=l&&!N||P>=o){T(C,E,w);return}let I=Tu(di,wr,e,E,w,u),L=I.axis===-1?-1:Eu(d,p,e,E,w,I);if(I.axis===-1||L===E||L===E+w){if(!N){T(C,E,w);return}I.axis=Math.max(0,as(di)),L=E+Math.max(1,Math.floor(w/2))}x[C+7]=I.axis;let U=L-E;Tr(e,E,U,di,wr),M(E,U,P+1);let F=y-R;if(F>C0)throw new Error("MeshBVH: Cannot store relative child node offset greater than 32 bits.");x[C+6]=F;let D=w-U;Tr(e,L,D,di,wr),M(L,D,P+1)}}function wu(i,e){let t=i.getRootRanges(e.range),n=t[0],s=t[t.length-1],r={offset:n.offset,count:s.offset+s.count-n.offset},o=new Float32Array(6*r.count);o.offset=r.offset,i.computePrimitiveBounds(r.offset,r.count,o),i._roots=t.map(a=>P0(i,o,a.offset,a.count,e,r))}var rn=class{constructor(e){this._getNewPrimitive=e,this._primitives=[]}getPrimitive(){let e=this._primitives;return e.length===0?this._getNewPrimitive():e.pop()}releasePrimitive(e){this._primitives.push(e)}};var La=class{constructor(){this.float32Array=null,this.uint16Array=null,this.uint32Array=null;let e=[],t=null;this.setBuffer=n=>{t&&e.push(t),t=n,this.float32Array=new Float32Array(n),this.uint16Array=new Uint16Array(n),this.uint32Array=new Uint32Array(n)},this.clearBuffer=()=>{t=null,this.float32Array=null,this.uint16Array=null,this.uint32Array=null,e.length!==0&&this.setBuffer(e.pop())}}},Z=new La;var on,mi,pi=[],Ar=new rn(()=>new J);function Au(i,e,t,n,s,r){on=Ar.getPrimitive(),mi=Ar.getPrimitive(),pi.push(on,mi),Z.setBuffer(i._roots[e]);let o=Da(0,i.geometry,t,n,s,r);Z.clearBuffer(),Ar.releasePrimitive(on),Ar.releasePrimitive(mi),pi.pop(),pi.pop();let a=pi.length;return a>0&&(mi=pi[a-1],on=pi[a-2]),o}function Da(i,e,t,n,s=null,r=0,o=0){let{float32Array:a,uint16Array:l,uint32Array:c}=Z,u=i*2;if(K(u,l)){let h=ne(i,c),d=ie(u,l);return se(i,a,on),n(h,d,!1,o,r+i/8,on)}else{let w=function(R){let{uint16Array:C,uint32Array:N}=Z,I=R*2;for(;!K(I,C);)R=Q(R),I=R*2;return ne(R,N)},P=function(R){let{uint16Array:C,uint32Array:N}=Z,I=R*2;for(;!K(I,C);)R=ee(R,N),I=R*2;return ne(R,N)+ie(I,C)},h=Q(i),d=ee(i,c),p=h,g=d,m,_,x,v;if(s&&(x=on,v=mi,se(p,a,x),se(g,a,v),m=s(x),_=s(v),_<m)){p=d,g=h;let R=m;m=_,_=R,x=v}x||(x=on,se(p,a,x));let y=K(p*2,l),S=t(x,y,m,o+1,r+p/8),A;if(S===2){let R=w(p),N=P(p)-R;A=n(R,N,!0,o+1,r+p/8,x)}else A=S&&Da(p,e,t,n,s,r,o+1);if(A)return!0;v=mi,se(g,a,v);let T=K(g*2,l),M=t(v,T,_,o+1,r+g/8),E;if(M===2){let R=w(g),N=P(g)-R;E=n(R,N,!0,o+1,r+g/8,v)}else E=M&&Da(g,e,t,n,s,r,o+1);return!!E}}var ls=new Z.constructor,Rr=new Z.constructor,an=new rn(()=>new J),gi=new J,_i=new J,Oa=new J,Fa=new J,Ba=!1;function Ru(i,e,t,n){if(Ba)throw new Error("MeshBVH: Recursive calls to bvhcast not supported.");Ba=!0;let s=i._roots,r=e._roots,o,a=0,l=0,c=new he().copy(t).invert();for(let u=0,f=s.length;u<f;u++){ls.setBuffer(s[u]),l=0;let h=an.getPrimitive();se(0,ls.float32Array,h),h.applyMatrix4(c);for(let d=0,p=r.length;d<p&&(Rr.setBuffer(r[d]),o=gt(0,0,t,c,n,a,l,0,0,h),Rr.clearBuffer(),l+=r[d].byteLength/32,!o);d++);if(an.releasePrimitive(h),ls.clearBuffer(),a+=s[u].byteLength/32,o)break}return Ba=!1,o}function gt(i,e,t,n,s,r=0,o=0,a=0,l=0,c=null,u=!1){let f,h;u?(f=Rr,h=ls):(f=ls,h=Rr);let d=f.float32Array,p=f.uint32Array,g=f.uint16Array,m=h.float32Array,_=h.uint32Array,x=h.uint16Array,v=i*2,y=e*2,S=K(v,g),A=K(y,x),T=!1;if(A&&S)u?T=s(ne(e,_),ie(e*2,x),ne(i,p),ie(i*2,g),l,o+e/8,a,r+i/8):T=s(ne(i,p),ie(i*2,g),ne(e,_),ie(e*2,x),a,r+i/8,l,o+e/8);else if(A){let M=an.getPrimitive();se(e,m,M),M.applyMatrix4(t);let E=Q(i),w=ee(i,p);se(E,d,gi),se(w,d,_i);let P=M.intersectsBox(gi),R=M.intersectsBox(_i);T=P&&gt(e,E,n,t,s,o,r,l,a+1,M,!u)||R&&gt(e,w,n,t,s,o,r,l,a+1,M,!u),an.releasePrimitive(M)}else{let M=Q(e),E=ee(e,_);se(M,m,Oa),se(E,m,Fa);let w=c.intersectsBox(Oa),P=c.intersectsBox(Fa);if(w&&P)T=gt(i,M,t,n,s,r,o,a,l+1,c,u)||gt(i,E,t,n,s,r,o,a,l+1,c,u);else if(w)if(S)T=gt(i,M,t,n,s,r,o,a,l+1,c,u);else{let R=an.getPrimitive();R.copy(Oa).applyMatrix4(t);let C=Q(i),N=ee(i,p);se(C,d,gi),se(N,d,_i);let I=R.intersectsBox(gi),L=R.intersectsBox(_i);T=I&&gt(M,C,n,t,s,o,r,l,a+1,R,!u)||L&&gt(M,N,n,t,s,o,r,l,a+1,R,!u),an.releasePrimitive(R)}else if(P)if(S)T=gt(i,E,t,n,s,r,o,a,l+1,c,u);else{let R=an.getPrimitive();R.copy(Fa).applyMatrix4(t);let C=Q(i),N=ee(i,p);se(C,d,gi),se(N,d,_i);let I=R.intersectsBox(gi),L=R.intersectsBox(_i);T=I&&gt(E,C,n,t,s,o,r,l,a+1,R,!u)||L&&gt(E,N,n,t,s,o,r,l,a+1,R,!u),an.releasePrimitive(R)}}return T}var Cr=new class{constructor(){let i=null,e=null,t=null,n=!1;this.root=null,this.buffer=null,this.uint32Array=null,this.uint16Array=null,this.setBVH=(r,o)=>{if(n)throw new Error("BVHTraversalHelper: cannot call setBVH during an active traversal.");this.root=o,this.buffer=i=r._roots[o],this.uint16Array=t=new Uint16Array(i),this.uint32Array=e=new Uint32Array(i)},this.reset=()=>{this.root=null,this.buffer=i=null,this.uint16Array=t=null,this.uint32Array=e=null},this.getRangeStart=r=>{let o=r*2;for(;!K(o,t);)r=Q(r),o=r*2;return ne(r,e)},this.getRangeEnd=r=>{let o=r*2;for(;!K(o,t);)r=ee(r,e),o=r*2;return ne(r,e)+ie(o,t)};let s=(r,o,a)=>{let l=o*2,c=K(l,t);if(!r(a,c,o)&&!c){let f=Q(o),h=ee(o,e);s(r,f,a+1),s(r,h,a+1)}};this.traverseBuffer=r=>{if(n)throw new Error("BVHTraversalHelper: cannot start a traversal during an active traversal.");n=!0;try{s(r,0,0)}finally{n=!1}},this.traverse=r=>{this.traverseBuffer((o,a,l)=>{if(a){let c=l*2,u=e[l+6],f=t[c+14];return r(o,a,new Float32Array(i,l*4,6),u,f)}else{let c=hi(l,e);return r(o,a,new Float32Array(i,l*4,6),c)}})}}};var Cu="0.10.1";var Pu=new J,xi=new Float32Array(6);typeof window<"u"&&(window.__THREE_MESH_BVH__?console.warn("three-mesh-bvh: Multiple instances of three-mesh-bvh being imported."):window.__THREE_MESH_BVH__=Cu);var Pr=class{constructor(){this._roots=null,this.primitiveBuffer=null,this.primitiveBufferStride=null}init(e){e={...Mr,...e},wu(this,e)}getRootRanges(){throw new Error("BVH: getRootRanges() not implemented")}writePrimitiveBounds(){throw new Error("BVH: writePrimitiveBounds() not implemented")}writePrimitiveRangeBounds(e,t,n,s){let r=1/0,o=1/0,a=1/0,l=-1/0,c=-1/0,u=-1/0;for(let f=e,h=e+t;f<h;f++){this.writePrimitiveBounds(f,xi,0);let[d,p,g,m,_,x]=xi;d<r&&(r=d),m>l&&(l=m),p<o&&(o=p),_>c&&(c=_),g<a&&(a=g),x>u&&(u=x)}return n[s+0]=r,n[s+1]=o,n[s+2]=a,n[s+3]=l,n[s+4]=c,n[s+5]=u,n}computePrimitiveBounds(e,t,n){let s=n.offset||0;for(let r=e,o=e+t;r<o;r++){this.writePrimitiveBounds(r,xi,0);let[a,l,c,u,f,h]=xi,d=(a+u)/2,p=(l+f)/2,g=(c+h)/2,m=(u-a)/2,_=(f-l)/2,x=(h-c)/2,v=(r-s)*6;n[v+0]=d,n[v+1]=m+(Math.abs(d)+m)*ui,n[v+2]=p,n[v+3]=_+(Math.abs(p)+_)*ui,n[v+4]=g,n[v+5]=x+(Math.abs(g)+x)*ui}return n}shiftPrimitiveOffsets(e){let t=this._indirectBuffer;if(t){if(t.BYTES_PER_ELEMENT===2&&t.some(n=>n+e>=2**16)){let n=t.buffer.constructor;t=new Uint32Array(new n(4*t.length)),t.set(this._indirectBuffer),this._indirectBuffer=t}for(let n=0,s=t.length;n<s;n++)t[n]+=e}else{let n=this._roots;for(let s=0;s<n.length;s++){let r=n[s],o=new Uint32Array(r),a=new Uint16Array(r),l=r.byteLength/32;for(let c=0;c<l;c++){let u=8*c,f=2*u;K(f,a)&&(o[u+6]+=e)}}}}traverse(e,t=0){Cr.setBVH(this,t),Cr.traverse(e),Cr.reset()}refit(){let e=this._roots;for(let t=0,n=e.length;t<n;t++){let s=e[t],r=new Uint32Array(s),o=new Uint16Array(s),a=new Float32Array(s),l=s.byteLength/32;for(let c=l-1;c>=0;c--){let u=c*8,f=u*2;if(K(f,o)){let d=ne(u,r),p=ie(f,o);this.writePrimitiveRangeBounds(d,p,xi,0),a.set(xi,u)}else{let d=Q(u),p=ee(u,r);for(let g=0;g<3;g++){let m=a[d+g],_=a[d+g+3],x=a[p+g],v=a[p+g+3];a[u+g]=m<x?m:x,a[u+g+3]=_>v?_:v}}}}}getBoundingBox(e){return e.makeEmpty(),this._roots.forEach(n=>{se(0,new Float32Array(n),Pu),e.union(Pu)}),e}shapecast(e){let{boundsTraverseOrder:t,intersectsBounds:n,intersectsRange:s,intersectsPrimitive:r,scratchPrimitive:o,iterate:a}=e;if(s&&r){let f=s;s=(h,d,p,g,m)=>f(h,d,p,g,m)?!0:a(h,d,this,r,p,g,o)}else s||(r?s=(f,h,d,p)=>a(f,h,this,r,d,p,o):s=(f,h,d)=>d);let l=!1,c=0,u=this._roots;for(let f=0,h=u.length;f<h;f++){let d=u[f];if(l=Au(this,f,n,s,t,c),l)break;c+=d.byteLength/32}return l}bvhcast(e,t,n){let{intersectsRanges:s}=n;return Ru(this,e,t,s)}};function Iu(){return typeof SharedArrayBuffer<"u"}function ka(i){return i.index?i.index.count:i.attributes.position.count}function ln(i){return ka(i)/3}function N0(i,e=ArrayBuffer){return i>65535?new Uint32Array(new e(4*i)):new Uint16Array(new e(2*i))}function Nu(i,e){if(!i.index){let t=i.attributes.position.count,n=e.useSharedArrayBuffer?SharedArrayBuffer:ArrayBuffer,s=N0(t,n);i.setIndex(new Ce(s,1));for(let r=0;r<t;r++)s[r]=r}}function L0(i,e,t){let n=ka(i)/t,s=e||i.drawRange,r=s.start/t,o=(s.start+s.count)/t,a=Math.max(0,r),l=Math.min(n,o)-a;return{offset:Math.floor(a),count:Math.floor(l)}}function D0(i,e){return i.groups.map(t=>({offset:t.start/e,count:t.count/e}))}function za(i,e,t){let n=L0(i,e,t),s=D0(i,t);if(!s.length)return[n];let r=[],o=n.offset,a=n.offset+n.count,l=ka(i)/t,c=[];for(let h of s){let{offset:d,count:p}=h,g=d,m=isFinite(p)?p:l-d,_=d+m;g<a&&_>o&&(c.push({pos:Math.max(o,g),isStart:!0}),c.push({pos:Math.min(a,_),isStart:!1}))}c.sort((h,d)=>h.pos!==d.pos?h.pos-d.pos:h.type==="end"?-1:1);let u=0,f=null;for(let h of c){let d=h.pos;u!==0&&d!==f&&r.push({offset:f,count:d-f}),u+=h.isStart?1:-1,f=d}return r}function U0(i,e){let t=i[i.length-1],n=t.offset+t.count>2**16,s=i.reduce((c,u)=>c+u.count,0),r=n?4:2,o=e?new SharedArrayBuffer(s*r):new ArrayBuffer(s*r),a=n?new Uint32Array(o):new Uint16Array(o),l=0;for(let c=0;c<i.length;c++){let{offset:u,count:f}=i[c];for(let h=0;h<f;h++)a[l+h]=u+h;l+=f}return a}var Ir=class extends Pr{get indirect(){return!!this._indirectBuffer}get primitiveStride(){return null}get primitiveBufferStride(){return this.indirect?1:this.primitiveStride}set primitiveBufferStride(e){}get primitiveBuffer(){return this.indirect?this._indirectBuffer:this.geometry.index.array}set primitiveBuffer(e){}constructor(e,t={}){if(e.isBufferGeometry){if(e.index&&e.index.isInterleavedBufferAttribute)throw new Error("BVH: InterleavedBufferAttribute is not supported for the index attribute.")}else throw new Error("BVH: Only BufferGeometries are supported.");if(t.useSharedArrayBuffer&&!Iu())throw new Error("BVH: SharedArrayBuffer is not available.");super(),this.geometry=e,this.resolvePrimitiveIndex=t.indirect?n=>this._indirectBuffer[n]:n=>n,this.primitiveBuffer=null,this.primitiveBufferStride=null,this._indirectBuffer=null,t={...Mr,...t},t[os]||this.init(t)}init(e){let{geometry:t,primitiveStride:n}=this;if(e.indirect){let s=za(t,e.range,n),r=U0(s,e.useSharedArrayBuffer);this._indirectBuffer=r}else Nu(t,e);super.init(e),!t.boundingBox&&e.setBoundingBox&&(t.boundingBox=this.getBoundingBox(new J))}getRootRanges(e){return this.indirect?[{offset:0,count:this._indirectBuffer.length}]:za(this.geometry,e,this.primitiveStride)}raycastObject3D(){throw new Error("BVH: raycastObject3D() not implemented")}};var Ke=class{constructor(){this.min=1/0,this.max=-1/0}setFromPointsField(e,t){let n=1/0,s=-1/0;for(let r=0,o=e.length;r<o;r++){let l=e[r][t];n=l<n?l:n,s=l>s?l:s}this.min=n,this.max=s}setFromPoints(e,t){let n=1/0,s=-1/0;for(let r=0,o=t.length;r<o;r++){let a=t[r],l=e.dot(a);n=l<n?l:n,s=l>s?l:s}this.min=n,this.max=s}isSeparated(e){return this.min>e.max||e.min>this.max}};Ke.prototype.setFromBox=(function(){let i=new b;return function(t,n){let s=n.min,r=n.max,o=1/0,a=-1/0;for(let l=0;l<=1;l++)for(let c=0;c<=1;c++)for(let u=0;u<=1;u++){i.x=s.x*l+r.x*(1-l),i.y=s.y*c+r.y*(1-c),i.z=s.z*u+r.z*(1-u);let f=t.dot(i);o=Math.min(f,o),a=Math.max(f,a)}this.min=o,this.max=a}})();var O0=(function(){let i=new b,e=new b,t=new b;return function(s,r,o){let a=s.start,l=i,c=r.start,u=e;t.subVectors(a,c),i.subVectors(s.end,s.start),e.subVectors(r.end,r.start);let f=t.dot(u),h=u.dot(l),d=u.dot(u),p=t.dot(l),m=l.dot(l)*d-h*h,_,x;m!==0?_=(f*h-p*d)/m:_=0,x=(f+_*h)/d,o.x=_,o.y=x}})(),cs=(function(){let i=new re,e=new b,t=new b;return function(s,r,o,a){O0(s,r,i);let l=i.x,c=i.y;if(l>=0&&l<=1&&c>=0&&c<=1){s.at(l,o),r.at(c,a);return}else if(l>=0&&l<=1){c<0?r.at(0,a):r.at(1,a),s.closestPointToPoint(a,!0,o);return}else if(c>=0&&c<=1){l<0?s.at(0,o):s.at(1,o),r.closestPointToPoint(o,!0,a);return}else{let u;l<0?u=s.start:u=s.end;let f;c<0?f=r.start:f=r.end;let h=e,d=t;if(s.closestPointToPoint(f,!0,e),r.closestPointToPoint(u,!0,t),h.distanceToSquared(f)<=d.distanceToSquared(u)){o.copy(h),a.copy(f);return}else{o.copy(u),a.copy(d);return}}}})(),Lu=(function(){let i=new b,e=new b,t=new bn,n=new Pe;return function(r,o){let{radius:a,center:l}=r,{a:c,b:u,c:f}=o;if(n.start=c,n.end=u,n.closestPointToPoint(l,!0,i).distanceTo(l)<=a||(n.start=c,n.end=f,n.closestPointToPoint(l,!0,i).distanceTo(l)<=a)||(n.start=u,n.end=f,n.closestPointToPoint(l,!0,i).distanceTo(l)<=a))return!0;let g=o.getPlane(t);if(Math.abs(g.distanceToPoint(l))<=a){let _=g.projectPoint(l,e);if(o.containsPoint(_))return!0}return!1}})();var F0=["x","y","z"],zt=1e-15,Du=zt*zt;function ot(i){return Math.abs(i)<zt}var Ie=class extends dt{constructor(...e){super(...e),this.isExtendedTriangle=!0,this.satAxes=new Array(4).fill().map(()=>new b),this.satBounds=new Array(4).fill().map(()=>new Ke),this.points=[this.a,this.b,this.c],this.plane=new bn,this.isDegenerateIntoSegment=!1,this.isDegenerateIntoPoint=!1,this.degenerateSegment=new Pe,this.needsUpdate=!0}intersectsSphere(e){return Lu(e,this)}update(){let e=this.a,t=this.b,n=this.c,s=this.points,r=this.satAxes,o=this.satBounds,a=r[0],l=o[0];this.getNormal(a),l.setFromPoints(a,s);let c=r[1],u=o[1];c.subVectors(e,t),u.setFromPoints(c,s);let f=r[2],h=o[2];f.subVectors(t,n),h.setFromPoints(f,s);let d=r[3],p=o[3];d.subVectors(n,e),p.setFromPoints(d,s);let g=c.length(),m=f.length(),_=d.length();this.isDegenerateIntoPoint=!1,this.isDegenerateIntoSegment=!1,g<zt?m<zt||_<zt?this.isDegenerateIntoPoint=!0:(this.isDegenerateIntoSegment=!0,this.degenerateSegment.start.copy(e),this.degenerateSegment.end.copy(n)):m<zt?_<zt?this.isDegenerateIntoPoint=!0:(this.isDegenerateIntoSegment=!0,this.degenerateSegment.start.copy(t),this.degenerateSegment.end.copy(e)):_<zt&&(this.isDegenerateIntoSegment=!0,this.degenerateSegment.start.copy(n),this.degenerateSegment.end.copy(t)),this.plane.setFromNormalAndCoplanarPoint(a,e),this.needsUpdate=!1}};Ie.prototype.closestPointToSegment=(function(){let i=new b,e=new b,t=new Pe;return function(s,r=null,o=null){this.needsUpdate&&this.update();let{start:a,end:l}=s,c=this.points,u,f=1/0,h=this.plane.distanceToPoint(a),d=this.plane.distanceToPoint(l);if(h*d<0&&this.plane.intersectLine(s,i)!==null&&this.containsPoint(i))return r&&r.copy(i),o&&o.copy(i),0;for(let p=0;p<3;p++){let g=(p+1)%3;t.start.copy(c[p]),t.end.copy(c[g]),cs(t,s,i,e),u=i.distanceToSquared(e),u<f&&(f=u,r&&r.copy(i),o&&o.copy(e))}return this.closestPointToPoint(a,i),u=a.distanceToSquared(i),u<f&&(f=u,r&&r.copy(i),o&&o.copy(a)),this.closestPointToPoint(l,i),u=l.distanceToSquared(i),u<f&&(f=u,r&&r.copy(i),o&&o.copy(l)),Math.sqrt(f)}})();Ie.prototype.intersectsTriangle=(function(){let i=new Ie,e=new Ke,t=new Ke,n=new b,s=new b,r=new b,o=new b,a=new Pe,l=new Pe,c=new b,u=new re,f=new re;function h(v,y,S,A){let T=n;!v.isDegenerateIntoPoint&&!v.isDegenerateIntoSegment?T.copy(v.plane.normal):T.copy(y.plane.normal);let M=v.satBounds,E=v.satAxes;for(let R=1;R<4;R++){let C=M[R],N=E[R];if(e.setFromPoints(N,y.points),C.isSeparated(e)||(o.copy(T).cross(N),e.setFromPoints(o,v.points),t.setFromPoints(o,y.points),e.isSeparated(t)))return!1}let w=y.satBounds,P=y.satAxes;for(let R=1;R<4;R++){let C=w[R],N=P[R];if(e.setFromPoints(N,v.points),C.isSeparated(e)||(o.crossVectors(T,N),e.setFromPoints(o,v.points),t.setFromPoints(o,y.points),e.isSeparated(t)))return!1}return S&&(A||console.warn("ExtendedTriangle.intersectsTriangle: Triangles are coplanar which does not support an output edge. Setting edge to 0, 0, 0."),S.start.set(0,0,0),S.end.set(0,0,0)),!0}function d(v,y,S,A,T,M,E,w,P,R,C){let N=E/(E-w);R.x=A+(T-A)*N,C.start.subVectors(y,v).multiplyScalar(N).add(v),N=E/(E-P),R.y=A+(M-A)*N,C.end.subVectors(S,v).multiplyScalar(N).add(v)}function p(v,y,S,A,T,M,E,w,P,R,C){if(T>0)d(v.c,v.a,v.b,A,y,S,P,E,w,R,C);else if(M>0)d(v.b,v.a,v.c,S,y,A,w,E,P,R,C);else if(w*P>0||E!=0)d(v.a,v.b,v.c,y,S,A,E,w,P,R,C);else if(w!=0)d(v.b,v.a,v.c,S,y,A,w,E,P,R,C);else if(P!=0)d(v.c,v.a,v.b,A,y,S,P,E,w,R,C);else return!0;return!1}function g(v,y,S,A){let T=y.degenerateSegment,M=v.plane.distanceToPoint(T.start),E=v.plane.distanceToPoint(T.end);return ot(M)?ot(E)?h(v,y,S,A):(S&&(S.start.copy(T.start),S.end.copy(T.start)),v.containsPoint(T.start)):ot(E)?(S&&(S.start.copy(T.end),S.end.copy(T.end)),v.containsPoint(T.end)):v.plane.intersectLine(T,n)!=null?(S&&(S.start.copy(n),S.end.copy(n)),v.containsPoint(n)):!1}function m(v,y,S){let A=y.a;return ot(v.plane.distanceToPoint(A))&&v.containsPoint(A)?(S&&(S.start.copy(A),S.end.copy(A)),!0):!1}function _(v,y,S){let A=v.degenerateSegment,T=y.a;return A.closestPointToPoint(T,!0,n),T.distanceToSquared(n)<Du?(S&&(S.start.copy(T),S.end.copy(T)),!0):!1}function x(v,y,S,A){if(v.isDegenerateIntoSegment)if(y.isDegenerateIntoSegment){let T=v.degenerateSegment,M=y.degenerateSegment,E=s,w=r;T.delta(E),M.delta(w);let P=n.subVectors(M.start,T.start),R=E.x*w.y-E.y*w.x;if(ot(R))return!1;let C=(P.x*w.y-P.y*w.x)/R,N=-(E.x*P.y-E.y*P.x)/R;if(C<0||C>1||N<0||N>1)return!1;let I=T.start.z+E.z*C,L=M.start.z+w.z*N;return ot(I-L)?(S&&(S.start.copy(T.start).addScaledVector(E,C),S.end.copy(T.start).addScaledVector(E,C)),!0):!1}else return y.isDegenerateIntoPoint?_(v,y,S):g(y,v,S,A);else{if(v.isDegenerateIntoPoint)return y.isDegenerateIntoPoint?y.a.distanceToSquared(v.a)<Du?(S&&(S.start.copy(v.a),S.end.copy(v.a)),!0):!1:y.isDegenerateIntoSegment?_(y,v,S):m(y,v,S);if(y.isDegenerateIntoPoint)return m(v,y,S);if(y.isDegenerateIntoSegment)return g(v,y,S,A)}}return function(y,S=null,A=!1){this.needsUpdate&&this.update(),y.isExtendedTriangle?y.needsUpdate&&y.update():(i.copy(y),i.update(),y=i);let T=x(this,y,S,A);if(T!==void 0)return T;let M=this.plane,E=y.plane,w=E.distanceToPoint(this.a),P=E.distanceToPoint(this.b),R=E.distanceToPoint(this.c);ot(w)&&(w=0),ot(P)&&(P=0),ot(R)&&(R=0);let C=w*P,N=w*R;if(C>0&&N>0)return!1;let I=M.distanceToPoint(y.a),L=M.distanceToPoint(y.b),U=M.distanceToPoint(y.c);ot(I)&&(I=0),ot(L)&&(L=0),ot(U)&&(U=0);let F=I*L,D=I*U;if(F>0&&D>0)return!1;s.copy(M.normal),r.copy(E.normal);let O=s.cross(r),B=0,z=Math.abs(O.x),G=Math.abs(O.y);G>z&&(z=G,B=1),Math.abs(O.z)>z&&(B=2);let te=F0[B],Be=this.a[te],lt=this.b[te],Re=this.c[te],St=y.a[te],Mt=y.b[te],Ui=y.c[te];if(p(this,Be,lt,Re,C,N,w,P,R,u,a))return h(this,y,S,A);if(p(y,St,Mt,Ui,F,D,I,L,U,f,l))return h(this,y,S,A);if(u.y<u.x){let dn=u.y;u.y=u.x,u.x=dn,c.copy(a.start),a.start.copy(a.end),a.end.copy(c)}if(f.y<f.x){let dn=f.y;f.y=f.x,f.x=dn,c.copy(l.start),l.start.copy(l.end),l.end.copy(c)}return u.y<f.x||f.y<u.x?!1:(S&&(f.x>u.x?S.start.copy(l.start):S.start.copy(a.start),f.y<u.y?S.end.copy(l.end):S.end.copy(a.end)),!0)}})();Ie.prototype.distanceToPoint=(function(){let i=new b;return function(t){return this.closestPointToPoint(t,i),t.distanceTo(i)}})();Ie.prototype.distanceToTriangle=(function(){let i=new b,e=new b,t=["a","b","c"],n=new Pe,s=new Pe;return function(o,a=null,l=null){let c=a||l?n:null;if(this.intersectsTriangle(o,c,!0))return(a||l)&&(a&&c.getCenter(a),l&&c.getCenter(l)),0;let u=1/0;for(let f=0;f<3;f++){let h,d=t[f],p=o[d];this.closestPointToPoint(p,i),h=p.distanceToSquared(i),h<u&&(u=h,a&&a.copy(i),l&&l.copy(p));let g=this[d];o.closestPointToPoint(g,i),h=g.distanceToSquared(i),h<u&&(u=h,a&&a.copy(g),l&&l.copy(i))}for(let f=0;f<3;f++){let h=t[f],d=t[(f+1)%3];n.set(this[h],this[d]);for(let p=0;p<3;p++){let g=t[p],m=t[(p+1)%3];s.set(o[g],o[m]),cs(n,s,i,e);let _=i.distanceToSquared(e);_<u&&(u=_,a&&a.copy(i),l&&l.copy(e))}}return Math.sqrt(u)}})();var xe=class{constructor(e,t,n){this.isOrientedBox=!0,this.min=new b,this.max=new b,this.matrix=new he,this.invMatrix=new he,this.points=new Array(8).fill().map(()=>new b),this.satAxes=new Array(3).fill().map(()=>new b),this.satBounds=new Array(3).fill().map(()=>new Ke),this.alignedSatBounds=new Array(3).fill().map(()=>new Ke),this.needsUpdate=!1,e&&this.min.copy(e),t&&this.max.copy(t),n&&this.matrix.copy(n)}set(e,t,n){this.min.copy(e),this.max.copy(t),this.matrix.copy(n),this.needsUpdate=!0}copy(e){this.min.copy(e.min),this.max.copy(e.max),this.matrix.copy(e.matrix),this.needsUpdate=!0}};xe.prototype.update=(function(){return function(){let e=this.matrix,t=this.min,n=this.max,s=this.points;for(let c=0;c<=1;c++)for(let u=0;u<=1;u++)for(let f=0;f<=1;f++){let h=1*c|2*u|4*f,d=s[h];d.x=c?n.x:t.x,d.y=u?n.y:t.y,d.z=f?n.z:t.z,d.applyMatrix4(e)}let r=this.satBounds,o=this.satAxes,a=s[0];for(let c=0;c<3;c++){let u=o[c],f=r[c],h=1<<c,d=s[h];u.subVectors(a,d),f.setFromPoints(u,s)}let l=this.alignedSatBounds;l[0].setFromPointsField(s,"x"),l[1].setFromPointsField(s,"y"),l[2].setFromPointsField(s,"z"),this.invMatrix.copy(this.matrix).invert(),this.needsUpdate=!1}})();xe.prototype.intersectsBox=(function(){let i=new Ke;return function(t){this.needsUpdate&&this.update();let n=t.min,s=t.max,r=this.satBounds,o=this.satAxes,a=this.alignedSatBounds;if(i.min=n.x,i.max=s.x,a[0].isSeparated(i)||(i.min=n.y,i.max=s.y,a[1].isSeparated(i))||(i.min=n.z,i.max=s.z,a[2].isSeparated(i)))return!1;for(let l=0;l<3;l++){let c=o[l],u=r[l];if(i.setFromBox(c,t),u.isSeparated(i))return!1}return!0}})();xe.prototype.intersectsTriangle=(function(){let i=new Ie,e=new Array(3),t=new Ke,n=new Ke,s=new b;return function(o){this.needsUpdate&&this.update(),o.isExtendedTriangle?o.needsUpdate&&o.update():(i.copy(o),i.update(),o=i);let a=this.satBounds,l=this.satAxes;e[0]=o.a,e[1]=o.b,e[2]=o.c;for(let h=0;h<3;h++){let d=a[h],p=l[h];if(t.setFromPoints(p,e),d.isSeparated(t))return!1}let c=o.satBounds,u=o.satAxes,f=this.points;for(let h=0;h<3;h++){let d=c[h],p=u[h];if(t.setFromPoints(p,f),d.isSeparated(t))return!1}for(let h=0;h<3;h++){let d=l[h];for(let p=0;p<4;p++){let g=u[p];if(s.crossVectors(d,g),t.setFromPoints(s,e),n.setFromPoints(s,f),t.isSeparated(n))return!1}}return!0}})();xe.prototype.closestPointToPoint=(function(){return function(e,t){return this.needsUpdate&&this.update(),t.copy(e).applyMatrix4(this.invMatrix).clamp(this.min,this.max).applyMatrix4(this.matrix),t}})();xe.prototype.distanceToPoint=(function(){let i=new b;return function(t){return this.closestPointToPoint(t,i),t.distanceTo(i)}})();xe.prototype.distanceToBox=(function(){let i=["x","y","z"],e=new Array(12).fill().map(()=>new Pe),t=new Array(12).fill().map(()=>new Pe),n=new b,s=new b;return function(o,a=0,l=null,c=null){if(this.needsUpdate&&this.update(),this.intersectsBox(o))return(l||c)&&(o.getCenter(s),this.closestPointToPoint(s,n),o.clampPoint(n,s),l&&l.copy(n),c&&c.copy(s)),0;let u=a*a,f=o.min,h=o.max,d=this.points,p=1/0;for(let m=0;m<8;m++){let _=d[m];s.copy(_).clamp(f,h);let x=_.distanceToSquared(s);if(x<p&&(p=x,l&&l.copy(_),c&&c.copy(s),x<u))return Math.sqrt(x)}let g=0;for(let m=0;m<3;m++)for(let _=0;_<=1;_++)for(let x=0;x<=1;x++){let v=(m+1)%3,y=(m+2)%3,S=_<<v|x<<y,A=1<<m|_<<v|x<<y,T=d[S],M=d[A];e[g].set(T,M);let w=i[m],P=i[v],R=i[y],C=t[g],N=C.start,I=C.end;N[w]=f[w],N[P]=_?f[P]:h[P],N[R]=x?f[R]:h[R],I[w]=h[w],I[P]=_?f[P]:h[P],I[R]=x?f[R]:h[R],g++}for(let m=0;m<=1;m++)for(let _=0;_<=1;_++)for(let x=0;x<=1;x++){s.x=m?h.x:f.x,s.y=_?h.y:f.y,s.z=x?h.z:f.z,this.closestPointToPoint(s,n);let v=s.distanceToSquared(n);if(v<p&&(p=v,l&&l.copy(n),c&&c.copy(s),v<u))return Math.sqrt(v)}for(let m=0;m<12;m++){let _=e[m];for(let x=0;x<12;x++){let v=t[x];cs(_,v,n,s);let y=n.distanceToSquared(s);if(y<p&&(p=y,l&&l.copy(n),c&&c.copy(s),y<u))return Math.sqrt(y)}}return Math.sqrt(p)}})();var Va=class extends rn{constructor(){super(()=>new Ie)}},He=new Va;var us=new b,Ha=new b;function Uu(i,e,t={},n=0,s=1/0){let r=n*n,o=s*s,a=1/0,l=null;if(i.shapecast({boundsTraverseOrder:u=>(us.copy(e).clamp(u.min,u.max),us.distanceToSquared(e)),intersectsBounds:(u,f,h)=>h<a&&h<o,intersectsTriangle:(u,f)=>{u.closestPointToPoint(e,us);let h=e.distanceToSquared(us);return h<a&&(Ha.copy(us),a=h,l=f),h<r}}),a===1/0)return null;let c=Math.sqrt(a);return t.point?t.point.copy(Ha):t.point=Ha.clone(),t.distance=c,t.faceIndex=l,t}var Nr=parseInt("187")>=169,B0=parseInt("187")<=161,Cn=new b,Pn=new b,In=new b,Lr=new re,Dr=new re,Ur=new re,Ou=new b,Fu=new b,Bu=new b,hs=new b;function k0(i,e,t,n,s,r,o,a){let l;if(r===da?l=i.intersectTriangle(n,t,e,!0,s):l=i.intersectTriangle(e,t,n,r!==Ae,s),l===null)return null;let c=i.origin.distanceTo(s);return c<o||c>a?null:{distance:c,point:s.clone()}}function ku(i,e,t,n,s,r,o,a,l,c,u){Cn.fromBufferAttribute(e,r),Pn.fromBufferAttribute(e,o),In.fromBufferAttribute(e,a);let f=k0(i,Cn,Pn,In,hs,l,c,u);if(f){if(n){Lr.fromBufferAttribute(n,r),Dr.fromBufferAttribute(n,o),Ur.fromBufferAttribute(n,a),f.uv=new re;let d=dt.getInterpolation(hs,Cn,Pn,In,Lr,Dr,Ur,f.uv);Nr||(f.uv=d)}if(s){Lr.fromBufferAttribute(s,r),Dr.fromBufferAttribute(s,o),Ur.fromBufferAttribute(s,a),f.uv1=new re;let d=dt.getInterpolation(hs,Cn,Pn,In,Lr,Dr,Ur,f.uv1);Nr||(f.uv1=d),B0&&(f.uv2=f.uv1)}if(t){Ou.fromBufferAttribute(t,r),Fu.fromBufferAttribute(t,o),Bu.fromBufferAttribute(t,a),f.normal=new b;let d=dt.getInterpolation(hs,Cn,Pn,In,Ou,Fu,Bu,f.normal);f.normal.dot(i.direction)>0&&f.normal.multiplyScalar(-1),Nr||(f.normal=d)}let h={a:r,b:o,c:a,normal:new b,materialIndex:0};if(dt.getNormal(Cn,Pn,In,h.normal),f.face=h,f.faceIndex=r,Nr){let d=new b;dt.getBarycoord(hs,Cn,Pn,In,d),f.barycoord=d}}return f}function zu(i){return i&&i.isMaterial?i.side:i}function yi(i,e,t,n,s,r,o){let a=n*3,l=a+0,c=a+1,u=a+2,{index:f,groups:h}=i;i.index&&(l=f.getX(l),c=f.getX(c),u=f.getX(u));let{position:d,normal:p,uv:g,uv1:m}=i.attributes;if(Array.isArray(e)){let _=n*3;for(let x=0,v=h.length;x<v;x++){let{start:y,count:S,materialIndex:A}=h[x];if(_>=y&&_<y+S){let T=zu(e[A]),M=ku(t,d,p,g,m,l,c,u,T,r,o);if(M)if(M.faceIndex=n,M.face.materialIndex=A,s)s.push(M);else return M}}}else{let _=zu(e),x=ku(t,d,p,g,m,l,c,u,_,r,o);if(x)if(x.faceIndex=n,x.face.materialIndex=0,s)s.push(x);else return x}return null}function fe(i,e,t,n){let s=i.a,r=i.b,o=i.c,a=e,l=e+1,c=e+2;t&&(a=t.getX(a),l=t.getX(l),c=t.getX(c)),s.x=n.getX(a),s.y=n.getY(a),s.z=n.getZ(a),r.x=n.getX(l),r.y=n.getY(l),r.z=n.getZ(l),o.x=n.getX(c),o.y=n.getY(c),o.z=n.getZ(c)}function Vu(i,e,t,n,s,r,o,a){let{geometry:l,_indirectBuffer:c}=i;for(let u=n,f=n+s;u<f;u++)yi(l,e,t,u,r,o,a)}function Hu(i,e,t,n,s,r,o){let{geometry:a,_indirectBuffer:l}=i,c=1/0,u=null;for(let f=n,h=n+s;f<h;f++){let d;d=yi(a,e,t,f,null,r,o),d&&d.distance<c&&(u=d,c=d.distance)}return u}function Gu(i,e,t,n,s,r,o){let{geometry:a}=t,{index:l}=a,c=a.attributes.position;for(let u=i,f=e+i;u<f;u++){let h;if(h=u,fe(o,h*3,l,c),o.needsUpdate=!0,n(o,h,s,r))return!0}return!1}function Wu(i,e=null){e&&Array.isArray(e)&&(e=new Set(e));let t=i.geometry,n=t.index?t.index.array:null,s=t.attributes.position,r,o,a,l,c=0,u=i._roots;for(let h=0,d=u.length;h<d;h++)r=u[h],o=new Uint32Array(r),a=new Uint16Array(r),l=new Float32Array(r),f(0,c),c+=r.byteLength;function f(h,d,p=!1){let g=h*2;if(K(g,a)){let m=ne(h,o),_=ie(g,a),x=1/0,v=1/0,y=1/0,S=-1/0,A=-1/0,T=-1/0;for(let M=3*m,E=3*(m+_);M<E;M++){let w=n[M],P=s.getX(w),R=s.getY(w),C=s.getZ(w);P<x&&(x=P),P>S&&(S=P),R<v&&(v=R),R>A&&(A=R),C<y&&(y=C),C>T&&(T=C)}return l[h+0]!==x||l[h+1]!==v||l[h+2]!==y||l[h+3]!==S||l[h+4]!==A||l[h+5]!==T?(l[h+0]=x,l[h+1]=v,l[h+2]=y,l[h+3]=S,l[h+4]=A,l[h+5]=T,!0):!1}else{let m=Q(h),_=ee(h,o),x=p,v=!1,y=!1;if(e){if(!x){let w=m/8+d/32,P=_/8+d/32;v=e.has(w),y=e.has(P),x=!v&&!y}}else v=!0,y=!0;let S=x||v,A=x||y,T=!1;S&&(T=f(m,d,x));let M=!1;A&&(M=f(_,d,x));let E=T||M;if(E)for(let w=0;w<3;w++){let P=m+w,R=_+w,C=l[P],N=l[P+3],I=l[R],L=l[R+3];l[h+w]=C<I?C:I,l[h+w+3]=N>L?N:L}return E}}}function Ue(i,e,t,n,s){let r,o,a,l,c,u,f=1/t.direction.x,h=1/t.direction.y,d=1/t.direction.z,p=t.origin.x,g=t.origin.y,m=t.origin.z,_=e[i],x=e[i+3],v=e[i+1],y=e[i+3+1],S=e[i+2],A=e[i+3+2];return f>=0?(r=(_-p)*f,o=(x-p)*f):(r=(x-p)*f,o=(_-p)*f),h>=0?(a=(v-g)*h,l=(y-g)*h):(a=(y-g)*h,l=(v-g)*h),r>l||a>o||((a>r||isNaN(r))&&(r=a),(l<o||isNaN(o))&&(o=l),d>=0?(c=(S-m)*d,u=(A-m)*d):(c=(A-m)*d,u=(S-m)*d),r>u||c>o)?!1:((c>r||r!==r)&&(r=c),(u<o||o!==o)&&(o=u),r<=s&&o>=n)}function Xu(i,e,t,n,s,r,o,a){let{geometry:l,_indirectBuffer:c}=i;for(let u=n,f=n+s;u<f;u++){let h=c?c[u]:u;yi(l,e,t,h,r,o,a)}}function qu(i,e,t,n,s,r,o){let{geometry:a,_indirectBuffer:l}=i,c=1/0,u=null;for(let f=n,h=n+s;f<h;f++){let d;d=yi(a,e,t,l?l[f]:f,null,r,o),d&&d.distance<c&&(u=d,c=d.distance)}return u}function Yu(i,e,t,n,s,r,o){let{geometry:a}=t,{index:l}=a,c=a.attributes.position;for(let u=i,f=e+i;u<f;u++){let h;if(h=t.resolveTriangleIndex(u),fe(o,h*3,l,c),o.needsUpdate=!0,n(o,h,s,r))return!0}return!1}function Zu(i,e,t,n,s,r,o){Z.setBuffer(i._roots[e]),Ue(0,Z.float32Array,n,r,o)&&Ga(0,i,t,n,s,r,o),Z.clearBuffer()}function Ga(i,e,t,n,s,r,o){let{float32Array:a,uint16Array:l,uint32Array:c}=Z,u=i*2;if(K(u,l)){let h=ne(i,c),d=ie(u,l);Vu(e,t,n,h,d,s,r,o)}else{let h=Q(i);Ue(h,a,n,r,o)&&Ga(h,e,t,n,s,r,o);let d=ee(i,c);Ue(d,a,n,r,o)&&Ga(d,e,t,n,s,r,o)}}var z0=["x","y","z"];function $u(i,e,t,n,s,r){Z.setBuffer(i._roots[e]);let o=null;return Ue(0,Z.float32Array,n,s,r)&&(o=Wa(0,i,t,n,s,r)),Z.clearBuffer(),o}function Wa(i,e,t,n,s,r){let{float32Array:o,uint16Array:a,uint32Array:l}=Z,c=i*2;if(K(c,a)){let f=ne(i,l),h=ie(c,a);return Hu(e,t,n,f,h,s,r)}else{let f=hi(i,l),h=z0[f],p=n.direction[h]>=0,g,m;p?(g=Q(i),m=ee(i,l)):(g=ee(i,l),m=Q(i));let x=Ue(g,o,n,s,r)?Wa(g,e,t,n,s,r):null;if(x){let S=x.point[h];if(p?S<=o[m+f]:S>=o[m+f+3])return x}let y=Ue(m,o,n,s,r)?Wa(m,e,t,n,s,r):null;return x&&y?x.distance<=y.distance?x:y:x||y||null}}var Or=new J,vi=new Ie,Si=new Ie,fs=new he,Ju=new xe,Fr=new xe;function Ku(i,e,t,n){Z.setBuffer(i._roots[e]);let s=Xa(0,i,t,n);return Z.clearBuffer(),s}function Xa(i,e,t,n,s=null){let{float32Array:r,uint16Array:o,uint32Array:a}=Z,l=i*2;if(s===null&&(t.boundingBox||t.computeBoundingBox(),Ju.set(t.boundingBox.min,t.boundingBox.max,n),s=Ju),K(l,o)){let u=e.geometry,f=u.index,h=u.attributes.position,d=t.index,p=t.attributes.position,g=ne(i,a),m=ie(l,o);if(fs.copy(n).invert(),t.boundsTree)return se(i,r,Fr),Fr.matrix.copy(fs),Fr.needsUpdate=!0,t.boundsTree.shapecast({intersectsBounds:x=>Fr.intersectsBox(x),intersectsTriangle:x=>{x.a.applyMatrix4(n),x.b.applyMatrix4(n),x.c.applyMatrix4(n),x.needsUpdate=!0;for(let v=g*3,y=(m+g)*3;v<y;v+=3)if(fe(Si,v,f,h),Si.needsUpdate=!0,x.intersectsTriangle(Si))return!0;return!1}});{let _=ln(t);for(let x=g*3,v=(m+g)*3;x<v;x+=3){fe(vi,x,f,h),vi.a.applyMatrix4(fs),vi.b.applyMatrix4(fs),vi.c.applyMatrix4(fs),vi.needsUpdate=!0;for(let y=0,S=_*3;y<S;y+=3)if(fe(Si,y,d,p),Si.needsUpdate=!0,vi.intersectsTriangle(Si))return!0}}}else{let u=Q(i),f=ee(i,a);return se(u,r,Or),!!(s.intersectsBox(Or)&&Xa(u,e,t,n,s)||(se(f,r,Or),s.intersectsBox(Or)&&Xa(f,e,t,n,s)))}}var Br=new he,qa=new xe,ds=new xe,V0=new b,H0=new b,G0=new b,W0=new b;function ju(i,e,t,n={},s={},r=0,o=1/0){e.boundingBox||e.computeBoundingBox(),qa.set(e.boundingBox.min,e.boundingBox.max,t),qa.needsUpdate=!0;let a=i.geometry,l=a.attributes.position,c=a.index,u=e.attributes.position,f=e.index,h=He.getPrimitive(),d=He.getPrimitive(),p=V0,g=H0,m=null,_=null;s&&(m=G0,_=W0);let x=1/0,v=null,y=null;return Br.copy(t).invert(),ds.matrix.copy(Br),i.shapecast({boundsTraverseOrder:S=>qa.distanceToBox(S),intersectsBounds:(S,A,T)=>T<x&&T<o?(A&&(ds.min.copy(S.min),ds.max.copy(S.max),ds.needsUpdate=!0),!0):!1,intersectsRange:(S,A)=>{if(e.boundsTree)return e.boundsTree.shapecast({boundsTraverseOrder:M=>ds.distanceToBox(M),intersectsBounds:(M,E,w)=>w<x&&w<o,intersectsRange:(M,E)=>{for(let w=M,P=M+E;w<P;w++){fe(d,3*w,f,u),d.a.applyMatrix4(t),d.b.applyMatrix4(t),d.c.applyMatrix4(t),d.needsUpdate=!0;for(let R=S,C=S+A;R<C;R++){fe(h,3*R,c,l),h.needsUpdate=!0;let N=h.distanceToTriangle(d,p,m);if(N<x&&(g.copy(p),_&&_.copy(m),x=N,v=R,y=w),N<r)return!0}}}});{let T=ln(e);for(let M=0,E=T;M<E;M++){fe(d,3*M,f,u),d.a.applyMatrix4(t),d.b.applyMatrix4(t),d.c.applyMatrix4(t),d.needsUpdate=!0;for(let w=S,P=S+A;w<P;w++){fe(h,3*w,c,l),h.needsUpdate=!0;let R=h.distanceToTriangle(d,p,m);if(R<x&&(g.copy(p),_&&_.copy(m),x=R,v=w,y=M),R<r)return!0}}}}}),He.releasePrimitive(h),He.releasePrimitive(d),x===1/0?null:(n.point?n.point.copy(g):n.point=g.clone(),n.distance=x,n.faceIndex=v,s&&(s.point?s.point.copy(_):s.point=_.clone(),s.point.applyMatrix4(Br),g.applyMatrix4(Br),s.distance=g.sub(s.point).length(),s.faceIndex=y),n)}function Qu(i,e=null){e&&Array.isArray(e)&&(e=new Set(e));let t=i.geometry,n=t.index?t.index.array:null,s=t.attributes.position,r,o,a,l,c=0,u=i._roots;for(let h=0,d=u.length;h<d;h++)r=u[h],o=new Uint32Array(r),a=new Uint16Array(r),l=new Float32Array(r),f(0,c),c+=r.byteLength;function f(h,d,p=!1){let g=h*2;if(K(g,a)){let m=ne(h,o),_=ie(g,a),x=1/0,v=1/0,y=1/0,S=-1/0,A=-1/0,T=-1/0;for(let M=m,E=m+_;M<E;M++){let w=3*i.resolveTriangleIndex(M);for(let P=0;P<3;P++){let R=w+P;R=n?n[R]:R;let C=s.getX(R),N=s.getY(R),I=s.getZ(R);C<x&&(x=C),C>S&&(S=C),N<v&&(v=N),N>A&&(A=N),I<y&&(y=I),I>T&&(T=I)}}return l[h+0]!==x||l[h+1]!==v||l[h+2]!==y||l[h+3]!==S||l[h+4]!==A||l[h+5]!==T?(l[h+0]=x,l[h+1]=v,l[h+2]=y,l[h+3]=S,l[h+4]=A,l[h+5]=T,!0):!1}else{let m=Q(h),_=ee(h,o),x=p,v=!1,y=!1;if(e){if(!x){let w=m/8+d/32,P=_/8+d/32;v=e.has(w),y=e.has(P),x=!v&&!y}}else v=!0,y=!0;let S=x||v,A=x||y,T=!1;S&&(T=f(m,d,x));let M=!1;A&&(M=f(_,d,x));let E=T||M;if(E)for(let w=0;w<3;w++){let P=m+w,R=_+w,C=l[P],N=l[P+3],I=l[R],L=l[R+3];l[h+w]=C<I?C:I,l[h+w+3]=N>L?N:L}return E}}}function eh(i,e,t,n,s,r,o){Z.setBuffer(i._roots[e]),Ue(0,Z.float32Array,n,r,o)&&Ya(0,i,t,n,s,r,o),Z.clearBuffer()}function Ya(i,e,t,n,s,r,o){let{float32Array:a,uint16Array:l,uint32Array:c}=Z,u=i*2;if(K(u,l)){let h=ne(i,c),d=ie(u,l);Xu(e,t,n,h,d,s,r,o)}else{let h=Q(i);Ue(h,a,n,r,o)&&Ya(h,e,t,n,s,r,o);let d=ee(i,c);Ue(d,a,n,r,o)&&Ya(d,e,t,n,s,r,o)}}var X0=["x","y","z"];function th(i,e,t,n,s,r){Z.setBuffer(i._roots[e]);let o=null;return Ue(0,Z.float32Array,n,s,r)&&(o=Za(0,i,t,n,s,r)),Z.clearBuffer(),o}function Za(i,e,t,n,s,r){let{float32Array:o,uint16Array:a,uint32Array:l}=Z,c=i*2;if(K(c,a)){let f=ne(i,l),h=ie(c,a);return qu(e,t,n,f,h,s,r)}else{let f=hi(i,l),h=X0[f],p=n.direction[h]>=0,g,m;p?(g=Q(i),m=ee(i,l)):(g=ee(i,l),m=Q(i));let x=Ue(g,o,n,s,r)?Za(g,e,t,n,s,r):null;if(x){let S=x.point[h];if(p?S<=o[m+f]:S>=o[m+f+3])return x}let y=Ue(m,o,n,s,r)?Za(m,e,t,n,s,r):null;return x&&y?x.distance<=y.distance?x:y:x||y||null}}var kr=new J,Mi=new Ie,bi=new Ie,ps=new he,nh=new xe,zr=new xe;function ih(i,e,t,n){Z.setBuffer(i._roots[e]);let s=$a(0,i,t,n);return Z.clearBuffer(),s}function $a(i,e,t,n,s=null){let{float32Array:r,uint16Array:o,uint32Array:a}=Z,l=i*2;if(s===null&&(t.boundingBox||t.computeBoundingBox(),nh.set(t.boundingBox.min,t.boundingBox.max,n),s=nh),K(l,o)){let u=e.geometry,f=u.index,h=u.attributes.position,d=t.index,p=t.attributes.position,g=ne(i,a),m=ie(l,o);if(ps.copy(n).invert(),t.boundsTree)return se(i,r,zr),zr.matrix.copy(ps),zr.needsUpdate=!0,t.boundsTree.shapecast({intersectsBounds:x=>zr.intersectsBox(x),intersectsTriangle:x=>{x.a.applyMatrix4(n),x.b.applyMatrix4(n),x.c.applyMatrix4(n),x.needsUpdate=!0;for(let v=g,y=m+g;v<y;v++)if(fe(bi,3*e.resolveTriangleIndex(v),f,h),bi.needsUpdate=!0,x.intersectsTriangle(bi))return!0;return!1}});{let _=ln(t);for(let x=g,v=m+g;x<v;x++){let y=e.resolveTriangleIndex(x);fe(Mi,3*y,f,h),Mi.a.applyMatrix4(ps),Mi.b.applyMatrix4(ps),Mi.c.applyMatrix4(ps),Mi.needsUpdate=!0;for(let S=0,A=_*3;S<A;S+=3)if(fe(bi,S,d,p),bi.needsUpdate=!0,Mi.intersectsTriangle(bi))return!0}}}else{let u=Q(i),f=ee(i,a);return se(u,r,kr),!!(s.intersectsBox(kr)&&$a(u,e,t,n,s)||(se(f,r,kr),s.intersectsBox(kr)&&$a(f,e,t,n,s)))}}var Vr=new he,Ja=new xe,ms=new xe,q0=new b,Y0=new b,Z0=new b,$0=new b;function sh(i,e,t,n={},s={},r=0,o=1/0){e.boundingBox||e.computeBoundingBox(),Ja.set(e.boundingBox.min,e.boundingBox.max,t),Ja.needsUpdate=!0;let a=i.geometry,l=a.attributes.position,c=a.index,u=e.attributes.position,f=e.index,h=He.getPrimitive(),d=He.getPrimitive(),p=q0,g=Y0,m=null,_=null;s&&(m=Z0,_=$0);let x=1/0,v=null,y=null;return Vr.copy(t).invert(),ms.matrix.copy(Vr),i.shapecast({boundsTraverseOrder:S=>Ja.distanceToBox(S),intersectsBounds:(S,A,T)=>T<x&&T<o?(A&&(ms.min.copy(S.min),ms.max.copy(S.max),ms.needsUpdate=!0),!0):!1,intersectsRange:(S,A)=>{if(e.boundsTree){let T=e.boundsTree;return T.shapecast({boundsTraverseOrder:M=>ms.distanceToBox(M),intersectsBounds:(M,E,w)=>w<x&&w<o,intersectsRange:(M,E)=>{for(let w=M,P=M+E;w<P;w++){let R=T.resolveTriangleIndex(w);fe(d,3*R,f,u),d.a.applyMatrix4(t),d.b.applyMatrix4(t),d.c.applyMatrix4(t),d.needsUpdate=!0;for(let C=S,N=S+A;C<N;C++){let I=i.resolveTriangleIndex(C);fe(h,3*I,c,l),h.needsUpdate=!0;let L=h.distanceToTriangle(d,p,m);if(L<x&&(g.copy(p),_&&_.copy(m),x=L,v=C,y=w),L<r)return!0}}}})}else{let T=ln(e);for(let M=0,E=T;M<E;M++){fe(d,3*M,f,u),d.a.applyMatrix4(t),d.b.applyMatrix4(t),d.c.applyMatrix4(t),d.needsUpdate=!0;for(let w=S,P=S+A;w<P;w++){let R=i.resolveTriangleIndex(w);fe(h,3*R,c,l),h.needsUpdate=!0;let C=h.distanceToTriangle(d,p,m);if(C<x&&(g.copy(p),_&&_.copy(m),x=C,v=w,y=M),C<r)return!0}}}}}),He.releasePrimitive(h),He.releasePrimitive(d),x===1/0?null:(n.point?n.point.copy(g):n.point=g.clone(),n.distance=x,n.faceIndex=v,s&&(s.point?s.point.copy(_):s.point=_.clone(),s.point.applyMatrix4(Vr),g.applyMatrix4(Vr),s.distance=g.sub(s.point).length(),s.faceIndex=y),n)}function Ka(i,e,t){return i===null?null:(i.point.applyMatrix4(e.matrixWorld),i.distance=i.point.distanceTo(t.ray.origin),i.object=e,i)}var Hr=new xe,Gr=new st,rh=new b,oh=new he,ah=new b,ja=["getX","getY","getZ"],Wr=class i extends Ir{static serialize(e,t={}){t={cloneBuffers:!0,...t};let n=e.geometry,s=e._roots,r=e._indirectBuffer,o=n.getIndex(),a={version:1,roots:null,index:null,indirectBuffer:null};return t.cloneBuffers?(a.roots=s.map(l=>l.slice()),a.index=o?o.array.slice():null,a.indirectBuffer=r?r.slice():null):(a.roots=s,a.index=o?o.array:null,a.indirectBuffer=r),a}static deserialize(e,t,n={}){n={setIndex:!0,indirect:!!e.indirectBuffer,...n};let{index:s,roots:r,indirectBuffer:o}=e;e.version||(console.warn("MeshBVH.deserialize: Serialization format has been changed and will be fixed up. It is recommended to regenerate any stored serialized data."),l(r));let a=new i(t,{...n,[os]:!0});if(a._roots=r,a._indirectBuffer=o||null,n.setIndex){let c=t.getIndex();if(c===null){let u=new Ce(e.index,1,!1);t.setIndex(u)}else c.array!==s&&(c.array.set(s),c.needsUpdate=!0)}return a;function l(c){for(let u=0;u<c.length;u++){let f=c[u],h=new Uint32Array(f),d=new Uint16Array(f);for(let p=0,g=f.byteLength/32;p<g;p++){let m=8*p,_=2*m;K(_,d)||(h[m+6]=h[m+6]/8-p)}}}}get primitiveStride(){return 3}get resolveTriangleIndex(){return this.resolvePrimitiveIndex}shiftTriangleOffsets(e){return super.shiftPrimitiveOffsets(e)}writePrimitiveBounds(e,t,n){let s=this.geometry,r=this._indirectBuffer,o=s.attributes.position,a=s.index?s.index.array:null,c=(r?r[e]:e)*3,u=c+0,f=c+1,h=c+2;a&&(u=a[u],f=a[f],h=a[h]);for(let d=0;d<3;d++){let p=o[ja[d]](u),g=o[ja[d]](f),m=o[ja[d]](h),_=p;g<_&&(_=g),m<_&&(_=m);let x=p;g>x&&(x=g),m>x&&(x=m),t[n+d]=_,t[n+d+3]=x}return t}computePrimitiveBounds(e,t,n){let s=this.geometry,r=this._indirectBuffer,o=s.attributes.position,a=s.index?s.index.array:null,l=o.normalized;if(e<0||t+e-n.offset>n.length/6)throw new Error("MeshBVH: compute triangle bounds range is invalid.");let c=o.array,u=o.offset||0,f=3;o.isInterleavedBufferAttribute&&(f=o.data.stride);let h=["getX","getY","getZ"],d=n.offset;for(let p=e,g=e+t;p<g;p++){let _=(r?r[p]:p)*3,x=(p-d)*6,v=_+0,y=_+1,S=_+2;a&&(v=a[v],y=a[y],S=a[S]),l||(v=v*f+u,y=y*f+u,S=S*f+u);for(let A=0;A<3;A++){let T,M,E;l?(T=o[h[A]](v),M=o[h[A]](y),E=o[h[A]](S)):(T=c[v+A],M=c[y+A],E=c[S+A]);let w=T;M<w&&(w=M),E<w&&(w=E);let P=T;M>P&&(P=M),E>P&&(P=E);let R=(P-w)/2,C=A*2;n[x+C+0]=w+R,n[x+C+1]=R+(Math.abs(w)+R)*ui}}return n}raycastObject3D(e,t,n=[]){let{material:s}=e;if(s===void 0)return;oh.copy(e.matrixWorld).invert(),Gr.copy(t.ray).applyMatrix4(oh),ah.setFromMatrixScale(e.matrixWorld),rh.copy(Gr.direction).multiply(ah);let r=rh.length(),o=t.near/r,a=t.far/r;if(t.firstHitOnly===!0){let l=this.raycastFirst(Gr,s,o,a);l=Ka(l,e,t),l&&n.push(l)}else{let l=this.raycast(Gr,s,o,a);for(let c=0,u=l.length;c<u;c++){let f=Ka(l[c],e,t);f&&n.push(f)}}return n}refit(e=null){return(this.indirect?Qu:Wu)(this,e)}raycast(e,t=xr,n=0,s=1/0){let r=this._roots,o=[],a=this.indirect?eh:Zu;for(let l=0,c=r.length;l<c;l++)a(this,l,t,e,o,n,s);return o}raycastFirst(e,t=xr,n=0,s=1/0){let r=this._roots,o=null,a=this.indirect?th:$u;for(let l=0,c=r.length;l<c;l++){let u=a(this,l,t,e,n,s);u!=null&&(o==null||u.distance<o.distance)&&(o=u)}return o}intersectsGeometry(e,t){let n=!1,s=this._roots,r=this.indirect?ih:Ku;for(let o=0,a=s.length;o<a&&(n=r(this,o,e,t),!n);o++);return n}shapecast(e){let t=He.getPrimitive(),n=super.shapecast({...e,intersectsPrimitive:e.intersectsTriangle,scratchPrimitive:t,iterate:this.indirect?Yu:Gu});return He.releasePrimitive(t),n}bvhcast(e,t,n){let{intersectsRanges:s,intersectsTriangles:r}=n,o=He.getPrimitive(),a=this.geometry.index,l=this.geometry.attributes.position,c=He.getPrimitive(),u=e.geometry.index,f=e.geometry.attributes.position;if(r){if(!(e instanceof i))throw new Error('MeshBVH: "intersectsTriangles" callback can only be used with another MeshBVH.');let h=(d,p,g,m,_,x,v,y)=>{for(let S=g,A=g+m;S<A;S++){let T=e.resolveTriangleIndex(S);fe(c,T*3,u,f),c.a.applyMatrix4(t),c.b.applyMatrix4(t),c.c.applyMatrix4(t),c.needsUpdate=!0;for(let M=d,E=d+p;M<E;M++){let w=this.resolveTriangleIndex(M);if(fe(o,w*3,a,l),o.needsUpdate=!0,r(o,c,w,T,_,x,v,y))return!0}}return!1};if(s){let d=s;s=function(p,g,m,_,x,v,y,S){return d(p,g,m,_,x,v,y,S)?!0:h(p,g,m,_,x,v,y,S)}}else s=h}return super.bvhcast(e,t,{intersectsRanges:s})}intersectsBox(e,t){return Hr.set(e.min,e.max,t),Hr.needsUpdate=!0,this.shapecast({intersectsBounds:n=>Hr.intersectsBox(n),intersectsTriangle:n=>Hr.intersectsTriangle(n)})}intersectsSphere(e){return this.shapecast({intersectsBounds:t=>e.intersectsBox(t),intersectsTriangle:t=>t.intersectsSphere(e)})}closestPointToGeometry(e,t,n={},s={},r=0,o=1/0){return(this.indirect?sh:ju)(this,e,t,n,s,r,o)}closestPointToPoint(e,t={},n=0,s=1/0){return Uu(this,e,t,n,s)}};function ch(i,e=!1){let t=i[0].index!==null,n=new Set(Object.keys(i[0].attributes)),s=new Set(Object.keys(i[0].morphAttributes)),r={},o={},a=i[0].morphTargetsRelative,l=new pt;l.morphTargetsRelative=a;let c=0;for(let u=0;u<i.length;++u){let f=i[u],h=0,d=0;if(t!==(f.index!==null))return console.error("THREE.BufferGeometryUtils: .mergeGeometries() failed with geometry at index "+u+". All geometries must have compatible attributes; make sure index attribute exists among all geometries, or in none of them."),null;for(let p in f.attributes){if(!n.has(p))return console.error("THREE.BufferGeometryUtils: .mergeGeometries() failed with geometry at index "+u+'. All geometries must have compatible attributes; make sure "'+p+'" attribute exists among all geometries, or in none of them.'),null;r[p]===void 0&&(r[p]=[]),r[p].push(f.attributes[p]),h++}if(h!==n.size)return console.error("THREE.BufferGeometryUtils: .mergeGeometries() failed with geometry at index "+u+". Make sure all geometries have the same number of attributes."),null;if(a!==f.morphTargetsRelative)return console.error("THREE.BufferGeometryUtils: .mergeGeometries() failed with geometry at index "+u+". .morphTargetsRelative must be consistent throughout all geometries."),null;for(let p in f.morphAttributes){if(!s.has(p))return console.error("THREE.BufferGeometryUtils: .mergeGeometries() failed with geometry at index "+u+".  .morphAttributes must be consistent throughout all geometries."),null;if(f.morphAttributes[p].length!==i[0].morphAttributes[p].length)return console.error("THREE.BufferGeometryUtils: .mergeGeometries() failed with geometry at index "+u+'. All geometries must have the same number of morph targets for the "'+p+'" morph attribute.'),null;o[p]===void 0&&(o[p]=[]),o[p].push(f.morphAttributes[p]),d++}if(d!==s.size)return console.error("THREE.BufferGeometryUtils: .mergeGeometries() failed with geometry at index "+u+". Make sure all geometries have the same number of morph attributes."),null;if(e){let p;if(t)p=f.index.count;else if(f.attributes.position!==void 0)p=f.attributes.position.count;else return console.error("THREE.BufferGeometryUtils: .mergeGeometries() failed with geometry at index "+u+". The geometry must have either an index or a position attribute"),null;l.addGroup(c,p,u),c+=p}}if(t){let u=0,f=[];for(let h=0;h<i.length;++h){let d=i[h].index;for(let p=0;p<d.count;++p)f.push(d.getX(p)+u);u+=i[h].attributes.position.count}l.setIndex(f)}for(let u in r){let f=lh(r[u]);if(!f)return console.error("THREE.BufferGeometryUtils: .mergeGeometries() failed while trying to merge the "+u+" attribute."),null;l.setAttribute(u,f)}for(let u in o){let f=o[u][0].length;if(f!==0){l.morphAttributes=l.morphAttributes||{},l.morphAttributes[u]=[];for(let h=0;h<f;++h){let d=[];for(let g=0;g<o[u].length;++g)d.push(o[u][g][h]);let p=lh(d);if(!p)return console.error("THREE.BufferGeometryUtils: .mergeGeometries() failed while trying to merge the "+u+" morphAttribute."),null;l.morphAttributes[u].push(p)}}}return l}function lh(i){let e,t,n,s=-1,r=0;for(let c=0;c<i.length;++c){let u=i[c];if(e===void 0&&(e=u.array.constructor),e!==u.array.constructor)return console.error("THREE.BufferGeometryUtils: .mergeAttributes() failed. BufferAttribute.array must be of consistent array types across matching attributes."),null;if(t===void 0&&(t=u.itemSize),t!==u.itemSize)return console.error("THREE.BufferGeometryUtils: .mergeAttributes() failed. BufferAttribute.itemSize must be consistent across matching attributes."),null;if(n===void 0&&(n=u.normalized),n!==u.normalized)return console.error("THREE.BufferGeometryUtils: .mergeAttributes() failed. BufferAttribute.normalized must be consistent across matching attributes."),null;if(s===-1&&(s=u.gpuType),s!==u.gpuType)return console.error("THREE.BufferGeometryUtils: .mergeAttributes() failed. BufferAttribute.gpuType must be consistent across matching attributes."),null;r+=u.count*t}let o=new e(r),a=new Ce(o,t,n),l=0;for(let c=0;c<i.length;++c){let u=i[c];if(u.isInterleavedBufferAttribute){let f=l/t;for(let h=0,d=u.count;h<d;h++)for(let p=0;p<t;p++){let g=u.getComponent(h,p);a.setComponent(h+f,p,g)}}else o.set(u.array,l);l+=u.count*t}return s!==void 0&&(a.gpuType=s),a}function uh(i){let e=ch(i.coll.map(n=>{let s=new pt;return s.setAttribute("position",n.attributes.position),s}),!1),t=new Wr(e,{maxLeafTris:8});return e.boundsTree=t,{geo:e,bvh:t}}var _t={monkey:{climb:!0,drop:6.5,head:1.25},monkeyNoArm:{climb:!1,drop:6.5,head:1.25},monster:{climb:!0,drop:6.5,head:2.35,clear:0}},Nn=.55,J0=6;function hh(i,e,t=.5,n=1/0){let s=e.min.x,r=e.min.z,o=Math.ceil((e.max.x-s)/t),a=Math.ceil((e.max.z-r)/t),l=e.max.y+2,c=new st(new b,new b(0,-1,0)),u=[],f=[],h=[],d=[],p=[],g=new Array(o*a);for(let C=0;C<a;C++)for(let N=0;N<o;N++){let I=s+(N+.5)*t,L=r+(C+.5)*t;c.origin.set(I,l,L);let U=i.raycast(c,Ae).sort((D,O)=>D.distance-O.distance),F=[];for(let D of U){let O=D.point.y;if(D.face.normal.y<=.7||O>n)continue;let B=1/0;for(let G of U){if(G===D)continue;let le=G.point.y-O;(le>.02||le>-.02&&G.face.normal.y<-.5)&&(B=Math.min(B,Math.max(0,le)))}if(B<1.2||F.some(G=>Math.abs(f[G]-O)<.05))continue;let z=u.length;u.push(I),f.push(O),h.push(L),d.push(Math.min(B,99)),p.push(C*o+N),F.push(z)}F.sort((D,O)=>f[O]-f[D]),g[C*o+N]=F}let m=u.length,_={x:Float32Array.from(u),y:Float32Array.from(f),z:Float32Array.from(h),head:Float32Array.from(d),ci:Int32Array.from(p)},x=new Array(m),v=new Float32Array(m),y=new Uint8Array(m),S=[[1,0],[-1,0],[0,1],[0,-1],[1,1],[1,-1],[-1,1],[-1,-1]],A=(C,N,I)=>{let L=g[C];if(!L)return-1;let U=-1,F=I;for(let D of L){let O=Math.abs(_.y[D]-N);O<=F&&(F=O,U=D)}return U};for(let C=0;C<m;C++){let N=_.ci[C],I=N%o,L=N/o|0,U=_.y[C],F=0,D=0;for(let O=0;O<4;O++){let B=I+S[O][0],z=L+S[O][1];if(B<0||z<0||B>=o||z>=a)continue;let G=z*o+B;A(G,U,Nn)>=0&&F++,A(G,U,Nn)<0&&D++}y[C]=F>=3?1:0,v[C]=D}let T=v.slice();for(let C=0;C<m;C++){if(!y[C])continue;let N=_.ci[C],I=N%o,L=N/o|0,U=0;for(let[F,D]of S){let O=I+F,B=L+D;if(O<0||B<0||O>=o||B>=a)continue;let z=A(B*o+O,_.y[C],Nn);z>=0&&(U=Math.max(U,v[z]))}T[C]=v[C]*1.2+U*.4}let M=new st(new b,new b);function E(C,N){let I=_.x[N]-_.x[C],L=_.z[N]-_.z[C],U=Math.hypot(I,L);M.direction.set(I/U,0,L/U);for(let F of[.35,.8]){let D=_.y[C]+Math.min(F*(_.y[N]-_.y[C]),_.y[N]-_.y[C]-.15);M.origin.set(_.x[C],D,_.z[C]);let O=i.raycastFirst(M,Ae);if(!O||O.distance>U+.05||Math.abs(O.face.normal.y)>.5)return!1}return!0}for(let C=0;C<m;C++){let N=[];if(y[C]){let I=_.ci[C],L=I%o,U=I/o|0,F=_.y[C];for(let D=0;D<8;D++){let O=L+S[D][0],B=U+S[D][1];if(O<0||B<0||O>=o||B>=a)continue;let z=g[B*o+O];if(z)for(let G of z){if(!y[G])continue;let le=_.y[G]-F,te=-1;Math.abs(le)<=Nn?te=0:le>0&&le<=J0?te=1:le<0&&(te=2),!(te<0)&&(te===1&&(A(B*o+O,F,Nn)>=0||!E(C,G))||D>=4&&(te!==0||A(U*o+O,F,Nn)<0||A(B*o+L,F,Nn)<0)||N.push(G,te))}}}x[C]=N}let w=new Uint8Array(m).fill(9),P=[];for(let C=0;C<m;C++)(!y[C]||v[C]>0)&&(w[C]=0,P.push(C));for(let C=0;C<P.length;C++){let N=P[C];if(w[N]>=3)continue;let I=x[N];for(let L=0;L<I.length;L+=2){let U=I[L];I[L+1]===0&&w[U]>w[N]+1&&(w[U]=w[N]+1,P.push(U))}}return{W:o,H:a,x0:s,z0:r,cell:t,nodes:_,adj:x,pen:T,ok:y,cellNodes:g,N:m,blocked:new Uint8Array(m),clear:w}}var Qa=(i,e,t)=>i===0||i===1&&t.climb||i===2&&-e<=t.drop;function Ne(i,e,t=4){let{W:n,H:s,x0:r,z0:o,cell:a,cellNodes:l,nodes:c,ok:u}=i,f=Math.floor((e.x-r)/a),h=Math.floor((e.z-o)/a),d=-1,p=1/0,g=Math.ceil(t/a);for(let m=0;m<=g;m++){for(let _=h-m;_<=h+m;_++)for(let x=f-m;x<=f+m;x++){if(Math.max(Math.abs(x-f),Math.abs(_-h))!==m||x<0||_<0||x>=n||_>=s)continue;let v=l[_*n+x];if(v)for(let y of v){if(!u[y]||i.blocked[y])continue;let S=c.y[y]-e.y;if(S>1)continue;let A=c.x[y]-e.x,T=c.z[y]-e.z,M=A*A+T*T+(S<0?S*S*4:0);M<p&&(p=M,d=y)}}if(d>=0&&m*a>Math.sqrt(p)+a)break}return d}var Xr=class{constructor(e=1024){this.k=new Float64Array(e),this.v=new Int32Array(e),this.size=0}clear(){this.size=0}push(e,t){if(this.size>=this.k.length){let o=new Float64Array(this.k.length*2),a=new Int32Array(this.k.length*2);o.set(this.k),a.set(this.v),this.k=o,this.v=a}let n=this.k,s=this.v,r=this.size++;for(;r>0;){let o=r-1>>1;if(n[o]<=e)break;n[r]=n[o],s[r]=s[o],r=o}n[r]=e,s[r]=t}pop(){let e=this.k,t=this.v,n=t[0],s=--this.size;if(s>0){let r=e[s],o=t[s],a=0;for(;;){let l=2*a+1;if(l>=s||(l+1<s&&e[l+1]<e[l]&&l++,e[l]>=r))break;e[a]=e[l],t[a]=t[l],a=l}e[a]=r,t[a]=o}return n}},fh=(i,e,t,n,s)=>{let r=i.x[t]-i.x[e],o=i.z[t]-i.z[e],a=i.y[t]-i.y[e];return Math.sqrt(r*r+o*o)+(n===1?1.5+a*.6:n===2?.6:0)+s[t]*.35};function dh(i,e,t,n,s=24e3,r=1){if(i.lastIters=0,e<0||t<0)return null;if(e===t)return[t];let{nodes:o,adj:a,pen:l}=i,c=i.N,u=i._g||(i._g=new Float32Array(c)),f=i._f||(i._f=new Int32Array(c)),h=i._s||(i._s=new Uint32Array(c)),d=i._c||(i._c=new Uint32Array(c));i._stamp=(i._stamp||0)+1;let p=i._stamp,g=o.x[t],m=o.y[t],_=o.z[t],x=Math.hypot(o.x[e]-g,o.z[e]-_);x>18&&(r=Math.max(r,x>45?1.9:1.5));let v=o.x,y=o.y,S=o.z,A=o.head,T=i.blocked,M=i.clear,E=n.clear||0,w=n.head,P=I=>{let L=v[I]-g,U=S[I]-_,F=y[I]-m;return(Math.sqrt(L*L+U*U)+(F<0?-F:F)*.5)*r},R=i._heap||(i._heap=new Xr(4096));R.clear(),h[e]=p,u[e]=0,f[e]=-1,R.push(P(e),e);let C=0;for(;R.size&&C<s;){let I=R.pop();if(d[I]===p)continue;if(d[I]=p,C++,I===t)break;let L=a[I],U=u[I];for(let F=0;F<L.length;F+=2){let D=L[F],O=L[F+1];if(d[D]===p||T[D]||A[D]<w||M[D]<E)continue;let B=y[D]-y[I];if(!Qa(O,B,n))continue;let z=U+fh(o,I,D,O,l);(h[D]!==p||z<u[D])&&(h[D]=p,u[D]=z,f[D]=I,R.push(z+P(D),D))}}if(i.lastIters=C,d[t]!==p)return null;let N=[];for(let I=t;I>=0;I=f[I])N.push(I);return N.reverse()}function el(i,e,t,n=40,s=4e3){let{nodes:r,adj:o,pen:a}=i,l=i.N,c=i._fd||(i._fd=new Float32Array(l)),u=i._ff||(i._ff=new Int32Array(l)),f=i._fs||(i._fs=new Uint32Array(l)),h=i._fc||(i._fc=new Uint32Array(l));i._fstamp=(i._fstamp||0)+1;let d=i._fstamp,p=[],g={list:p,d:c,f:u,st:d,seen:f};if(e<0)return g;let m=i._fheap||(i._fheap=new Xr(4096));m.clear(),f[e]=d,c[e]=0,u[e]=-1,m.push(0,e);let _=r.y,x=r.head,v=i.blocked,y=i.clear,S=t.clear||0,A=t.head;for(;m.size&&p.length<s;){let T=m.pop();if(h[T]===d)continue;let M=c[T];if(M>n)break;h[T]=d,p.push(T);let E=o[T];for(let w=0;w<E.length;w+=2){let P=E[w],R=E[w+1];if(h[P]===d||v[P]||x[P]<A||y[P]<S||!Qa(R,_[P]-_[T],t))continue;let C=M+fh(r,T,P,R,a);(f[P]!==d||C<c[P])&&(f[P]=d,c[P]=C,u[P]=T,m.push(C,P))}}return g}function tl(i,e){let t=[];if(i.seen[e]!==i.st)return t;for(let n=e;n>=0;n=i.f[n])t.push(n);return t.reverse()}function qr(i,e,t,n){if(n=n||new Uint8Array(i.N),n.fill(0),e<0)return n;let{nodes:s,adj:r}=i,o=[e];for(n[e]=1;o.length;){let a=o.pop(),l=r[a];for(let c=0;c<l.length;c+=2){let u=l[c],f=l[c+1];n[u]||i.blocked[u]||s.head[u]<t.head||i.clear[u]<(t.clear||0)||Qa(f,s.y[u]-s.y[a],t)&&(n[u]=1,o.push(u))}}return n}var Oe=new Pe,Ti=new J,ph=new b,mh=new b,me=new b,ge=new st(new b,new b),Ei=new b,Yr=new b;function nl(i,e){let t=i.bvh;Oe.start.set(e.pos.x,e.pos.y+e.r,e.pos.z),Oe.end.set(e.pos.x,e.pos.y+e.r+e.h,e.pos.z);let n=!1,s=0,r=0,o=0,a=0,l=!1;for(let c=0;c<3;c++){let u=!1;Ti.makeEmpty(),Ti.expandByPoint(Oe.start),Ti.expandByPoint(Oe.end),Ti.min.addScalar(-e.r),Ti.max.addScalar(e.r),t.shapecast({intersectsBounds:f=>f.intersectsBox(Ti),intersectsTriangle:f=>{let h=f.closestPointToSegment(Oe,ph,mh);if(h<e.r){h<1e-5?(me.copy(f.getNormal(Ei)),me.y<0&&Math.abs(me.y)>.7&&me.negate()):me.copy(mh).sub(ph).divideScalar(h);let d=e.r-h;Oe.start.addScaledVector(me,d),Oe.end.addScaledVector(me,d),me.y>.45?(n=!0,s=Math.max(s,me.y)):me.y<-.6?l=!0:Math.abs(me.y)<.45&&(r+=me.x,o+=me.z,a++),u=!0}}});for(let f of i.blockers){if(!f.on)continue;let h=yr.clamp((f.box.min.y+f.box.max.y)/2,Oe.start.y,Oe.end.y);Yr.set(Oe.start.x,h,Oe.start.z),f.box.clampPoint(Yr,Ei);let d=Yr.distanceTo(Ei);if(d<e.r&&d>1e-5){me.copy(Yr).sub(Ei).divideScalar(d);let p=e.r-d;Oe.start.addScaledVector(me,p),Oe.end.addScaledVector(me,p),Math.abs(me.y)<.5?(r+=me.x,o+=me.z,a++):me.y>.55&&(n=!0),u=!0}}if(!u)break}if(e.pos.set(Oe.start.x,Oe.start.y-e.r,Oe.start.z),e.ground=n,n&&e.vel.y<0&&(e.vel.y=0),l&&e.vel.y>0&&(e.vel.y=0),a){let c=Math.hypot(r,o)||1;r/=c,o/=c,e.wallN=e.wallN||new b,e.wallN.set(r,0,o);let u=e.vel.x*r+e.vel.z*o;u<0&&(e.vel.x-=r*u,e.vel.z-=o*u)}else e.wallN=null}function gh(i,e,t,n,s){let r=Math.hypot(t,n);if(r<.01)return!1;ge.origin.set(e.pos.x+t/r*(e.r+.18),e.pos.y+s+.05,e.pos.z+n/r*(e.r+.18)),ge.direction.set(0,-1,0);let o=i.bvh.raycastFirst(ge,Ae);if(!o||o.distance>s+.04||o.face.normal.y<.7)return!1;let a=o.point.y;if(a-e.pos.y<.06)return!1;ge.origin.set(ge.origin.x,a+.05,ge.origin.z),ge.direction.set(0,1,0);let l=i.bvh.raycastFirst(ge,Ae);return l&&l.distance<e.h+e.r*2?!1:(e.pos.y=a+.02,e.vel.y<0&&(e.vel.y=0),!0)}function At(i,e,t){me.subVectors(t,e);let n=me.length();if(n<.01)return!0;ge.origin.copy(e),ge.direction.copy(me).divideScalar(n);let s=i.bvh.raycastFirst(ge,Ae);if(s&&s.distance<n-.05)return!1;for(let r of i.blockers)if(r.on&&ge.intersectsBox(r.box)&&ge.origin.distanceTo(ge.intersectBox(r.box,Ei))<n)return!1;return!0}function cn(i,e,t,n){ge.origin.copy(e),ge.direction.copy(t);let s=i.bvh.raycastFirst(ge,Ae),r=s&&s.distance<n?s.distance:n;for(let o of i.blockers)if(o.on){let a=ge.intersectBox(o.box,Ei);a&&(r=Math.min(r,e.distanceTo(a)))}return r}function _h(i,e){ge.origin.copy(e),ge.direction.set(0,1,0);let t=i.bvh.raycastFirst(ge,Ae);if(!t||t.face.normal.y<=.5)return!1;ge.direction.set(0,-1,0);let n=i.bvh.raycastFirst(ge,Ae);return!!n&&n.face.normal.y<-.5}var $r={song:{name:"S\u1ED1ng s\xF3t",time:210,door:75,desc:"Tr\u1ED1n Qu\xE1i Kh\u1EC9 cho t\u1EDBi khi c\u1EEDa tho\xE1t m\u1EDF, r\u1ED3i ch\u1EA1y ra c\u1EEDa. B\u1ECB b\u1EAFt l\xE0 b\u1ECB lo\u1EA1i."},nhiem:{name:"L\xE2y nhi\u1EC5m",time:180,desc:"Kh\u1EC9 b\u1ECB b\u1EAFt ho\xE1 th\xE0nh qu\xE1i v\xE0 \u0111i s\u0103n c\xF9ng. C\xF2n m\u1ED9t con s\u1ED1ng \u0111\u1EBFn h\u1EBFt gi\u1EDD l\xE0 th\u1EAFng."},thoat:{name:"Ch\u1EA1y tr\u1ED1n",time:270,desc:"C\xF9ng nhau s\u1EEDa 4 tr\u1EA1m \u0111i\u1EC7n \u0111\u1EC3 m\u1EDF 2 c\u1ED5ng, r\u1ED3i ch\u1EA1y ra ngo\xE0i."}},Dn="Qu\xE1i Kh\u1EC9",xh={de:{name:"D\u1EC5",walk:6.8,run:10,climb:3.9,react:.45,lungeP:.25,atk:1.5,vision:22,hear:7,mash:5,aim:.13,flee:10,think:.35},vua:{name:"V\u1EEBa",walk:7.3,run:10.7,climb:4.4,react:.25,lungeP:.5,atk:1.15,vision:30,hear:9,mash:7,aim:.07,flee:14,think:.25},kho:{name:"Kh\xF3",walk:7.8,run:11.4,climb:4.9,react:.1,lungeP:.8,atk:.85,vision:38,hear:11,mash:9,aim:.035,flee:18,think:.18}},Zr={walk:7.4,run:11.2,climb:4.8,climbRun:6},wi={v:15,t:.26,cd:5,safe:.35},Vt={max:2,re:16,stun:1.8,imm:4,life:75,r:1.15},un={ammo:3,cd:1.1,stun:1.8,imm:9,respawn:60,max:3},bh={n:3,r:1.7},il={every:30,show:5},K0=["M\xEDt","\u1ED4i","Na","S\u1EA5u","B\u01B0\u1EDFi","Ch\xF4m","V\u1EA3i","Nh\xE3n","D\u1EEBa","Kh\u1EBF","M\u1EADn","Xo\xE0i","C\xF3c","L\u1EF1u"];var yh=["cocoa","black","honey","ivory","lagoon","cocoa","honey","black","lagoon","ivory","cocoa"],xt=()=>new b,H=xt(),j=xt(),Fe=xt(),hn=xt(),Ge=new st;function Th(i,e,t){let n={src:i,bvh:e.bvh,nav:t,blockers:[],markers:i.markers,climbMax:i.climbMax??1/0,play:i.play||i.bounds.clone().expandByScalar(1.5)};for(let s of i.markers.exit){let r=new b(-s.out.z,0,s.out.x),o=new b(Math.abs(r.x)*s.w/2+Math.abs(s.out.x)*.45,2.4,Math.abs(r.z)*s.w/2+Math.abs(s.out.z)*.45),a=s.p.clone();a.y+=2.4;let l=new J(a.clone().sub(o),a.clone().add(o));n.blockers.push({box:l,on:!0,exit:s})}return al(n),n}function al(i){let e=i.nav;e.blocked.fill(0),e.blockVer=(e.blockVer||0)+1;let t=new J;for(let n of i.blockers)if(n.on){t.copy(n.box).expandByScalar(.35);for(let s=0;s<e.N;s++){let r=e.nodes.x[s],o=e.nodes.z[s],a=e.nodes.y[s];r>=t.min.x&&r<=t.max.x&&o>=t.min.z&&o<=t.max.z&&a>=t.min.y-1&&a<=t.max.y&&(e.blocked[s]=1)}}}function gs(i,e,t,n,s){let r=[];for(let a=0;a<i.N;a++)e[a]&&(!s||s(a))&&r.push(a);for(let a=r.length-1;a>0;a--){let l=Math.random()*(a+1)|0;[r[a],r[l]]=[r[l],r[a]]}let o=[];for(let a of r){if(o.length>=t)break;let l=i.nodes.x[a],c=i.nodes.y[a],u=i.nodes.z[a];o.every(f=>Math.hypot(f.x-l,f.z-u,(f.y-c)*2)>=n)&&o.push(new b(l,c,u))}return o}function Eh(i,e){let t=i.nav,n=i.markers,s=e.mode||"song",r=xh[e.diff||"vua"],o=xh.vua,a=e.humans||null,l=a?e.monsterIdx??-1:-1,c=a?"monkey":e.role==="random"?Math.random()<1/Math.max(2,e.players||10)*2?"monster":"monkey":e.role||"monkey",u={world:i,mode:s,role:c,diff:e.diff||"vua",t:0,left:$r[s].time,releaseT:7,phase:"play",over:null,chars:[],ev:[],peelsOut:[],peelId:0,pickups:[],coins:[],tasks:[],bins:[],exitsOpen:!1,openIdx:[],door:-1,escaped:0,noise:[],reachUnion:new Uint8Array(t.N),reachT:0,player:null};i.blockers.forEach(M=>M.on=!0),al(i);let f=En(e.players||10,4,12);s==="song"&&n.exit.length&&(u.door=Math.random()*n.exit.length|0);let h=(n.monster[0]||n.monkey[0]||new b).clone(),d=vh(u,"monster",a?l>=0:c==="monster",Dn);a&&l>=0&&(d.uid=a[l].uid,d.name=a[l].name,d.skin=a[l].skin||"maw",d.weap=a[l].weap||"saw");let p=a?a.filter((M,E)=>E!==l):null;d.pos.copy(h),d.yaw=Math.atan2(-h.x,-h.z);let g=Ne(t,(n.monkey[0]||new b).clone().setY(.5),8),m=qr(t,g,_t.monkey),_=n.monkey.length>=f-1?n.monkey:n.monkey.concat(gs(t,m,f,2,M=>t.nodes.y[M]<.5)),x=K0.slice().sort(()=>Math.random()-.5),v=0;for(let M=0;M<f-1;M++){let E=p?p[M]:null,w=p?!!E:c==="monkey"&&M===0,P=!w&&e.bots?e.bots[v++]:null,R=vh(u,"monkey",w,E?E.name:w?"B\u1EA1n":P?P.name:x[M]),C=E||e;R.fur=w?C.fur||"cocoa":P?P.fur:yh[(M+(Math.random()*5|0))%yh.length],R.hat=w?C.hat!==!1:Math.random()<.7,R.scarf=w?C.scarf!==!1:Math.random()<.7,E&&(R.uid=E.uid),R.pos.copy(_[M%_.length]),R.pos.x+=M>=_.length?Ve(-1,1):0,R.yaw=Ve(nn)}if(c==="monster"&&(d.name="B\u1EA1n"),a&&l>=0||(d.skin=c==="monster"?e.skin||"maw":kt(["maw","maw","hollow","hollow","black","umber","sulfur","ivory"]),d.weap=c==="monster"?e.weap||"saw":kt(["saw","saw","cleaver","cleaver","talons"])),u.player=a?null:u.chars.find(M=>M.isPlayer),e.allBots)for(let M of u.chars)M.bot=!0;let y=(n.gun.length?n.gun:gs(t,m,un.max,22)).slice(0,un.max);for(let M of y)u.pickups.push({p:M.clone(),on:!0,ammo:un.ammo,t:0,temp:!1});for(let M of gs(t,m,bh.n,26,E=>t.nodes.y[E]<.5&&t.nodes.head[E]>2.4))u.bins.push({p:M.clone(),pulse:0});let S=(i.play.max.x-i.play.min.x)*(i.play.max.z-i.play.min.z),A=En(Math.round(S/95),46,120),T=n.coin.length>=15?n.coin:n.coin.concat(gs(t,m,A-n.coin.length,3.2));for(let M of T)u.coins.push({p:M.clone().setY(M.y+.6),on:!0,t:0});if(s==="thoat"){let M=qr(t,Ne(t,h.clone().setY(.5),8),_t.monster),E=n.task.slice(0,4);E.length<4&&(E=E.concat(gs(t,M,4-E.length,14,w=>m[w])));for(let w of E)u.tasks.push({p:w.clone(),prog:0,done:!1,who:0})}for(let M of u.chars){let E=Ne(t,M.pos.clone().setY(M.pos.y+.5),6);E>=0&&(M.pos.y=Math.max(M.pos.y,t.nodes.y[E]+.02))}return u.D=r,u.ND=o,u.diffFor=M=>M.kind==="monkey"==(c==="monkey")?o:r,u.step=M=>j0(u,M),u.fire=(M,E)=>Nh(u,M,E),u.openExits=()=>{for(let M of u.tasks)M.done=!0,M.prog=1;cl(u,u.door>=0?[u.door]:null)},u.feed=(M,E)=>u.ev.push({t:"feed",text:M,cls:E}),u.feed($r[s].name+": "+$r[s].desc,"sys"),wh(u),u}function vh(i,e,t,n){let s={id:i.chars.length,kind:e,infected:!1,isPlayer:t,bot:!t,name:n,fur:9067059,pos:xt(),vel:xt(),yaw:0,r:e==="monkey"?.38:.48,h:e==="monkey"?.45:1.35,ground:!1,wallN:null,lastN:xt(),climbing:!1,climbCd:0,gait:0,stride:0,landT:0,landV:0,stamina:100,arms:2,health:100,alive:!0,escaped:!1,grabbedBy:null,holding:null,escapeBar:0,mashAcc:0,stunT:0,stunImm:0,emoteT:0,slashT:0,slashCd:0,slashPend:0,ripT:0,wallJumpT:0,dashT:0,dashCd:0,peels:Vt.max,peelRe:0,carry:0,lungeT:0,lungeCd:2,grabCd:0,attackCd:0,roarCd:6,fireCd:0,invulnT:0,gun:null,leapT:0,inp:{x:0,z:0,sprint:!1,jump:!1,fire:!1,grab:!1,lunge:!1,roar:!1,use:!1,mash:0,drop:!1,aim:null,emote:!1,slash:!1,peel:!1},ai:{bad:new Map,unreach:new Map,pBest:1e9,pT:0,pk:-1,t:Ve(.3),path:null,pi:0,mode:"wander",goalP:null,stuckT:0,lastP:xt(),chkT:0,idleT:0,target:null,mem:new Map,grabT:0,atkT:.6,reach:null,reachT:0,fireT:.4,strafe:Ve()<.5?1:-1},st:{alive:0,coins:0,freed:0,catches:0,hits:0,tasks:0}};return i.chars.push(s),s}var yt=(i,e)=>e.set(i.pos.x,i.pos.y+i.r+i.h*.5,i.pos.z),Ci=(i,e)=>e.set(i.pos.x,i.pos.y+i.r*2+i.h*.85,i.pos.z),Ht=(i,e)=>e.set(Math.sin(i.yaw),0,Math.cos(i.yaw)),Pi=i=>i.alive&&i.kind==="monster",We=i=>i.alive&&!i.escaped&&i.kind==="monkey",q=(i,e,t)=>i.ev.push({t:"sfx",n:e,x:t?t.x:null,y:t?t.y:null,z:t?t.z:null});function wh(i){let e=i.world.nav;(!i.reachCache||i.reachCache.ver!==e.blockVer)&&(i.reachCache={ver:e.blockVer,sets:[]});let t=i.reachCache.sets,n=[];for(let s of i.chars){if(!Pi(s))continue;let r=Ne(e,H.copy(s.pos).setY(s.pos.y+.4),4);if(r<0)continue;let o=t.find(a=>a[r]);o||(o=qr(e,r,_t.monster),t.push(o),t.length>6&&t.shift()),s.ai.reach=o,n.includes(o)||n.push(o)}if(n.length===1){i.reachUnion.set(n[0]);return}i.reachUnion.fill(0);for(let s of n)for(let r=0;r<e.N;r++)s[r]&&(i.reachUnion[r]=1)}function j0(i,e){if(i.over){i.t+=e;return}i.t+=e,i.left-=e,i.frame=(i.frame||0)+1,i.thinks=0,i.pathIt=0;for(let t of i.chars)t.prev||(t.prev=xt()),t.prev.copy(t.pos),t.pyaw=t.yaw,t.pgait=t.gait;if(i.mode==="song"&&!i.exitsOpen&&i.door>=0&&i.left<=$r.song.door&&cl(i,[i.door]),i.releaseT>0&&(i.releaseT-=e,i.releaseT<=0&&(i.ev.push({t:"banner",text:Dn.toUpperCase()+" \u0110\xC3 \u0110\u01AF\u1EE2C TH\u1EA2!"}),q(i,"roar",i.chars[0].pos))),i.reachT-=e,i.reachT<=0&&(i.reachT=1,wh(i)),i.bellT==null&&(i.bellT=il.every),i.revealT>0&&(i.revealT-=e),i.bellT-=e,i.bellT<=0){i.bellT=il.every,i.revealT=il.show,q(i,"bell"),i.ev.push({t:"bell"});for(let t of i.chars)t.isPlayer&&t.alive&&!t.escaped&&i.ev.push({t:"banner",to:t.id,text:t.kind==="monster"?"CHU\xD4NG! TH\u1EA4Y KH\u1EC8 XUY\xCAN T\u01AF\u1EDCNG":"CHU\xD4NG! QU\xC1I \u0110ANG TH\u1EA4Y B\u1EA0N"})}g_(i,e);for(let t of i.chars)!t.alive||t.escaped||t.bot&&(t.kind==="monkey"?x_:M_)(i,t,e);for(let t of i.chars)if(!(!t.alive||t.escaped)){t.st.alive+=e;for(let n of["stunT","stunImm","lungeT","lungeCd","grabCd","attackCd","roarCd","fireCd","invulnT","climbCd","leapT","mantleT","emoteT","ripT","slashT","slashCd","wallJumpT","vaultT","dashT","dashCd","flipT","tauntCd","climbBoostT","glideT"])t[n]>0&&(t[n]-=e);t.grabbedBy||(t.kind==="monkey"?n_(i,t,e):i_(i,t,e),t.inp.slash&&t.slashCd<=0&&!t.holding&&t.stunT<=0&&!(t.ripT>0)&&!(t.kind==="monster"&&!t.infected&&i.releaseT>0)&&r_(i,t),t.slashPend>0&&(t.slashPend-=e,t.slashPend<=0&&o_(i,t)),t.inp.fire&&t.gun&&Nh(i,t,t.inp.aim),t.inp.drop&&t.gun&&Jr(i,t),t.inp.emote&&t.ground&&!t.holding&&(t.emoteT=t.emoteT>0?0:3,t.emoteT&&q(i,"emote",t.pos)),t.emoteT>0&&(_e(t.vel.x,t.vel.z)>1.2||!t.ground)&&(t.emoteT=0))}for(let t of i.chars){if(!t.alive||t.escaped||t.grabbedBy)continue;t.climbing||(t.vel.y-=22*e*(t.glideT>0?.35:1)),t.vel.y<-20&&(t.vel.y=-20);let n=Math.min(4,Math.ceil(t.vel.length()*e/(t.r*.7)));if(n>1)for(let s=1;s<n;s++)t.pos.addScaledVector(t.vel,e/n),nl(i.world,t);t.pos.addScaledVector(t.vel,n>1?e/n:e)}e_(i);for(let t of i.chars){if(!t.alive||t.escaped||t.grabbedBy)continue;let n=t.ground,s=t.vel.y;nl(i.world,t),!n&&t.ground&&s<-3&&(t.landT=.22,t.landV=Math.min(1,-s/14),t.kind==="monster"&&s<-7&&q(i,"thud",t.pos)),t.ground&&(t.airCap=0),t.landT>0&&(t.landT-=e),t.stride=(t.stride||0)+_e(t.vel.x,t.vel.z)*e,t.wallN&&t.ground&&!t.climbing&&_e(t.vel.x,t.vel.z)>.3&&gh(i.world,t,t.vel.x,t.vel.z,.6),(i.frame+t.id)%20===0&&_h(i.world,yt(t,H))&&Q0(i,t);let r=i.world.play;(t.pos.y<r.min.y-6||t.pos.x<r.min.x||t.pos.x>r.max.x||t.pos.z<r.min.z||t.pos.z>r.max.z)&&Ah(i,t)}d_(i,e),m_(i,e),l_(i,e);for(let t of i.chars){let n=t.inp;n.jump=n.fire=n.grab=n.lunge=n.roar=n.drop=n.emote=n.slash=n.peel=!1,n.mash=0}__(i)}function Q0(i,e){let t=i.world.nav,n=Ne(t,j.copy(e.pos).setY(e.pos.y+.3),6);if(n<0)return Ah(i,e);e.pos.set(t.nodes.x[n],t.nodes.y[n]+.05,t.nodes.z[n]),e.vel.set(0,0,0),e.climbing=!1}function Ah(i,e){let t=i.world.nav,n=i.world.markers,s=e.kind==="monkey"?kt(n.monkey):n.monster[0]||n.monkey[0],r=Ne(t,H.copy(s).setY(s.y+.4),10);r>=0?e.pos.set(t.nodes.x[r],t.nodes.y[r]+.05,t.nodes.z[r]):e.pos.copy(s),e.vel.set(0,0,0),e.climbing=!1,e.ai.path=null}function e_(i){let e=i.chars;for(let t=0;t<e.length;t++){let n=e[t];if(!(!n.alive||n.escaped||n.grabbedBy))for(let s=t+1;s<e.length;s++){let r=e[s];if(!r.alive||r.escaped||r.grabbedBy||n.holding===r||r.holding===n)continue;let o=r.pos.x-n.pos.x,a=r.pos.z-n.pos.z,l=n.r+r.r;if(Math.abs(o)>l||Math.abs(a)>l)continue;let c=n.pos.y+n.r*2+n.h,u=r.pos.y+r.r*2+r.h;if(n.pos.y>u-.2||r.pos.y>c-.2)continue;let f=Math.hypot(o,a);if(f>=l)continue;let h,d;if(f<1e-4){let v=Ve(nn);h=Math.cos(v),d=Math.sin(v),f=0}else h=o/f,d=a/f;let p=n.kind==="monster"?3:1,g=r.kind==="monster"?3:1,m=l-f,_=g/(p+g),x=p/(p+g);n.pos.x-=h*m*_,n.pos.z-=d*m*_,r.pos.x+=h*m*x,r.pos.z+=d*m*x}}}var t_=new b(0,-1,0);function Rh(i,e,t,n,s){let r=e.pos.x-t.x*(e.r+.22),o=e.pos.z-t.z*(e.r+.22),a=-1;for(let u of[.8,1.3,n]){Ge.origin.set(r,e.pos.y+u+.25,o),Ge.direction.copy(t_);let f=i.world.bvh.raycastFirst(Ge,Ae);if(!f||f.face.normal.y<.7)continue;let h=f.point.y-e.pos.y;if(h<.25||h>Math.min(u+.05,n))continue;Ge.origin.set(r,f.point.y+.05,o),Ge.direction.set(0,1,0);let d=i.world.bvh.raycastFirst(Ge,Ae);if(!(d&&d.distance<1)){a=h;break}}if(a<0)return!1;e.vel.y=Math.sqrt(44*(a+.35));let l=-(e.vel.x*t.x+e.vel.z*t.z),c=Math.max(l,s);return e.vel.x=-t.x*c,e.vel.z=-t.z*c,e.climbing=!1,e.ground=!1,e.mantleT=.3,e.climbCd=.3,e.vaultT=.6,e.vaultX=-t.x,e.vaultZ=-t.z,e.vaultF=c,q(i,"climb",e.pos),!0}function Ch(i){if(!(i.vaultT>0)||i.ground||i.climbing)return;let e=i.vel.x*i.vaultX+i.vel.z*i.vaultZ;e<i.vaultF&&(i.vel.x+=i.vaultX*(i.vaultF-e),i.vel.z+=i.vaultZ*(i.vaultF-e))}var je={walk:5.6,sprint:8.6,accel:18,turnAccel:30,brake:12,airAccel:9,airCap:13,jump:8.8,coyote:.14,buffer:.16,push:1.1};function n_(i,e,t){let n=e.inp,s=n.x,r=n.z,o=_e(s,r),a=Math.min(1,o);o>.001&&(s/=o,r/=o);let l=[.55,.8,1][e.arms];if(e.jumpBuf=Math.max(0,(e.jumpBuf||0)-t),e.coyote=Math.max(0,(e.coyote||0)-t),e.kickCd=Math.max(0,(e.kickCd||0)-t),n.jump&&(e.jumpBuf=je.buffer),e.ground&&(e.coyote=je.coyote),e.stunT>0){if(e.ground){let m=Math.exp(-5*t);e.vel.x*=m,e.vel.z*=m}e.climbing=!1;return}if(e.peels<Vt.max&&(e.peelRe+=t,e.peelRe>=Vt.re&&(e.peelRe=0,e.peels++)),n.peel&&e.peels>0&&!e.climbing&&a_(i,e),n.lunge&&e.dashCd<=0&&!e.climbing){let m=s,_=r;a<.1&&(Ht(e,H),m=H.x,_=H.z),e.dashT=wi.t,e.dashCd=wi.cd,e.invulnT=Math.max(e.invulnT,wi.safe),e.vel.x=m*wi.v,e.vel.z=_*wi.v,e.ground||(e.vel.y=Math.max(e.vel.y,1.5)),e.airCap=wi.v,e.emoteT=0,q(i,"leap",e.pos),i.ev.push({t:"dash",id:e.id})}if(e.dashT>0){e.stamina=Math.min(100,e.stamina+10*t);return}let c=n.sprint&&e.stamina>4&&a>.1;c?e.stamina=Math.max(0,e.stamina-22*t):e.stamina=Math.min(100,e.stamina+(n.sprint?6:16)*t),a>.1&&!(e.isPlayer&&n.face!=null&&(e.gun||n.fp))&&(e.yaw+=Tt(e.yaw,Math.atan2(s,r))*Math.min(1,12*t)),e.isPlayer&&(e.gun||n.fp)&&n.face!=null&&(e.yaw+=Tt(e.yaw,n.face)*Math.min(1,16*t));let u=e.wallN,f=u?-(s*u.x+r*u.z):0;if(Ch(e),u&&e.arms>0&&(e.ground||e.coyote>0||e.vaultT>0)&&!e.climbing&&a>.1&&f>.5&&e.climbCd<=0&&Rh(i,e,u,1.75,4.6))return;let h=e.arms>0&&u&&a>.1&&f>.5&&e.climbCd<=0&&(!e.bot||n.climb)&&e.pos.y<i.world.climbMax,d=e.climbing&&e.isPlayer&&n.kf!=null&&u&&e.arms>0;if(d&&!(n.kf<-.1&&e.ground)&&(h=!0),!h&&e.wallJumpT>0&&e.arms>0&&u&&!e.ground&&e.climbCd<=0&&e.bounceDir&&-(e.bounceDir.x*u.x+e.bounceDir.z*u.z)>.45&&e.pos.y<i.world.climbMax&&(h=!0,e.climbing||(e.autoGrip=!0)),e.climbing&&e.autoGrip&&u&&f>-.5&&(h=!0),h&&!e.climbing){let m=!1;for(let _ of[.3,.75]){Ge.origin.set(e.pos.x,e.pos.y+_,e.pos.z),Ge.direction.set(-u.x,0,-u.z);let x=i.world.bvh.raycastFirst(Ge,Ae);x&&x.distance<e.r+.35&&Math.abs(x.face.normal.y)<.5&&(m=!0)}m&&(e.climbing=!0,e.vel.y=Math.max(e.vel.y,0))}if(e.climbing)if(!u)e.vel.y=e.climbBoostT>0?Math.min(Math.max(e.vel.y,4.8),5.2):Math.max(e.vel.y,4.8),e.climbBoostT=0,e.vel.x=-e.lastN.x*3.4,e.vel.z=-e.lastN.z*3.4,e.climbing=!1,e.climbCd=.25,e.mantleT=.35;else if(e.pos.y>=i.world.climbMax)e.climbing=!1,e.climbCd=1.2,e.vel.set(u.x*2,0,u.z*2);else if(!h&&e.jumpBuf<=0)e.climbing=!1,e.autoGrip=!1;else{e.lastN.copy(u);let m=e.gait||0;e.gait=m+t*(c?2.5:1.9)*((d?Math.abs(n.kf||0)<.1&&Math.abs(n.ks||0)<.1:e.autoGrip&&f<=.5)?.15:1),Math.floor(e.gait*2)!==Math.floor(m*2)&&q(i,"climb",e.pos),f>.5&&(e.autoGrip=!1);let x=(d?Math.abs(n.kf)<.1:e.autoGrip&&f<=.5)?-.25:(c?4.7:3.5)*l*(.82+.18*Math.cos(e.gait*nn*2)),v=-s*u.z+r*u.x;d&&(v=-(n.ks||0),n.kf<-.1&&(x=-3.2)),e.climbBoostT>0&&(x=_s.cub*l);let y=Math.min(1,14*t);if(e.vel.x+=(-u.x*1.2-u.z*v*1.8-e.vel.x)*y,e.vel.z+=(-u.z*1.2+u.x*v*1.8-e.vel.z)*y,e.vel.y+=(x-e.vel.y)*y,e.jumpBuf>0){Ph(i,e,u,n)||Sh(i,e,u,s,r,a);return}return}let p=(c?je.sprint:je.walk)*l,g=_e(e.vel.x,e.vel.z);if(e.ground)if(a>.1){let m=e.gait||0;if(e.gait=m+t*(1.2+g*.36),Math.floor(e.gait*2)!==Math.floor(m*2)&&(q(i,"push",e.pos),g>1.5&&g<p*1.12)){e.vel.x+=s*je.push*a,e.vel.z+=r*je.push*a;let M=_e(e.vel.x,e.vel.z),E=p*1.12;M>E&&(e.vel.x*=E/M,e.vel.z*=E/M)}let _=s*p*a,x=r*p*a,v=_-e.vel.x,y=x-e.vel.z,S=_e(v,y),A=g>.5?(e.vel.x*s+e.vel.z*r)/g:1,T=(A<.3?je.turnAccel:je.accel)*t;g>p*1.02&&A>.7&&(T=4*t),S>T&&(v*=T/S,y*=T/S),e.vel.x+=v,e.vel.z+=y}else{let m=je.brake*t;g<=m?(e.vel.x=0,e.vel.z=0):(e.vel.x-=e.vel.x/g*m,e.vel.z-=e.vel.z/g*m)}else{e.vel.x+=s*je.airAccel*t*a,e.vel.z+=r*je.airAccel*t*a;let m=_e(e.vel.x,e.vel.z),_=Math.max(je.airCap,e.airCap||0);m>_&&(e.vel.x*=_/m,e.vel.z*=_/m),e.jumpBuf>0&&e.coyote<=0&&u&&e.arms>0&&e.kickCd<=0&&(Sh(i,e,u,s,r,a),e.kickCd=.35)}if(e.jumpBuf>0&&e.coyote>0&&e.arms>0){let m=s_(i,e,3.4);if(m){let _=m.pos.x-e.pos.x,x=m.pos.z-e.pos.z,v=Math.hypot(_,x)||1,y=_/v,S=x/v;if((a>.1?s*y+r*S:1)>.35){if(a>.1){y=y*.6+s*.4,S=S*.6+r*.4;let M=Math.hypot(y,S)||1;y/=M,S/=M}let T=Math.max(9.5,_e(e.vel.x,e.vel.z))*[.8,.9,1][e.arms];e.vel.set(y*T,11.6,S*T),e.airCap=T+.3,e.yaw=Math.atan2(y,S),e.ground=!1,e.coyote=0,e.jumpBuf=0,e.flipT=.75,e.leapT=.5,q(i,"leap",e.pos),e.tauntCd<=0&&(e.tauntCd=4,q(i,"emote",e.pos),i.feed(e.name+" l\u1ED9n qua \u0111\u1EA7u "+m.name+", tr\xEAu t\u1EE9c qu\xE1i!","good"));return}}}if(!e.ground&&e.vel.y<0&&e.arms>0)for(let m of i.chars){if(m.kind!=="monster"||!m.alive||m.escaped)continue;let _=m.pos.y+m.r*2+m.h,x=e.pos.x-m.pos.x,v=e.pos.z-m.pos.z;if(e.pos.y<_-.45||e.pos.y>_+.35||_e(x,v)>m.r+e.r+.15)continue;e.pos.y=Math.max(e.pos.y,_),e.vel.y=9.6,e.flipT=.6,e.coyote=0,e.jumpBuf=0;let y=_e(x,v);y>.05&&(e.vel.x+=x/y*3,e.vel.z+=v/y*3,e.airCap=Math.max(e.airCap||0,_e(e.vel.x,e.vel.z))),q(i,"emote",e.pos),e.tauntCd<=0&&(e.tauntCd=4,i.feed(e.name+" nh\u1EA3y l\xEAn \u0111\u1EA7u "+m.name+" r\u1ED3i b\u1EADt \u0111i!","good"));break}if(e.jumpBuf>0&&e.coyote>0){e.vel.y=je.jump,e.vel.x+=s*3*a,e.vel.z+=r*3*a;let m=_e(e.vel.x,e.vel.z);e.airCap=m,e.ground=!1,e.coyote=0,e.jumpBuf=0,q(i,"leap",e.pos),e.leapT=.5}}function i_(i,e,t){let n=e.inp;if(!e.infected&&i.releaseT>0){e.vel.x=e.vel.z=0,e.climbing=!1;return}if(e.stunT>0){let m=Math.exp(-6*t);e.vel.x*=m,e.vel.z*=m,e.climbing=!1;return}if(e.ripT>0){let m=Math.exp(-10*t);e.vel.x*=m,e.vel.z*=m,e.climbing=!1;return}let s=i.diffFor(e),r=n.x,o=n.z,a=_e(r,o),l=Math.min(1,a);a>.001&&(r/=a,o/=a);let c=e.isPlayer?Zr.run:s.run,u=e.isPlayer?Zr.walk:s.walk,f=(n.sprint?c:u)*(e.infected?.94:1)*(e.holding?.7:1)*l,h=e.wallN,d=h?-(r*h.x+o*h.z):0;if(Ch(e),h&&(e.ground||e.vaultT>0)&&!e.climbing&&!e.holding&&e.lungeT<=0&&l>.1&&d>.5&&e.climbCd<=0&&Rh(i,e,h,2,5.2))return;let p=!e.holding&&e.lungeT<=0&&h&&l>.1&&d>.5&&e.climbCd<=0&&(!e.bot||n.climb)&&e.pos.y<i.world.climbMax,g=e.climbing&&e.isPlayer&&n.kf!=null&&h&&!e.holding;if(g&&!(n.kf<-.1&&e.ground)&&(p=!0),!p&&e.isPlayer&&e.wallJumpT>0&&h&&!e.ground&&!e.holding&&e.climbCd<=0&&e.bounceDir&&-(e.bounceDir.x*h.x+e.bounceDir.z*h.z)>.45&&e.pos.y<i.world.climbMax&&(p=!0),p&&!e.climbing){let m=!1;for(let _ of[.35,1.1]){Ge.origin.set(e.pos.x,e.pos.y+_,e.pos.z),Ge.direction.set(-h.x,0,-h.z);let x=i.world.bvh.raycastFirst(Ge,Ae);x&&x.distance<e.r+.4&&Math.abs(x.face.normal.y)<.5&&(m=!0)}m&&(e.climbing=!0,e.vel.y=Math.max(e.vel.y,0),q(i,"scrape",e.pos))}if(e.climbing)if(!h)e.vel.y=e.climbBoostT>0?Math.min(Math.max(e.vel.y,5),5.6):Math.max(e.vel.y,5),e.climbBoostT=0,e.vel.x=-e.lastN.x*3.8,e.vel.z=-e.lastN.z*3.8,e.climbing=!1,e.climbCd=.35,e.mantleT=.4;else if(e.pos.y>=i.world.climbMax||e.holding)e.climbing=!1,e.climbCd=1.2,e.vel.set(h.x*2,0,h.z*2);else if(!p&&!n.jump)e.climbing=!1,e.climbCd=.2;else{e.lastN.copy(h);let m=g&&Math.abs(n.kf)<.1&&Math.abs(n.ks||0)<.1,_=e.gait||0;e.gait=_+t*(n.sprint?2.6:2)*(m?.15:1),Math.floor(e.gait*2)!==Math.floor(_*2)&&q(i,"claw",e.pos);let v=(e.isPlayer?n.sprint?Zr.climbRun:Zr.climb:s.climb*(n.sprint?1.2:1))*(e.infected?.9:1)*(.85+.15*Math.cos(e.gait*nn*2)),y=-r*h.z+o*h.x;g&&(y=-(n.ks||0),n.kf<-.1?v=-3.6:Math.abs(n.kf)<.1&&(v=-.25)),e.climbBoostT>0&&(v=_s.mon);let S=Math.min(1,12*t);e.vel.x+=(-h.x*1.2-h.z*y*1.6-e.vel.x)*S,e.vel.z+=(-h.z*1.2+h.x*y*1.6-e.vel.z)*S,e.vel.y+=(v-e.vel.y)*S,n.jump&&!Ph(i,e,h,n)&&(e.vel.set(h.x*5.5+r*1.5,6.4,h.z*5.5+o*1.5),e.climbing=!1,e.climbCd=.5,q(i,"leap",e.pos)),e.yaw+=Tt(e.yaw,Math.atan2(-h.x,-h.z))*Math.min(1,10*t),n.roar&&e.roarCd<=0&&Mh(i,e);return}if(!(e.lungeT>0))if(e.ground){let m=Math.min(1,6.5*t);if(e.vel.x+=(r*f-e.vel.x)*m,e.vel.z+=(o*f-e.vel.z)*m,l>.1){let _=e.gait||0;e.gait=_+t*(1+_e(e.vel.x,e.vel.z)*.3),Math.floor(e.gait*2)!==Math.floor(_*2)&&q(i,"step",e.pos)}}else{e.vel.x+=r*6*t,e.vel.z+=o*6*t;let m=_e(e.vel.x,e.vel.z),_=Math.max(c,e.airCap||0);m>_&&(e.vel.x*=_/m,e.vel.z*=_/m)}if(e.isPlayer&&n.face!=null?e.yaw+=Tt(e.yaw,n.face)*Math.min(1,14*t):l>.1&&e.lungeT<=0&&(e.yaw+=Tt(e.yaw,Math.atan2(r,o))*Math.min(1,8*t)),n.jump&&e.ground){e.vel.y=9,e.ground=!1;let m=l>.1?4.2:0;e.vel.x+=r*m,e.vel.z+=o*m,e.airCap=_e(e.vel.x,e.vel.z)+.5,q(i,"leap",e.pos)}n.lunge&&e.lungeCd<=0&&e.ground&&!e.holding&&(Ht(e,H),e.lungeT=.38,e.lungeCd=5,e.vel.x=H.x*15,e.vel.z=H.z*15,e.vel.y=2.4,q(i,"lunge",e.pos)),e.holding?n.grab&&u_(i,e):(n.grab&&e.grabCd<=0||e.lungeT>0)&&c_(i,e,!n.grab),n.roar&&e.roarCd<=0&&Mh(i,e)}var _s={cub:8.6,mon:9.4,t:.34};function Ph(i,e,t,n){if(!e.isPlayer||n.lookYaw==null)return!1;let s=Math.sin(n.lookYaw),r=Math.cos(n.lookYaw),o=s*t.x+r*t.z,a=e.kind==="monster";if(o<-.35)return e.pos.y>=i.world.climbMax-.5?!1:(e.climbBoostT=_s.t,e.climbing=!0,e.jumpBuf=0,e.vel.y=a?_s.mon:_s.cub*[.7,.85,1][e.arms],e.gait=(e.gait||0)+.25,e.boostN=(e.boostN||0)+1,q(i,a?"claw":"climb",e.pos),e.leapT=.3,!0);o<.3&&(s+=t.x*(.3-o),r+=t.z*(.3-o));let l=Math.hypot(s,r)||1;s/=l,r/=l;let c=En(n.lookP||0,-.6,.9),u=(a?23:21*[.7,.85,1][e.arms])*(1-Math.max(0,c)*.3),f=En(6.2+Math.sin(c)*8,3.4,12);return e.vel.set(s*u,f,r*u),e.airCap=u+.3,e.glideT=.18,e.climbing=!1,e.autoGrip=!1,e.climbCd=.22,e.jumpBuf=0,e.wallJumpT=1.8,e.ground=!1,e.climbBoostT=0,e.yaw=Math.atan2(s,r),e.bounceDir={x:s,z:r},q(i,"leap",e.pos),e.leapT=.5,!0}function s_(i,e,t){let n=null,s=t;for(let r of i.chars){if(r===e||r.kind!=="monster"||!r.alive||r.escaped||Math.abs(r.pos.y-e.pos.y)>1.3)continue;let o=_e(r.pos.x-e.pos.x,r.pos.z-e.pos.z);o<s&&(s=o,n=r)}return n}function Sh(i,e,t,n,s,r){let o=t.x,a=t.z;if(r>.1){let u=n*-t.z+s*t.x,f=n*t.x+s*t.z;o=t.x*(.75+Math.max(0,f)*.25)+-t.z*u*.95,a=t.z*(.75+Math.max(0,f)*.25)+t.x*u*.95}let l=Math.hypot(o,a)||1,c=13*[.7,.85,1][e.arms];e.vel.set(o/l*c,8.4,a/l*c),e.airCap=c+.3,e.climbing=!1,e.autoGrip=!1,e.climbCd=.28,e.jumpBuf=0,e.wallJumpT=1.4,e.ground=!1,e.yaw=Math.atan2(o,a),e.bounceDir={x:o/l,z:a/l},q(i,"leap",e.pos),e.leapT=.5}function r_(i,e){let t=e.kind==="monster";e.slashT=t?.5:.32,e.slashCd=t?1.25:.55,t&&(e.slashPend=.16);let n=t&&(e.weap==="saw"||e.weap==="cleaver");q(i,n?"slash":"swipe",e.pos),i.ev.push({t:"swing",id:e.id})}function o_(i,e){if(!e.alive||e.kind!=="monster"||e.stunT>0)return;yt(e,H),Ht(e,j);let t=null,n=1e9;for(let r of i.chars){if(!We(r)||r.grabbedBy||r.invulnT>0)continue;yt(r,Fe);let o=Fe.x-H.x,a=Fe.z-H.z,l=Fe.y-H.y,c=Math.hypot(o,a);c>e.r+r.r+1.45||l>2.2||l<-1.7||c>.8&&(o*j.x+a*j.z)/c<.4||At(i.world,Ci(e,hn),Fe)&&c<n&&(n=c,t=r)}if(!t)return;let s=t;if(e.st.catches++,s.gun&&Jr(i,s),i.mode==="nhiem"){e.holding=s,s.grabbedBy=e,Ih(i,s,e);return}s.alive=!1,s.carry=0,e.ripT=.35,q(i,"hitcub",s.pos),q(i,"split",s.pos),i.ev.push({t:"shred",id:s.id,by:e.id,p:s.pos.clone(),dir:j.clone()}),i.feed(e.name+" ch\xE9m n\xE1t "+s.name+"!","bad"),s.isPlayer&&i.ev.push({t:"banner",to:s.id,text:"B\u1EA0N \u0110\xC3 B\u1ECA CH\xC9M N\xC1T"}),i.ev.push({t:"caught",id:s.id})}function a_(i,e){Ht(e,H);let t=xt().set(e.pos.x-H.x*(e.r+.35),e.pos.y+.05,e.pos.z-H.z*(e.r+.35));cn(i.world,yt(e,j),Fe.set(-H.x,0,-H.z),e.r+.4)<e.r+.35&&t.set(e.pos.x,e.pos.y+.05,e.pos.z),j.set(t.x,t.y+.4,t.z);let n=cn(i.world,j,Fe.set(0,-1,0),12);n<12&&(t.y=j.y-n+.02),e.peels--,e.peelRe=e.peels<Vt.max?e.peelRe:0;let s={id:i.peelId++,p:t,by:e.id,life:Vt.life,arm:.12};if(i.peelsOut.push(s),i.ev.push({t:"peel",id:s.id,p:t.clone()}),q(i,"emote",e.pos),i.peelsOut.length>24){let r=i.peelsOut.shift();i.ev.push({t:"peelGone",id:r.id})}}function l_(i,e){if(i.peelsOut.length){for(let t of i.peelsOut)if(t.life-=e,t.arm>0&&(t.arm-=e),!(t.life<=0||t.used||t.arm>0))for(let n of i.chars){if(!Pi(n)||n.holding||n.stunImm>0||!n.alive)continue;let s=n.pos.x-t.p.x,r=n.pos.z-t.p.z,o=n.pos.y-t.p.y;if(s*s+r*r>Vt.r*Vt.r||o>.7||o<-.5)continue;t.used=!0,n.stunT=Math.max(n.stunT,Vt.stun),n.stunImm=Vt.imm,n.climbing=!1,n.lungeT=0;let a=_e(n.vel.x,n.vel.z)||1;n.vel.set(n.vel.x/a*4,3.2,n.vel.z/a*4),q(i,"thud",n.pos),i.ev.push({t:"slip",id:n.id,p:t.p.clone()});let l=i.chars[t.by];l&&(l.st.slips=(l.st.slips||0)+1),i.feed(n.name+" gi\u1EABm v\u1ECF chu\u1ED1i"+(l?" c\u1EE7a "+l.name:"")+", tr\u01B0\u1EE3t ng\xE3!","good");break}i.peelsOut=i.peelsOut.filter(t=>{let n=t.life>0&&!t.used;return n||i.ev.push({t:"peelGone",id:t.id}),n})}}function c_(i,e,t){yt(e,H),Ht(e,j);let n=null,s=1e9;for(let r of i.chars){if(!We(r)||r.grabbedBy||r.invulnT>0||r.flipT>0&&r.pos.y>e.pos.y+1.1)continue;yt(r,Fe);let o=Fe.x-H.x,a=Fe.z-H.z,l=Fe.y-H.y,c=Math.hypot(o,a),u=t?e.r+r.r+.45:1.55+e.r;c>u||l>2.5||l<-1.6||c>.9&&(o*j.x+a*j.z)/c<.35||At(i.world,Ci(e,hn),Fe)&&c<s&&(s=c,n=r)}if(t||(e.grabCd=n?.9:.55),!n){t||q(i,"swipe",e.pos);return}e.holding=n,n.grabbedBy=e,n.health=100,n.escapeBar=0,n.climbing=!1,n.mashAcc=0,e.lungeT=0,e.vel.x*=.2,e.vel.z*=.2,e.attackCd=e.isPlayer?.3:i.diffFor(e).atk*Ve(.9,1.2),e.climbing=!1,n.gun&&Jr(i,n),q(i,"grab",n.pos),i.feed(e.name+" t\xF3m \u0111\u01B0\u1EE3c "+n.name+"!","bad"),n.isPlayer&&i.ev.push({t:"banner",to:n.id,text:"B\u1ECA T\xD3M R\u1ED2I, KH\xD4NG THO\xC1T \u0110\u01AF\u1EE2C N\u1EEEA!"})}function u_(i,e){if(e.attackCd>0)return;let t=e.holding;e.attackCd=1.2,t.health=0,i.ev.push({t:"hit",id:t.id}),Ih(i,t,e)}function h_(i,e,t){let n=e.grabbedBy;if(!n)return;n.holding=null,e.grabbedBy=null,Ht(n,H);let s=n.r+e.r+.2,r=cn(i.world,yt(n,j),H,s+e.r),o=Math.max(0,Math.min(s,r-e.r-.05));e.pos.set(n.pos.x+H.x*o,n.pos.y+.3,n.pos.z+H.z*o),e.vel.set(H.x*5,4.5,H.z*5),e.invulnT=t?2.4:1.6,t&&(e.arms=Math.max(0,e.arms-1),e.st.freed++,n.stunT=Math.max(n.stunT,1.1),q(i,"free",e.pos),i.feed(e.name+" tho\xE1t \u0111\u01B0\u1EE3c! "+(e.arms===1?"M\u1EA5t tay tr\xE1i!":"M\u1EA5t c\u1EA3 hai tay!"),"good"),i.ev.push({t:"armlost",id:e.id}),e.isPlayer&&i.ev.push({t:"banner",to:e.id,text:e.arms===1?"THO\xC1T! M\u1EA4T TAY TR\xC1I":"THO\xC1T! H\u1EBET TAY R\u1ED2I"}))}function f_(i,e,t){yt(e,j);let n=-1,s=0,r=0;for(let l=0;l<8;l++){let c=l*Math.PI/4+e.yaw;H.set(Math.sin(c),0,Math.cos(c));let u=Math.min(cn(i.world,j,H,3),cn(i.world,hn.set(e.pos.x,e.pos.y+.25,e.pos.z),H,3));if(u>n&&(n=u,s=H.x,r=H.z),u>=2.5)break}let o=e.r+t.r+.25,a=Math.max(0,Math.min(o,n-t.r-.1));t.pos.set(e.pos.x+s*a,e.pos.y+.2,e.pos.z+r*a)}function Ih(i,e,t){t.holding=null,e.grabbedBy=null,t.st.catches++,e.carry&&(e.isPlayer&&i.ev.push({t:"feed",to:e.id,text:"M\u1EA5t "+e.carry+" chu\u1ED1i \u0111ang mang v\xEC ch\u01B0a k\u1ECBp c\u1EA5t v\xE0o th\xF9ng.",cls:"bad"}),e.carry=0),e.gun&&Jr(i,e),i.mode==="nhiem"?(e.kind="monster",e.infected=!0,e.r=.42,e.h=.75,e.health=100,e.climbing=!1,e.stamina=100,e.arms=2,f_(i,t,e),e.vel.set(0,3,0),e.invulnT=0,e.stunT=1.5,e.lungeCd=3,e.roarCd=10,e.ai.path=null,e.ai.mode="patrol",e.ai.t=0,i.feed(t.name+" c\u1EAFn "+e.name+", "+e.name+" b\u1ECB nhi\u1EC5m v\xE0 th\xE0nh qu\xE1i!","bad"),q(i,"infect",e.pos),q(i,"bite",e.pos),e.isPlayer&&i.ev.push({t:"banner",to:e.id,text:"B\u1EA0N B\u1ECA NHI\u1EC4M! GI\u1EDC \u0110I B\u1EAET KH\u1EC8"}),i.ev.push({t:"gore",id:e.id,by:t.id})):(e.alive=!1,t.ripT=1.1,q(i,"rip",e.pos),Ht(t,H),i.ev.push({t:"kill",id:e.id,by:t.id,p:e.pos.clone(),right:new b(H.z,0,-H.x)}),i.feed(t.name+" \u0111\xE3 x\xE9 x\xE1c "+e.name+"!","bad"),e.isPlayer&&i.ev.push({t:"banner",to:e.id,text:"B\u1EA0N \u0110\xC3 B\u1ECA X\xC9 X\xC1C"})),i.ev.push({t:"caught",id:e.id})}function Mh(i,e){e.roarCd=e.isPlayer?12:14,q(i,"roar",e.pos),i.ev.push({t:"roar",id:e.id}),Ci(e,H);let t=0;for(let n of i.chars){if(!We(n)||n.grabbedBy)continue;yt(n,j);let s=H.distanceTo(j);if(s>8||!At(i.world,H,j))continue;let r=n.climbing||n.pos.y-e.pos.y>1.1,o=n.pos.x-e.pos.x,a=n.pos.z-e.pos.z,l=Math.hypot(o,a)||1;r?(n.climbing=!1,n.climbCd=1.5,n.stunT=.9,n.vel.set(-o/l*3.5,2.5,-a/l*3.5),t++):s<5&&(n.stunT=.5,n.vel.x+=o/l*3,n.vel.z+=a/l*3,t++)}t&&i.feed(e.name+" g\u1EA7m l\xEAn, kh\u1EC9 tr\xEAn cao r\u01A1i xu\u1ED1ng!","bad")}function Nh(i,e,t){if(!e.gun||e.fireCd>0||e.grabbedBy||e.kind!=="monkey")return;e.fireCd=un.cd;let n=H.set(e.pos.x,e.pos.y+e.r+e.h+.15,e.pos.z);Ht(e,j),n.addScaledVector(j,.35);let s=(t?Fe.copy(t):Fe.copy(j)).normalize(),r=cn(i.world,n,s,45);Ge.origin.copy(n),Ge.direction.copy(s);let o=null,a=r;for(let c of i.chars){if(!Pi(c))continue;hn.set(c.pos.x,c.pos.y+c.r,c.pos.z);let u=new b(c.pos.x,c.pos.y+c.r+c.h,c.pos.z),f=new b;if(Ge.distanceSqToSegment(hn,u,f)<(c.r+.18)**2){let d=f.distanceTo(n);d<a&&(a=d,o=c)}}let l=n.clone().addScaledVector(s,a);i.ev.push({t:"shot",a:n.clone(),b:l,hit:!!o}),q(i,"shoot",e.pos),i.noise.push({p:e.pos.clone(),t:i.t}),e.gun.ammo--,o&&(e.st.hits++,o.stunImm>0||o.holding?(q(i,"hit",o.pos),e.isPlayer&&i.ev.push({t:"banner",to:e.id,text:o.holding?"QU\xC1I \u0110ANG C\u1EA6M KH\u1EC8, B\u1EAEN KH\xD4NG \u0102N THUA":"QU\xC1I C\xD2N \u0110ANG L\u1EF2 \u0110\xD2N"})):(o.stunT=un.stun,o.stunImm=un.imm,i.feed(e.name+" b\u1EAFn tr\xFAng "+o.name+", qu\xE1i kh\u1EF1ng l\u1EA1i!","good"),q(i,"stun",o.pos),i.ev.push({t:"stun",id:o.id}),o.lungeT=0,o.climbing=!1)),e.gun.ammo<=0&&(e.gun=null,q(i,"break",e.pos),e.isPlayer&&i.ev.push({t:"banner",to:e.id,text:"S\xDANG H\u1EBET \u0110\u1EA0N, G\xC3Y R\u1ED2I"}))}function Jr(i,e){e.gun&&(i.pickups.push({p:e.pos.clone(),on:!0,ammo:e.gun.ammo,t:0,temp:!0}),e.gun=null)}function d_(i,e){for(let t of i.chars){let n=t.grabbedBy;if(n){if(!n.alive||n.kind!=="monster"){h_(i,t,!1);continue}p_(i,n,j),t.pos.set(j.x,j.y-(n.infected?.75:.6),j.z),t.vel.set(0,0,0),t.yaw=n.yaw+Math.PI,t.escapeBar=0}}}var Ai={sh:1.63,side:.31,reach:1.08,lift:.35,out:.5},sl=new b,rl=new b;function p_(i,e,t){let n=e.infected?.62:1,s=Math.cos(e.yaw),r=Math.sin(e.yaw);rl.set(e.pos.x+s*Ai.side*n,e.pos.y+Ai.sh*n,e.pos.z-r*Ai.side*n);let o=e.inp||{},a=e.isPlayer&&o.lookYaw!=null?o.lookYaw:e.yaw;a=e.yaw+En(Tt(e.yaw,a),-.9,.9)+Ai.out;let l=En((e.isPlayer&&o.lookP!=null?o.lookP:0)+Ai.lift,-.35,1.15);sl.set(Math.sin(a)*Math.cos(l),Math.sin(l),Math.cos(a)*Math.cos(l));let c=Ai.reach*n,u=cn(i.world,rl,sl,c+.4);return u<c+.4&&(c=Math.max(.35*n,u-.4)),t.copy(rl).addScaledVector(sl,c)}function m_(i,e){let t=i.chars;for(let n of i.pickups){if(!n.on){n.temp||(n.t-=e,n.t<=0&&(n.on=!0,n.ammo=un.ammo));continue}for(let s of t)if(!(!We(s)||s.grabbedBy||s.gun)&&(s.inp.use||s.bot)&&Math.hypot(s.pos.x-n.p.x,s.pos.z-n.p.z)<1.5&&Math.abs(s.pos.y-n.p.y)<1.3){s.gun={ammo:n.ammo},n.on=!1,n.t=un.respawn,q(i,"pick",s.pos),s.isPlayer&&i.ev.push({t:"banner",to:s.id,text:"NH\u1EB6T S\xDANG CAO SU ("+n.ammo+" VI\xCAN)"});break}}i.pickups=i.pickups.filter(n=>n.on||!n.temp);for(let n of i.coins){if(!n.on){n.t-=e,n.t<=0&&(n.on=!0);continue}for(let s of t){if(!We(s)||s.grabbedBy)continue;let r=s.pos.x-n.p.x,o=s.pos.z-n.p.z,a=s.pos.y+.5-n.p.y;if(r*r+o*o<1.1&&Math.abs(a)<1.2){n.on=!1,n.t=30,s.carry++,s.isPlayer&&i.ev.push({t:"sfx",n:"coin",to:s.id,x:null,y:null,z:null});break}}}for(let n of i.bins){n.pulse>0&&(n.pulse-=e);for(let s of t)!We(s)||s.grabbedBy||!s.carry||Math.hypot(s.pos.x-n.p.x,s.pos.z-n.p.z)<bh.r&&Math.abs(s.pos.y-n.p.y)<1.4&&(s.st.coins+=s.carry,s.isPlayer&&(q(i,"bank",n.p),i.ev.push({t:"banner",to:s.id,text:"\u0110\xC3 C\u1EA4T "+s.carry+" CHU\u1ED0I V\xC0O TH\xD9NG"})),s.carry=0,n.pulse=.6)}if(i.mode==="thoat"){for(let n of i.tasks)if(!n.done){n.who=0;for(let s of t)!We(s)||s.grabbedBy||!s.inp.use||Math.hypot(s.pos.x-n.p.x,s.pos.z-n.p.z)<1.9&&Math.abs(s.pos.y-n.p.y)<1.5&&(n.prog+=e/9,n.who++,s.st.tasks+=e);if(n.who&&Math.random()<e*3&&q(i,"work",n.p),n.prog>=1){n.done=!0,n.prog=1,q(i,"task",n.p);let s=i.tasks.filter(r=>!r.done).length;i.feed("S\u1EEDa xong m\u1ED9t tr\u1EA1m \u0111i\u1EC7n. C\xF2n "+s+" tr\u1EA1m.","good"),s||cl(i)}}}if(i.exitsOpen){for(let n of t)if(!(!We(n)||n.grabbedBy))for(let s of ll(i)){let r=s.p.x+s.out.x*2.4,o=s.p.z+s.out.z*2.4;if(Math.hypot(n.pos.x-r,n.pos.z-o)<2.1&&Math.abs(n.pos.y-s.p.y)<2){n.escaped=!0,i.escaped++,n.st.coins+=n.carry,n.carry=0,q(i,"escape",n.pos),i.feed(n.name+" \u0111\xE3 ch\u1EA1y tho\xE1t ra ngo\xE0i!","good"),n.isPlayer&&i.ev.push({t:"banner",to:n.id,text:"B\u1EA0N \u0110\xC3 THO\xC1T!"});break}}}i.noise=i.noise.filter(n=>i.t-n.t<6)}function ll(i){let e=i.world.markers.exit;return i.openIdx.length?i.openIdx.map(t=>e[t]):e}function cl(i,e){i.exitsOpen=!0;let t=i.world.markers.exit;i.openIdx=e||t.map((n,s)=>s),i.world.blockers.forEach((n,s)=>{i.openIdx.includes(t.indexOf(n.exit))&&(n.on=!1)}),al(i.world),i.ev.push({t:"banner",text:i.openIdx.length>1?"C\u1ED4NG \u0110\xC3 M\u1EDE! CH\u1EA0Y RA NGO\xC0I!":"C\u1EECA THO\xC1T \u0110\xC3 M\u1EDE! CH\u1EA0Y RA C\u1EECA!"}),i.ev.push({t:"gates",idx:i.openIdx.slice()}),q(i,"gate"),i.feed(i.openIdx.length>1?"Hai c\u1ED5ng \u0111\xE3 m\u1EDF.":"C\u1EEDa tho\xE1t \u0111\xE3 m\u1EDF. Theo m\u0169i t\xEAn xanh \u0111\u1EC3 ch\u1EA1y ra.","good")}var Ri={warn:15,end:25};function g_(i,e){if(i.mode!=="song"||i.releaseT>0)return;let t=i.chars.find(s=>s.kind==="monster"&&!s.infected&&s.alive);if(!t||!t.isPlayer)return;if(i.idleP||(i.idleP=t.pos.clone()),t.pos.distanceTo(i.idleP)>2.5||t.holding||t.lungeT>0){i.idleP.copy(t.pos),i.idleT>Ri.warn&&i.ev.push({t:"idle",s:-1}),i.idleT=0;return}let n=i.idleT||0;i.idleT=n+e,i.idleT>Ri.warn&&Math.ceil(Ri.end-i.idleT)!==Math.ceil(Ri.end-n)&&i.ev.push({t:"idle",s:Math.ceil(Ri.end-i.idleT)})}function __(i){let e=i.chars.filter(We),t=null,n="";i.idleT>Ri.end&&e.length&&(t="monkey",n="Qu\xE1i \u0111\u1EE9ng y\xEAn qu\xE1 l\xE2u n\xEAn ng\u1EE7 g\u1EADt"),e.length?!t&&i.left<=0&&(i.mode==="thoat"?(t=i.escaped>0?"monkey":"monster",n=i.escaped>0?"H\u1EBFt gi\u1EDD, "+i.escaped+" kh\u1EC9 \u0111\xE3 tho\xE1t":"H\u1EBFt gi\u1EDD m\xE0 ch\u01B0a con kh\u1EC9 n\xE0o tho\xE1t \u0111\u01B0\u1EE3c"):(t="monkey",n="H\u1EBFt gi\u1EDD, c\xF2n "+e.length+" kh\u1EC9 s\u1ED1ng s\xF3t"+(i.escaped?", "+i.escaped+" kh\u1EC9 \u0111\xE3 tho\xE1t":""))):i.escaped>0?(t="monkey",n=i.escaped+" kh\u1EC9 \u0111\xE3 tho\xE1t ra ngo\xE0i"):(t="monster",n="T\u1EA5t c\u1EA3 kh\u1EC9 \u0111\xE3 b\u1ECB b\u1EAFt"),t&&(i.over={win:t,why:n,at:i.t},i.ev.push({t:"over",win:t,why:n}))}function Ln(i,e,t,n){let s=i.world.nav,r=Ne(s,H.copy(e.pos).setY(e.pos.y+.4),4),o=n==="exit";if(r<0||t<0||!o&&(e.ai.bad.get(t)||0)>i.t)return e.ai.path=null,!1;if(i.pathIt>7e3)return!0;if(o){if(i.farStep===i.t)return e.ai.path=null,!1;i.farStep=i.t}let a=e.kind==="monster"?_t.monster:e.arms>0?_t.monkey:_t.monkeyNoArm,l=dh(s,r,t,a,o?6e4:14e3,o?1.9:1);return i.pathIt+=s.lastIters,!l&&!o&&e.ai.bad.set(t,i.t+4),e.ai.path=l,e.ai.pi=0,e.ai.mode=n,e.ai.goal=t,e.ai.stuckT=0,e.ai.lastP.copy(e.pos),e.ai.chkT=0,e.ai.pk=-1,!!l}function Lh(i,e,t,n){let s=e.inp,r=e.ai,o=i.world.nav,a=o.nodes;if(!r.path)return!1;let l=r.path[r.pi];for(;;){let _=a.x[l]-e.pos.x,x=a.z[l]-e.pos.z,v=a.y[l]-e.pos.y,y=Math.hypot(_,x);if(y<.55&&v<.7&&v>-1.5||y<1&&r.pi<r.path.length-1&&Math.abs(v)<.5&&e.ground){if(r.pi++,r.pi>=r.path.length)return r.path=null,!1;l=r.path[r.pi];continue}break}let c=l;for(let _=r.pi+1;_<Math.min(r.path.length,r.pi+4);_++){let x=r.path[_];if(Math.abs(a.y[x]-a.y[l])>.4)break;c=x}let u=a.x[c]-e.pos.x,f=a.z[c]-e.pos.z,h=Math.hypot(u,f)||1;u/=h,f/=h;let d=0,p=0;for(let _ of i.chars){if(_===e||!_.alive||_.escaped||_.grabbedBy||e.kind==="monster"&&_.kind==="monkey"||e.kind==="monkey"&&_.kind==="monster")continue;let x=e.pos.x-_.pos.x,v=e.pos.z-_.pos.z,y=Math.hypot(x,v),S=e.r+_.r+.6;if(y<S&&y>.001&&Math.abs(e.pos.y-_.pos.y)<1.5){let A=(S-y)/S;d+=x/y*A,p+=v/y*A}}s.x=u+d*1.4,s.z=f+p*1.4;let g=Math.hypot(s.x,s.z)||1;s.x/=g,s.z/=g,s.sprint=n,s.climb=a.y[l]-e.pos.y>.45,s.climb&&e.wallN&&Math.hypot(a.x[l]-e.pos.x,a.z[l]-e.pos.z)<1.2&&(s.x=-e.wallN.x,s.z=-e.wallN.z);let m=Math.hypot(a.x[l]-e.pos.x,a.z[l]-e.pos.z)+Math.abs(a.y[l]-e.pos.y)*.7;if(r.pk!==l||m<r.pBest-.3?(r.pk!==l&&(r.pk=l),r.pBest=m,r.pT=0):r.pT+=t,r.pT>1.1&&e.ground&&!e.climbing&&r.pT%1<t*1.5&&(s.jump=!0),r.pT>3.2&&(r.bad.set(r.goal,i.t+25),r.path=null,r.t=0,r.pT=0,r.pk=-1,e.climbing=!1,e.climbCd=.6,r.fails=(r.fails||0)+1,r.fails>=3)){r.fails=0;let _=Ne(o,H.copy(e.pos).setY(e.pos.y+.4),3);_>=0&&(e.pos.set(a.x[_],a.y[_]+.05,a.z[_]),e.vel.set(0,0,0))}return r.pT===0&&m<.6&&(r.fails=0),!0}function x_(i,e,t){let n=e.inp,s=e.ai,r=i.diffFor(e);if(n.use=!1,n.x=n.z=0,n.sprint=!1,e.grabbedBy)return;if(s.t-=t,s.t<=0&&i.thinks<2&&(i.thinks++,s.t=r.think*Ve(.8,1.2),v_(i,e,r)),s.mode==="shoot"&&s.target){let l=s.target;yt(l,H);let c=H.x-e.pos.x,u=H.z-e.pos.z;e.yaw+=Tt(e.yaw,Math.atan2(c,u))*Math.min(1,10*t);let f=Math.hypot(c,u);if(f<6&&(n.x=-c/f+-u/f*.4*s.strafe,n.z=-u/f+c/f*.4*s.strafe),s.fireT-=t,s.fireT<=0&&Math.abs(Tt(e.yaw,Math.atan2(c,u)))<.3&&e.gun){s.fireT=Ve(1.2,1.8);let h=j.set(e.pos.x,e.pos.y+e.r+e.h+.15,e.pos.z),d=Fe.subVectors(H,h).normalize(),p=r.aim;d.x+=Ve(-p,p),d.y+=Ve(-p,p)*.6,d.z+=Ve(-p,p),n.fire=!0,n.aim=d.normalize().clone()}return}let o=s.mode==="flee"||s.mode==="exit"||s.mode==="gun"&&e.stamina>60,a=Lh(i,e,t,o&&e.stamina>8);if(e.ground&&!e.climbing&&(e.dashCd<=0||e.peels>0)){let l=null,c=1e9;for(let u of i.chars){if(!Pi(u)||u.stunT>0)continue;let f=_e(u.pos.x-e.pos.x,u.pos.z-e.pos.z);f<c&&Math.abs(u.pos.y-e.pos.y)<1.5&&(c=f,l=u)}if(l){let u=l.pos.x-e.pos.x,f=l.pos.z-e.pos.z,h=_e(n.x,n.z)||1,d=(u*n.x+f*n.z)/(h*(c||1))<-.3;c<3.2&&e.dashCd<=0&&Math.random()<t*(3-r.react*4)?((h<.1||!d)&&(n.x=-f,n.z=u,Math.random()<.5&&(n.x=-n.x,n.z=-n.z)),n.lunge=!0):c>2.2&&c<6&&d&&e.peels>0&&l.stunImm<=0&&Math.random()<t*2.5&&(n.peel=!0)}}if(!a)if(s.mode==="task"&&s.task&&!s.task.done){let l=s.task,c=Math.hypot(e.pos.x-l.p.x,e.pos.z-l.p.z);c<1.7?(n.use=!0,e.yaw+=Tt(e.yaw,Math.atan2(l.p.x-e.pos.x,l.p.z-e.pos.z))*.2):(n.x=(l.p.x-e.pos.x)/c,n.z=(l.p.z-e.pos.z)/c)}else s.mode!=="idle"?(s.mode="idle",s.idleT=Ve(1,4)):e.ground&&e.emoteT<=0&&Math.random()<t*.06&&(n.emote=!0);s.mode==="gun"&&(n.use=!0)}function y_(i,e,t){let n=null,s=1e9,r=!1;Ci(e,H);for(let o of i.chars){if(!Pi(o)||!o.infected&&i.releaseT>1.5)continue;let a=o.pos.distanceTo(e.pos);if(a<s){let l=a<t.flee+6&&At(i.world,H,Ci(o,j));(a<6||l)&&(s=a,n=o,r=l)}}return{th:n,td:s,vis:r}}function v_(i,e,t){let n=e.ai,s=i.world.nav,r=s.nodes,{th:o,td:a,vis:l}=y_(i,e,t),c=Ne(s,H.copy(e.pos).setY(e.pos.y+.4),4);if(e.gun&&o&&l&&a<9&&o.stunT<=0&&o.stunImm<=0&&!o.holding&&a<7.5&&o.lungeT<=0){n.mode="shoot",n.target=o,n.path=null;return}n.mode==="shoot"&&(n.mode="idle");let u=c>=0&&!i.reachUnion[c]&&r.y[c]>1;if(o&&o.stunT<=0&&(a<5.5||l&&a<t.flee)&&!(u&&a>4&&o.roarCd>2)){(n.mode!=="flee"||!n.path||(n.fleeT=(n.fleeT||0)+1)>3)&&(n.fleeT=0,S_(i,e,o,c));return}if(i.exitsOpen){if(n.mode!=="exit"||!n.path){let g=-1,m=1e9;for(let _ of ll(i)){let x=Ne(s,j.set(_.p.x+_.out.x*2.4,_.p.y+.4,_.p.z+_.out.z*2.4),3);if(x<0)continue;let v=Math.hypot(r.x[x]-e.pos.x,r.z[x]-e.pos.z);v<m&&(m=v,g=x)}g>=0&&Ln(i,e,g,"exit")}return}if(n.mode==="flee"&&n.path||n.mode==="idle"&&n.idleT>0&&(n.idleT-=t.think,u&&Math.random()<.9||n.idleT>0))return;if(i.mode==="thoat"){let g=i.tasks.filter(m=>!m.done);if(g.length){if(n.mode==="task"&&n.task&&!n.task.done&&(n.path||Math.hypot(e.pos.x-n.task.p.x,e.pos.z-n.task.p.z)<2))return;let m=null,_=1e9;for(let x of g){let v=i.chars.filter(S=>S!==e&&We(S)&&S.ai.task===x&&S.ai.mode==="task").length,y=Math.hypot(x.p.x-e.pos.x,x.p.z-e.pos.z)+v*12+(x.p.distanceTo(i.chars[0].pos)<10?25:0);y<_&&(_=y,m=x)}if(m&&(Math.random()<.8||!e.gun)){n.task=m;let x=Ne(s,j.copy(m.p).setY(m.p.y+.4),3);if(Ln(i,e,x,"task"))return}}}if(!e.gun){let g=null,m=22;for(let _ of i.pickups)if(_.on){let x=_.p.distanceTo(e.pos);x<m&&!i.chars.some(v=>v!==e&&v.ai.gunP===_&&We(v))&&(m=x,g=_)}if(g&&(n.gunP=g,n.mode==="gun"&&n.path||Ln(i,e,Ne(s,j.copy(g.p).setY(g.p.y+.4),3),"gun")))return}if(n.mode==="gun"&&n.path)return;if(n.mode!=="coin"||!n.path){let g=null,m=13;for(let _ of i.coins)if(_.on){let x=_.p.distanceTo(e.pos);x<m&&(m=x,g=_)}if(g&&Math.random()<.6&&Ln(i,e,Ne(s,j.copy(g.p).setY(g.p.y),3),"coin"))return}else return;if(n.path)return;let h=el(s,c,e.arms?_t.monkey:_t.monkeyNoArm,28,2200),d=h.list.slice();if(!d.length)return;let p=kt(d);if(Math.random()<.45){let g=d.filter(m=>r.y[m]>1.5&&!i.reachUnion[m]);if(g.length)p=kt(g);else{let m=d.filter(_=>r.y[_]>1.5);m.length&&Math.random()<.5&&(p=kt(m))}}n.path=tl(h,p),n.goal=p,n.pi=0,n.mode="wander",n.stuckT=0,n.lastP.copy(e.pos),n.chkT=0,n.pk=-1}function S_(i,e,t,n){let s=e.ai,r=i.world.nav,o=r.nodes,a=e.arms?_t.monkey:_t.monkeyNoArm,l=el(r,n,a,24,2600),c=Math.hypot(t.pos.x-e.pos.x,t.pos.z-e.pos.z),u=i.chars.filter(d=>d!==e&&We(d)&&d.ai.goalP),f=-1,h=-1e9;for(let d of l.list){let p=l.d[d];if(p<3)continue;let g=o.x[d]-t.pos.x,m=o.z[d]-t.pos.z,_=Math.hypot(g,m),x=_*1.2-p*.28+Math.min(o.y[d],5)*.4;i.reachUnion[d]||(x+=9+o.y[d]),_<c+1.5&&(x-=12),Math.abs(o.y[d]-t.pos.y)>2&&(x+=3);let v=o.x[d]-e.pos.x,y=o.z[d]-e.pos.z,S=Math.hypot(v,y)||1,A=(v*(t.pos.x-e.pos.x)+y*(t.pos.z-e.pos.z))/(S*(c||1));A>.4&&(x-=15*A);for(let T of u)Math.hypot(T.ai.goalP.x-o.x[d],T.ai.goalP.z-o.z[d])<3&&(x-=5);x+=Ve(2),x>h&&(h=x,f=d)}if(f<0){s.path=null,s.mode="flee",e.inp.x=e.pos.x-t.pos.x,e.inp.z=e.pos.z-t.pos.z;return}s.path=tl(l,f),s.goal=f,s.pi=0,s.mode="flee",s.stuckT=0,s.lastP.copy(e.pos),s.chkT=0,s.pk=-1,s.goalP=(s.goalP||xt()).set(o.x[f],o.y[f],o.z[f])}function M_(i,e,t){let n=e.inp,s=e.ai,r=i.diffFor(e),o=i.world.nav,a=o.nodes;if(n.x=n.z=0,n.sprint=!1,!e.infected&&i.releaseT>0)return;if(e.stunT>0){s.path=null;return}if(e.holding){s.atkT-=t,s.atkT<=0&&(s.atkT=.05,n.grab=!0);return}if(s.t-=t,s.t<=0&&i.thinks<3){i.thinks++,s.t=r.think*Ve(.8,1.2),Ci(e,H),Ht(e,hn);for(let h of i.chars){if(!We(h)||h.grabbedBy)continue;if(i.revealT>0){s.mem.set(h.id,{p:h.pos.clone(),t:i.t,m:h});continue}let d=h.pos.distanceTo(e.pos);if(d>r.vision)continue;let p=h.pos.x-e.pos.x,g=h.pos.z-e.pos.z,m=Math.hypot(p,g)||1,_=(p*hn.x+g*hn.z)/m>-.2;(d<r.hear*(h.inp.sprint?1.6:1)||_&&At(i.world,H,yt(h,j)))&&s.mem.set(h.id,{p:h.pos.clone(),t:i.t,m:h})}for(let h of i.noise)h.p.distanceTo(e.pos)<30&&i.t-h.t<1&&(s.noiseP=h.p.clone());let u=null,f=1e9;for(let[h,d]of s.mem){let p=d.m;if(!We(p)||p.grabbedBy||i.t-d.t>5){s.mem.delete(h);continue}let g=Ne(o,j.copy(d.p).setY(d.p.y+.4),3),m=g>=0&&s.reach&&s.reach[g],_=Math.hypot(d.p.x-e.pos.x,d.p.z-e.pos.z)+Math.abs(d.p.y-e.pos.y)*2+(m?0:14)+(p.invulnT>0?6:0)+((s.unreach.get(h)||0)>i.t?25:0);s.target===p&&(_-=4),_+=i.chars.filter(x=>x!==e&&Pi(x)&&x.ai.target===p).length*5,_<f&&(f=_,u=p)}if(s.target=u,u){let h=s.mem.get(u.id),d=Ne(o,j.copy(h.p).setY(h.p.y+.4),3);d>=0&&s.reach&&!s.reach[d]&&(d=ol(o,s.reach,h.p)),d>=0&&(s.goal!==d||!s.path||s.mode!=="chase")&&(Ln(i,e,d,"chase")||(s.mode="chase",s.unreach.set(u.id,i.t+3)));let p=Math.hypot(u.pos.x-e.pos.x,u.pos.z-e.pos.z),g=u.pos.y-e.pos.y,m=i.t-h.t<.4;m&&p<5.8&&p>2.2&&Math.abs(g)<.8&&e.lungeCd<=0&&e.ground&&Math.random()<r.lungeP&&(e.yaw=Math.atan2(u.pos.x-e.pos.x,u.pos.z-e.pos.z),n.lunge=!0),m&&p<7&&(g>1.1||u.climbing)&&e.roarCd<=0&&Math.random()<.35&&(n.roar=!0)}else if(s.noiseP){let h=ol(o,s.reach,s.noiseP);s.noiseP=null,h>=0&&Ln(i,e,h,"patrol")}else if(!s.path||s.mode==="chase"){let h=-1;if(i.mode==="thoat"){let d=i.exitsOpen?ll(i).map(p=>p.p):i.tasks.filter(p=>!p.done&&p.prog>.05).map(p=>p.p);d.length&&Math.random()<.6&&(h=ol(o,s.reach,kt(d)))}if(h<0&&s.reach){let d=i.chars.filter(We),p=d.length&&Math.random()<.55?kt(d).pos:null;for(let g=0;g<60;g++){let m=Math.random()*o.N|0;if(!(!s.reach[m]||!o.ok[m]||a.head[m]<2.4)&&!(p&&Math.hypot(a.x[m]-p.x,a.z[m]-p.z)>18)&&!(!p&&Math.hypot(a.x[m]-e.pos.x,a.z[m]-e.pos.z)>40)){h=m;break}}}h>=0&&Ln(i,e,h,"patrol")}}s.campP||(s.campP=e.pos.clone()),e.pos.distanceTo(s.campP)>2.5?(s.campP.copy(e.pos),s.campT=0):(s.campT=(s.campT||0)+t)>8&&(s.campT=0,s.campP.copy(e.pos),s.target&&(s.unreach.set(s.target.id,i.t+10),s.mem.delete(s.target.id),s.target=null),s.path=null,s.mode="patrol",s.t=0);let l=s.mode==="chase"&&s.target,c=Lh(i,e,t,l);if(l){let u=s.target,f=Math.hypot(u.pos.x-e.pos.x,u.pos.z-e.pos.z),h=u.pos.y-e.pos.y;(!c||f<2.5)&&f>.6&&h<2&&(n.x=(u.pos.x-e.pos.x)/f,n.z=(u.pos.z-e.pos.z)/f,n.sprint=!0),f<2.1&&h<2&&h>-1.4&&e.slashCd<=0&&e.grabCd>0&&Math.random()<t*2.5&&(e.yaw=Math.atan2(u.pos.x-e.pos.x,u.pos.z-e.pos.z),n.slash=!0),f<2.1&&h<2.5&&h>-1.5?(s.grabT===0&&(s.slashPick=i.mode!=="nhiem"&&Math.random()<.33),s.grabT+=t,s.grabT>r.react&&s.slashPick&&e.slashCd<=0&&h<2&&h>-1.4?(e.yaw=Math.atan2(u.pos.x-e.pos.x,u.pos.z-e.pos.z),n.slash=!0,s.grabT=0):s.grabT>r.react&&e.grabCd<=0&&(e.yaw=Math.atan2(u.pos.x-e.pos.x,u.pos.z-e.pos.z),n.grab=!0,s.grabT=0)):s.grabT=0}!c&&s.mode==="patrol"&&(s.path=null)}function ol(i,e,t){if(!e)return Ne(i,Fe.copy(t).setY(t.y+.4),3);let{W:n,H:s,x0:r,z0:o,cell:a,cellNodes:l,nodes:c}=i,u=Math.floor((t.x-r)/a),f=Math.floor((t.z-o)/a),h=-1,d=1e9;for(let p=0;p<=14;p++){for(let g=f-p;g<=f+p;g++)for(let m=u-p;m<=u+p;m++){if(Math.max(Math.abs(m-u),Math.abs(g-f))!==p||m<0||g<0||m>=n||g>=s)continue;let _=l[g*n+m];if(_)for(let x of _){if(!e[x]||i.blocked[x])continue;let v=Math.hypot(c.x[x]-t.x,c.z[x]-t.z)+Math.abs(c.y[x]-t.y)*.3;v<d&&(d=v,h=x)}}if(h>=0)break}return h}function b_(i,e){return!!(e&&i.over&&i.over.win===(e.kind==="monster"?"monster":"monkey"))}function Dh(i,e,t){let n=b_(i,e),s=e.st,r=e.alive&&e.kind==="monkey"&&e.carry?e.carry:0;s.coins+=r,e.carry=0;let o=s.coins,a=[];if(t==="monkey"){a.push("S\u1ED1ng \u0111\u01B0\u1EE3c: "+vr(s.alive)),e.escaped?(o+=15,a.push("Ch\u1EA1y tho\xE1t ra ngo\xE0i: +15 \u{1F34C}")):e.alive&&e.kind==="monkey"&&(o+=10,a.push("S\u1ED1ng s\xF3t \u0111\u1EBFn cu\u1ED1i: +10 \u{1F34C}")),s.freed&&(o+=s.freed*2,a.push("Gi\xE3y tho\xE1t kh\u1ECFi "+Dn+": "+s.freed+" l\u1EA7n, +"+s.freed*2+" \u{1F34C}")),s.hits&&(o+=s.hits,a.push("B\u1EAFn tr\xFAng "+Dn+": "+s.hits+" l\u1EA7n, +"+s.hits+" \u{1F34C}"));let l=i.chars.filter(c=>c.kind==="monkey"||c.infected);i.chars.some(c=>!c.alive||c.infected)&&l.every(c=>c===e||c.st.alive<=s.alive+.01)&&(o+=3,a.push("S\u1ED0NG L\xC2U NH\u1EA4T! +3 \u{1F34C}")),s.tasks>1&&a.push("Th\u1EDDi gian s\u1EEDa tr\u1EA1m: "+Math.round(s.tasks)+" gi\xE2y")}return s.catches&&(o+=s.catches*3,a.push("B\u1EAFt \u0111\u01B0\u1EE3c kh\u1EC9: "+s.catches+" con, +"+s.catches*3+" \u{1F34C}")),n&&(o+=5,a.push("Phe b\u1EA1n th\u1EAFng: +5 \u{1F34C}")),a.unshift("Chu\u1ED1i gi\u1EEF \u0111\u01B0\u1EE3c trong v\xE1n: "+s.coins+" \u{1F34C}"),a.push("T\u1ED5ng chu\u1ED1i nh\u1EADn: "+o+" \u{1F34C}"),{earn:o,lines:a,won:n}}var T_=["cocoa","black","honey","ivory","lagoon"],E_=["maw","hollow","black","umber","sulfur","ivory"],w_=["saw","cleaver","talons"],Ii=["song","nhiem","thoat"],dl=["Ch\u1EA1y \u0111i!","Qu\xE1i \u1EDF \u0111\xE2y!","Theo t\xF4i!","C\u1EE9u v\u1EDBi!","C\u1EA3m \u01A1n!","Hay l\u1EAFm!","GG","S\u1EEDa tr\u1EA1m n\xE0y \u0111i!","C\u1EEDa m\u1EDF r\u1ED3i!","Xin l\u1ED7i!"];function Oh(i,e=new Date){let t=/^(\d{4})-(\d{2})-(\d{2})$/.exec(String(i||""));if(!t)return null;let n=+t[1],s=+t[2],r=+t[3],o=new Date(Date.UTC(n,s-1,r));if(o.getUTCFullYear()!==n||o.getUTCMonth()!==s-1||o.getUTCDate()!==r||n<1900||o>e)return null;let a=e.getUTCFullYear()-n;return(e.getUTCMonth()+1<s||e.getUTCMonth()+1===s&&e.getUTCDate()<r)&&a--,a}var Fh=i=>i==null?null:i<13?"child":i<18?"teen":"adult",Kr=i=>typeof i=="string"&&/^[a-z0-9_]{3,16}$/.test(i),pl=i=>typeof i=="string"&&i.length>=8&&i.length<=128;function ml(i){return typeof i!="string"||(i=i.normalize("NFC").replace(/[\u0000-\u001f\u007f-\u009f\u200b-\u200f\u202a-\u202e\u2060-\u206f]/g,"").replace(/\s+/g," ").trim(),i.length<2||i.length>20)||!/^[\p{L}\p{N} _.\-]+$/u.test(i)?null:Bh(i)}function jr(i){return typeof i!="string"||(i=i.normalize("NFC").replace(/[\u0000-\u001f\u007f-\u009f\u200b-\u200f\u202a-\u202e\u2060-\u206f]/g," ").replace(/\s+/g," ").trim(),!i)?null:Bh(i.slice(0,200))}var A_=["\u0111m","dm","\u0111mm","dmm","vcl","vkl","vl","c\u1EB7c","cac","l\u1ED3n","lon","bu\u1ED3i","buoi","\u0111\xE9o","deo","\u0111\u1ECBt","dit","\u0111\u0129","ch\xF3 \u0111\u1EBB","cho de","\xF3c ch\xF3","oc cho","fuck","fucking","shit","bitch","cunt","dick","pussy","nigger","nigga","faggot","retard"],R_=new RegExp("(^|[^\\p{L}\\p{N}])("+A_.map(i=>i.replace(/[.*+?^${}()|[\]\\]/g,"\\$&")).join("|")+")(?=$|[^\\p{L}\\p{N}])","giu");function Bh(i){return i.replace(R_,(e,t,n)=>t+"*".repeat(n.length))}var fl={fur:"cocoa",skin:"maw",weap:"saw",hat:!0,scarf:!0,vol:.8,mus:.5,sens:1,inv:!1,qual:1,fp:!1,lang:"vi",mutes:[]},ul=(i,e,t,n)=>typeof i=="number"&&isFinite(i)?Math.min(t,Math.max(e,i)):n,hl=(i,e,t)=>e.includes(i)?i:t;function Qr(i,e=fl){i=i&&typeof i=="object"?i:{};let t=Object.assign({},fl,e);return{fur:hl(i.fur,T_,t.fur),skin:hl(i.skin,E_,t.skin),weap:hl(i.weap,w_,t.weap),hat:typeof i.hat=="boolean"?i.hat:t.hat,scarf:typeof i.scarf=="boolean"?i.scarf:t.scarf,vol:ul(i.vol,0,1,t.vol),mus:ul(i.mus,0,1,t.mus),sens:ul(i.sens,.2,3,t.sens),inv:typeof i.inv=="boolean"?i.inv:t.inv,qual:[0,1,2].includes(i.qual)?i.qual:t.qual,fp:typeof i.fp=="boolean"?i.fp:t.fp,lang:i.lang==="en"?"en":i.lang==="vi"?"vi":t.lang,mutes:Array.isArray(i.mutes)?[...new Set(i.mutes.filter(n=>Number.isInteger(n)&&n>0))].slice(0,200):t.mutes||[]}}var xs=i=>typeof i=="number"&&isFinite(i),Uh=i=>i>.5?1:i<-.5?-1:0;function gl(i){i=i&&typeof i=="object"?i:{};let e=xs(i.x)?i.x:0,t=xs(i.z)?i.z:0,n=Math.hypot(e,t);n>1&&(e/=n,t/=n);let s={x:e,z:t,lookYaw:xs(i.ly)?(i.ly%(Math.PI*2)+Math.PI*2)%(Math.PI*2):0,lookP:xs(i.lp)?Math.min(1.45,Math.max(-1.45,i.lp)):0,kf:Uh(i.kf),ks:Uh(i.ks),sprint:!!i.sp,use:!!i.use,fp:!!i.fp,jump:!!i.j,lunge:!!i.lu,roar:!!i.ro,drop:!!i.dr,emote:!!i.em,grab:!!i.gr,slash:!!i.sl,peel:!!i.pe,fire:!!i.fi,mash:Number.isInteger(i.ma)?Math.min(10,Math.max(0,i.ma)):0,aim:null};if(s.fire&&Array.isArray(i.aim)&&i.aim.length===3&&i.aim.every(xs)){let[r,o,a]=i.aim,l=Math.hypot(r,o,a);l>.01?s.aim=[r/l,o/l,a/l]:s.fire=!1}else s.fire=!1;return s}var vt={alive:1,escaped:2,infected:4,climbing:8,ground:16,gun:32,monster:64,hide:128,flip:256,emote:512,bot:1024,wall:2048,sprint:4096};var oe=i=>Math.round(i*100)/100,ys=i=>Math.round(i*1e3)/1e3;function kh(i,e){let t=0;if(i.alive&&(t|=vt.alive),i.escaped&&(t|=vt.escaped),i.infected&&(t|=vt.infected),i.climbing&&(t|=vt.climbing),i.ground&&(t|=vt.ground),i.gun&&(t|=vt.gun),i.kind==="monster"&&(t|=vt.monster),i.bot&&(t|=vt.bot),i.wallN&&(t|=vt.wall),i.inp&&i.inp.sprint&&(t|=vt.sprint),e||!i.alive||i.escaped)return[i.id,e?t|vt.hide:t];let n=i.wallN||i.lastN,s=[i.id,t,oe(i.pos.x),oe(i.pos.y),oe(i.pos.z),oe(i.vel.x),oe(i.vel.y),oe(i.vel.z),oe(i.yaw),ys(i.gait||0),ys(i.stride||0),i.grabbedBy?i.grabbedBy.id+1:0,i.holding?i.holding.id+1:0,oe(n?n.x:0),oe(n?n.z:0),2-i.arms,i.carry,oe(i.stunT),oe(i.landT),oe(i.landV),oe(i.lungeT),oe(i.slashT),oe(i.ripT),oe(i.flipT||0),oe(i.emoteT),oe(i.invulnT),oe(i.mantleT||0),oe(i.attackCd)],r=s.length;for(;r>2&&!s[r-1];)r--;return s.length=r,s}function zh(i){return[Math.round(i.stamina),oe(i.slashCd),oe(i.dashCd),i.peels,oe(i.peelRe),oe(i.lungeCd),oe(i.roarCd),i.gun?i.gun.ammo:0,oe(i.escapeBar||0)]}function Vh(i){let e={};for(let t in i){if(t==="to")continue;let n=i[t];n&&typeof n=="object"&&"x"in n&&"y"in n&&"z"in n&&typeof n.x=="number"?e[t]={x:ys(n.x),y:ys(n.y),z:ys(n.z),_v:1}:Array.isArray(n)?e[t]=n.slice(0,16):(n===null||["number","string","boolean"].includes(typeof n))&&(e[t]=n)}return e}var to=[];function Xh(){if(to.length)return to.pop();let i=vu(),e=uh(i),t=hh(e.bvh,i.bounds,.5,i.climbMax??1/0);return Th(i,e,t)}function xl(i){to.length<2&&to.push(i)}function qh(){xl(Xh())}var I_=10,N_="vua",Hh=25,Gh=5,L_=9,D_=18,U_=95,O_=.75,Wh="ABCDEFGHJKLMNPQRSTUVWXYZ23456789",Yh=()=>new b,vs=Yh(),Ss=Yh(),Ms=class{constructor(e,t){this.hub=e,this.priv=!!t;do this.code=Array.from({length:5},()=>Wh[Math.random()*Wh.length|0]).join("");while(e.rooms.has(this.code));this.members=new Map,this.host=null,this.state="lobby",this.count=-1,this.G=null,this.chat=[],this.endT=0,this.acc=0,this.snapK=0}get size(){return this.members.size}info(){let e=[...this.members.values()].map(t=>({id:t.user.id,name:t.user.display,av:t.user.avatar_ver,vote:t.vote||null,voice:t.user.agegrp==="adult",inGame:!!(this.G&&this.G.byUid.has(t.user.id))}));return{t:"room",code:this.code,priv:this.priv,host:this.host,state:this.state,count:this.count<0?null:Math.ceil(this.count),players:e,max:10}}broadcast(e,t){let n=JSON.stringify(e);for(let s of this.members.values())(!t||t(s))&&s.conn.sendRaw(n)}sync(){this.broadcast(this.info())}join(e,t){if(this.members.size>=10&&!this.members.has(e.id))return"Ph\xF2ng \u0111\xE3 \u0111\u1EE7 "+10+" ng\u01B0\u1EDDi.";let n=this.members.get(e.id);return this.members.set(e.id,{user:e,conn:t,vote:n?n.vote:null}),t.room=this,this.host||(this.host=e.id),this.G&&this.G.byUid.has(e.id)?this.takeBack(e.id,t):this.state==="lobby"&&!this.priv&&this.count<0&&(this.count=Hh),this.sync(),this.sys(e.display+" \u0111\xE3 v\xE0o ph\xF2ng."),null}leave(e){let t=this.members.get(e);if(t){if(this.members.delete(e),t.conn.room===this&&(t.conn.room=null),this.G&&this.dropChar(e),this.host===e&&(this.host=this.members.size?this.members.keys().next().value:null),!this.members.size){this.close();return}this.sys(t.user.display+" \u0111\xE3 r\u1EDDi ph\xF2ng."),this.sync()}}disconnect(e){let t=this.members.get(e);if(t){if(this.G&&this.G.byUid.has(e)){this.dropChar(e),t.conn=fn,this.sync();return}this.leave(e)}}close(){this.G&&(xl(this.G.world),this.G=null),this.hub.rooms.delete(this.code)}sys(e){this.broadcast({t:"chat",sys:!0,text:e})}vote(e,t){let n=this.members.get(e);!n||this.state!=="lobby"||!Ii.includes(t)||(n.vote=t,!this.priv&&[...this.members.values()].every(s=>s.vote)&&this.count>Gh&&(this.count=Gh),this.sync())}start(e){return this.state!=="lobby"?"V\xE1n \u0111ang ch\u01A1i.":this.priv&&e!==this.host?"Ch\u1EC9 ch\u1EE7 ph\xF2ng m\u1EDBi b\u1EAFt \u0111\u1EA7u \u0111\u01B0\u1EE3c.":(this.count=.01,null)}begin(){let e=[...this.members.values()].filter(c=>c.conn!==fn);if(!e.length){this.count=-1;return}let t={};for(let c of Ii)t[c]=0;for(let c of e)c.vote&&t[c.vote]++;let n=Math.max(...Object.values(t)),s=Ii.filter(c=>t[c]===n),r=s[Math.random()*s.length|0],o=e.map(c=>{let u=c.user.saveObj;return{uid:c.user.id,name:c.user.display,fur:u.fur,hat:u.hat,scarf:u.scarf,skin:u.skin,weap:u.weap}}),a=o.length>=2?Math.random()*o.length|0:Math.random()<.25?0:-1,l=Eh(Xh(),{mode:r,diff:N_,players:Math.max(I_,o.length+1),humans:o,monsterIdx:a});l.byUid=new Map,l.inputs=new Map,l.role0=new Map,l.seen=new Map,l.last=new Map;for(let c of l.chars)c.uid&&(l.byUid.set(c.uid,c),l.role0.set(c.uid,c.kind),l.inputs.set(c.uid,{cur:gl({}),one:{},mash:0,mashT:0}));this.G=l,this.state="play",this.count=-1,this.acc=0,this.snapK=0,this.endT=0,this.rewarded=!1;for(let c of e)c.vote=null;for(let c of e)this.sendInit(c);this.sync()}sendInit(e){let t=this.G,n=t.byUid.get(e.user.id),s=r=>[+r.x.toFixed(3),+r.y.toFixed(3),+r.z.toFixed(3)];e.conn.send({t:"init",me:n?n.id:-1,mode:t.mode,diff:t.diff,n:t.chars.length,gameT:t.t,chars:t.chars.map(r=>({id:r.id,kind:r.kind,name:r.name,uid:r.uid||0,fur:r.fur,hat:r.hat,scarf:r.scarf,skin:r.skin||null,weap:r.weap||null})),coins:t.coins.map(r=>s(r.p)),bins:t.bins.map(r=>s(r.p)),tasks:t.tasks.map(r=>s(r.p)),door:n&&n.kind==="monster"?t.door:-1}),t.last.delete(e.user.id)}takeBack(e,t){let n=this.G.byUid.get(e);n&&n.alive&&!n.escaped&&(n.bot=!1,n.isPlayer=!0);let s=this.members.get(e);s.conn=t,this.sendInit(s)}dropChar(e){let t=this.G&&this.G.byUid.get(e);if(!t)return;t.bot=!0,t.isPlayer=!1;let n=t.inp;n.x=n.z=0,n.sprint=n.use=!1,n.lookYaw=n.lookP=n.kf=n.ks=n.face=null}input(e,t){let n=this.G;if(!n)return;let s=n.inputs.get(e);if(!s)return;let r=gl(t);s.cur=r;for(let o of["jump","lunge","roar","drop","emote","grab","slash","peel"])r[o]&&(s.one[o]=!0);if(r.fire&&(s.one.fire=!0,s.one.aim=r.aim),r.mash){let o=n.t;o-s.mashT>1&&(s.mashT=o,s.mash=0);let a=Math.max(0,Math.min(r.mash,14-s.mash));s.mash+=a,s.one.mash=(s.one.mash||0)+a}}applyInputs(){let e=this.G;for(let[t,n]of e.inputs){let s=e.byUid.get(t);if(!s||!s.isPlayer)continue;let r=s.inp,o=n.cur;r.x=o.x,r.z=o.z,r.lookYaw=o.lookYaw,r.lookP=o.lookP,r.kf=o.kf,r.ks=o.ks,r.sprint=o.sprint,r.use=o.use,r.fp=o.fp,r.face=s.kind==="monster"||s.gun||o.fp?o.lookYaw:null;let a=n.one;for(let l of["jump","lunge","roar","drop","emote","grab","slash","peel"])a[l]&&(r[l]=!0);a.fire&&a.aim&&(r.fire=!0,r.aim=new b(a.aim[0],a.aim[1],a.aim[2])),a.mash&&(r.mash=a.mash),n.one={}}}tick(e){if(this.state==="lobby"){if(this.count>0){let s=Math.ceil(this.count);this.count-=e,this.count<=0?this.begin():Math.ceil(this.count)!==s&&this.sync()}return}let t=this.G;if(!t)return;this.acc+=e;let n=0;for(;this.acc>=1/60&&n<4;)this.applyInputs(),t.step(1/60),this.acc-=1/60,n++,this.pendingEv=(this.pendingEv||[]).concat(t.ev),t.ev.length=0,++this.snapK>=60/20&&(this.snapK=0,this.snapshot());n===4&&(this.acc=0),t.over&&!this.rewarded&&t.t-t.over.at>2.6&&this.finish(),this.rewarded&&(this.endT+=e,this.endT>L_&&this.toLobby())}visibleTo(e,t){let n=this.G;if(!e||!e.alive||e.escaped||e.kind!=="monster"||t.kind==="monster"||t===e||!t.alive||t.escaped||e.holding===t||t.grabbedBy===e||n.revealT>0)return!0;let s=t.pos.x-e.pos.x,r=t.pos.y-e.pos.y,o=t.pos.z-e.pos.z,a=Math.hypot(s,r,o);if(a<D_)return!0;let l=e.id*64+t.id,c=n.seen.get(l)||-9;if(n.t-c<O_)return!0;if(a>U_)return!1;let u=n.world;vs.set(e.pos.x,e.pos.y+e.r*2+e.h*.85,e.pos.z),Ss.set(t.pos.x,t.pos.y+t.r+t.h,t.pos.z);let f=At(u,vs,Ss);return f||(vs.y+=2.6,f=At(u,vs,Ss)),f||(Ss.y=t.pos.y+.2,f=At(u,vs,Ss)),f&&n.seen.set(l,n.t),f}snapshot(){let e=this.G,t=this.pendingEv||[];this.pendingEv=[];let n=e.tasks.map(a=>[Math.round(a.prog*100)/100,a.done?1:0,a.who?1:0]),s=e.coins.map(a=>a.on?1:0).join(""),r=JSON.stringify(e.pickups.map(a=>[a.on?1:0,+a.p.x.toFixed(2),+a.p.y.toFixed(2),+a.p.z.toFixed(2)])),o=e.bins.map(a=>Math.round(a.pulse*100)/100);for(let a of this.members.values()){if(a.conn===fn)continue;let l=e.byUid.get(a.user.id);if(!l)continue;let c=e.last.get(a.user.id)||{};e.last.set(a.user.id,c);let u={t:"s",gt:+e.t.toFixed(3),c:e.chars.map(h=>kh(h,!this.visibleTo(l,h))),me:zh(l),g:{l:+e.left.toFixed(2),rl:+e.releaseT.toFixed(2),rv:+(e.revealT||0).toFixed(2),eo:e.exitsOpen?1:0,oi:e.openIdx,tk:n,bp:o,esc:e.escaped}};(l.kind==="monster"||e.exitsOpen)&&(u.g.d=e.door),c.coins!==s&&(u.g.co=s,c.coins=s),c.picks!==r&&(u.g.pk=JSON.parse(r),c.picks=r);let f=[];for(let h of t)(h.to==null||h.to===l.id)&&f.push(Vh(h));f.length&&(u.ev=f),e.over&&(u.over={win:e.over.win,why:e.over.why,at:e.over.at}),a.conn.send(u)}}finish(){let e=this.G;this.rewarded=!0,this.endT=0;let t=s=>s.escaped?0:s.kind==="monkey"&&s.alive?1:s.kind==="monster"&&!s.infected?3:2,n=e.chars.slice().sort((s,r)=>t(s)-t(r)||r.st.alive-s.st.alive).map(s=>{let r=s.kind==="monster"&&!s.infected,o=s.escaped?["\u0110\xE3 tho\xE1t","g"]:r?["B\u1EAFt "+s.st.catches+" con","y"]:s.infected?["B\u1ECB nhi\u1EC5m","b"]:s.alive?["C\xF2n s\u1ED1ng","g"]:["B\u1ECB b\u1EAFt","b"];return{id:s.id,uid:s.uid||0,name:s.name,role:r?Dn:s.infected?"Kh\u1EC9 nhi\u1EC5m":"Kh\u1EC9",res:o[0],cls:o[1],alive:r?"":vr(s.st.alive)}});for(let[s,r]of e.byUid){let o=Dh(e,r,e.role0.get(s)),a=this.hub.addCoins(s,o.earn,o.won),l=this.members.get(s);l&&l.conn!==fn&&l.conn.send({t:"end",won:o.won,lines:o.lines,earn:o.earn,coins:a?a.coins:null,why:e.over.why,table:n})}}toLobby(){this.G&&(xl(this.G.world),this.G=null);for(let[e,t]of[...this.members])t.conn===fn&&this.members.delete(e);if(!this.members.size){this.close();return}(this.host==null||!this.members.has(this.host))&&(this.host=this.members.keys().next().value),this.state="lobby",this.count=this.priv?-1:Hh,this.rewarded=!1,this.sync()}side(e){let t=this.G&&this.G.byUid.get(e);return t&&this.state==="play"&&(!t.alive||t.escaped)?"ghost":"live"}canHear(e,t){if(!this.G||this.state!=="play")return!0;let n=this.side(e),s=this.side(t);return n==="live"?!0:s==="ghost"}voiceTargets(e){let t=[],n=this.G,s=n&&n.byUid.get(e);for(let r of this.members.values())if(!(r.user.id===e||r.conn===fn||r.user.agegrp!=="adult")&&this.canHear(e,r.user.id)){if(n&&this.state==="play"&&s&&this.side(e)==="live"){let o=n.byUid.get(r.user.id);if(o&&this.side(r.user.id)==="live"&&o.pos.distanceTo(s.pos)>35)continue}t.push(r)}return t}},fn={send(){},sendRaw(){},sendBin(){},dead:!0};var CA=On.dirname(B_(import.meta.url)),Zh=+(process.env.PORT||8787),$h=process.env.HOST||"0.0.0.0",Qh=On.resolve(process.env.DATA_DIR||On.join(process.cwd(),"data")),bs=process.env.WEB_DIR?On.resolve(process.env.WEB_DIR):null,k_=process.env.TRUST_PROXY==="1",Ts=(...i)=>console.log(new Date().toISOString(),...i),{q:W}=Ac(Qh),at=()=>Date.now(),Gt={register:new ke(5,5/3600),regTry:new ke(30,30/3600),loginIp:new ke(20,20/600),loginUser:new ke(10,10/900),conn:new ke(20,1),avatar:new ke(10,10/3600)};setInterval(()=>{for(let i of Object.values(Gt))i.sweep();W.cleanSessions.run(at())},6e4).unref();var ye={rooms:new Map,online:new Map,addCoins(i,e,t){W.addCoins.run(Math.max(0,e|0),t?1:0,i);let n=this.online.get(i),s=W.userById.get(i);return n&&n.user&&(n.user.coins=s.coins),s}};function z_(i){let e=Object.assign({},i);return delete e.pass,delete e.avatar,e.saveObj=Qr(V_(e.save)),e}function V_(i){try{return JSON.parse(i)}catch{return{}}}var Li=i=>({id:i.id,username:i.username,display:i.display,group:i.agegrp,coins:i.coins,av:i.avatar_ver,games:i.games,wins:i.wins}),Di=(i,e)=>!!W.blockedEither.get(i,e,e,i),Sl=(i,e)=>{let t=W.friendRow.get(i,e,e,i);return!!(t&&t.ok)},H_=1,vl=class{constructor(e,t){this.id=H_++,this.ws=e,this.ip=t,this.user=null,this.room=null,this.alive=!0,this.lim={msg:new ke(80,60),input:new ke(45,40),chat:new ke(5,1/1.2),social:new ke(15,15/60),voice:new ke(40,30),report:new ke(5,5/3600)},this.strikes=0,this.dms=[]}sendRaw(e){this.ws.readyState===1&&this.ws.bufferedAmount<2e6&&this.ws.send(e)}send(e){this.sendRaw(JSON.stringify(e))}sendBin(e){this.ws.readyState===1&&this.ws.bufferedAmount<2e6&&this.ws.send(e,{binary:!0})}strike(e=1){this.strikes+=e,this.strikes>200&&(this.send({t:"kicked",reason:"G\u1EEDi qu\xE1 nhi\u1EC1u d\u1EEF li\u1EC7u."}),this.ws.close(4008,"spam"))}},Un=new Map;function Ml(i,e){let t=z_(e),n=ye.online.get(t.id);n&&n!==i&&(n.send({t:"kicked",reason:"T\xE0i kho\u1EA3n v\u1EEBa \u0111\u0103ng nh\u1EADp \u1EDF n\u01A1i kh\xE1c."}),n.replaced=!0,n.ws.close(4001,"replaced")),i.user=t,ye.online.set(t.id,i),W.seen.run(at(),t.id);for(let s of ye.rooms.values())if(s.members.has(t.id)){s.join(t,i);break}return io(t.id),t}function ef(i){let e=i.user;e&&(ye.online.get(e.id)===i&&(ye.online.delete(e.id),i.room&&i.room.disconnect(e.id),io(e.id)),i.user=null)}function bl(i){let e=Nc();return W.addSession.run(Zi(e),i,at()+Ic*864e5),e}function Fn(i){return W.friendsOf.all(i,i,i).map(e=>({id:e.id,name:e.display,av:e.avatar_ver,state:e.ok?"ok":e.a===i?"out":"in",online:e.ok?ye.online.has(e.id):!1,room:!!(e.ok&&ye.online.get(e.id)&&ye.online.get(e.id).room)}))}function Ni(i){let e=ye.online.get(i);e&&e.send({t:"friends",list:Fn(i)})}function io(i){for(let e of W.friendsOf.all(i,i,i))e.ok&&Ni(e.id)}var ae={},no=class extends Error{},V=i=>{throw new no(i)},Se=i=>(i.user||V("B\u1EA1n ch\u01B0a \u0111\u0103ng nh\u1EADp."),i.user);ae.hello=(i,e)=>{if(e.proto!==1&&V("B\u1EA3n game c\u0169, h\xE3y t\u1EA3i b\u1EA3n m\u1EDBi."),e.token){let t=W.session.get(Zi(e.token));if(t&&t.expires>at()){let n=W.userById.get(t.user_id);if(n&&!n.banned){let s=Ml(i,n);return{user:Li(s),save:s.saveObj}}if(n&&n.banned)return{banned:n.ban_reason||"T\xE0i kho\u1EA3n \u0111\xE3 b\u1ECB kho\xE1."}}}return{user:null}};ae.register=async(i,e)=>{i.user&&V("B\u1EA1n \u0111\xE3 \u0111\u0103ng nh\u1EADp."),(!Gt.regTry.take(i.ip)||!Gt.register.can(i.ip))&&V("T\u1EA1o t\xE0i kho\u1EA3n qu\xE1 nhi\u1EC1u l\u1EA7n, h\xE3y th\u1EED l\u1EA1i sau.");let t=String(e.username||"").toLowerCase();Kr(t)||V("T\xEAn \u0111\u0103ng nh\u1EADp 3-16 k\xFD t\u1EF1: ch\u1EEF th\u01B0\u1EDDng kh\xF4ng d\u1EA5u, s\u1ED1, d\u1EA5u _."),pl(e.password)||V("M\u1EADt kh\u1EA9u c\u1EA7n \xEDt nh\u1EA5t 8 k\xFD t\u1EF1."),String(e.password).toLowerCase().includes(t)&&V("M\u1EADt kh\u1EA9u kh\xF4ng \u0111\u01B0\u1EE3c ch\u1EE9a t\xEAn \u0111\u0103ng nh\u1EADp.");let n=ml(e.display);n||V("T\xEAn hi\u1EC3n th\u1ECB 2-20 k\xFD t\u1EF1.");let s=Oh(e.dob);(s==null||s>120)&&V("Ng\xE0y sinh kh\xF4ng h\u1EE3p l\u1EC7.");let r=Fh(s);r==="child"&&V("B\u1EA1n c\u1EA7n t\u1EEB 13 tu\u1ED5i tr\u1EDF l\xEAn \u0111\u1EC3 t\u1EA1o t\xE0i kho\u1EA3n ch\u01A1i online. B\u1EA1n v\u1EABn ch\u01A1i offline v\u1EDBi m\xE1y \u0111\u01B0\u1EE3c."),W.userByName.get(t)&&V("T\xEAn \u0111\u0103ng nh\u1EADp n\xE0y \u0111\xE3 c\xF3 ng\u01B0\u1EDDi d\xF9ng.");let o=await Bs(e.password);W.userByName.get(t)&&V("T\xEAn \u0111\u0103ng nh\u1EADp n\xE0y \u0111\xE3 c\xF3 ng\u01B0\u1EDDi d\xF9ng."),Gt.register.take(i.ip);let a=JSON.stringify(Qr(e.save||{})),l=W.addUser.run(t,o,n,e.dob,r,a,at(),at()),c=W.userById.get(Number(l.lastInsertRowid));Ts("register",c.id,t,r);let u=Ml(i,c);return{token:bl(c.id),user:Li(u),save:u.saveObj}};ae.login=async(i,e)=>{i.user&&V("B\u1EA1n \u0111\xE3 \u0111\u0103ng nh\u1EADp.");let t=String(e.username||"").toLowerCase();Gt.loginIp.take(i.ip)||V("\u0110\u0103ng nh\u1EADp qu\xE1 nhi\u1EC1u l\u1EA7n, h\xE3y \u0111\u1EE3i v\xE0i ph\xFAt."),(!Kr(t)||typeof e.password!="string")&&V("Sai t\xEAn \u0111\u0103ng nh\u1EADp ho\u1EB7c m\u1EADt kh\u1EA9u."),Gt.loginUser.can(t)||V("Sai qu\xE1 nhi\u1EC1u l\u1EA7n, h\xE3y \u0111\u1EE3i 15 ph\xFAt.");let n=W.userByName.get(t);(n?await ks(e.password,n.pass):await Pc(e.password))||(Gt.loginUser.take(t),V("Sai t\xEAn \u0111\u0103ng nh\u1EADp ho\u1EB7c m\u1EADt kh\u1EA9u.")),n.banned&&V("T\xE0i kho\u1EA3n \u0111\xE3 b\u1ECB kho\xE1: "+(n.ban_reason||"vi ph\u1EA1m lu\u1EADt ch\u01A1i")+".");let r=Ml(i,n);return{token:bl(n.id),user:Li(r),save:r.saveObj}};ae.logout=(i,e)=>(e.token&&W.delSession.run(Zi(e.token)),i.room&&i.user&&i.room.leave(i.user.id),ef(i),{});ae.password=async(i,e)=>{let t=Se(i),n=W.userById.get(t.id);return pl(e.newPassword)||V("M\u1EADt kh\u1EA9u m\u1EDBi c\u1EA7n \xEDt nh\u1EA5t 8 k\xFD t\u1EF1."),await ks(String(e.oldPassword||""),n.pass)||V("M\u1EADt kh\u1EA9u c\u0169 kh\xF4ng \u0111\xFAng."),W.setPass.run(await Bs(e.newPassword),t.id),W.delSessionsOf.run(t.id),{token:bl(t.id)}};ae.save=(i,e)=>{let t=Se(i);return t.saveObj=Qr(e.save,t.saveObj),W.setSave.run(JSON.stringify(t.saveObj),t.id),{save:t.saveObj}};ae.profile=(i,e)=>{let t=Se(i),n=ml(e.display);return n||V("T\xEAn hi\u1EC3n th\u1ECB 2-20 k\xFD t\u1EF1."),W.setDisplay.run(n,t.id),t.display=n,io(t.id),i.room&&i.room.sync(),{user:Li(t)}};ae.me=i=>{let e=Se(i),t=W.userById.get(e.id);return e.coins=t.coins,e.avatar_ver=t.avatar_ver,{user:Li(e),save:e.saveObj}};ae.friends=i=>({list:Fn(Se(i).id)});ae["friend.add"]=(i,e)=>{let t=Se(i);i.lim.social.take(1)||V("Ch\u1EADm l\u1EA1i m\u1ED9t ch\xFAt.");let n=String(e.username||"").toLowerCase(),s=Number.isInteger(e.id)?W.userById.get(e.id):Kr(n)&&W.userByName.get(n);(!s||s.banned)&&V("Kh\xF4ng t\xECm th\u1EA5y ng\u01B0\u1EDDi ch\u01A1i n\xE0y."),s.id===t.id&&V("\u0110\xE2y l\xE0 t\xE0i kho\u1EA3n c\u1EE7a b\u1EA1n."),Di(t.id,s.id)&&V("Kh\xF4ng g\u1EEDi \u0111\u01B0\u1EE3c l\u1EDDi m\u1EDDi."),W.countFriends.get(t.id,t.id).n>=200&&V("Danh s\xE1ch b\u1EA1n b\xE8 \u0111\xE3 \u0111\u1EA7y.");let r=W.friendRow.get(t.id,s.id,s.id,t.id);if(r&&r.ok&&V("Hai b\u1EA1n \u0111\xE3 l\xE0 b\u1EA1n b\xE8."),r&&r.a===s.id)return W.acceptFriend.run(s.id,t.id),Ni(s.id),{list:Fn(t.id),note:"\u0110\xE3 k\u1EBFt b\u1EA1n."};W.addFriendReq.run(t.id,s.id,at());let o=ye.online.get(s.id);return o&&o.send({t:"friendReq",from:t.id,name:t.display}),Ni(s.id),{list:Fn(t.id),note:"\u0110\xE3 g\u1EEDi l\u1EDDi m\u1EDDi k\u1EBFt b\u1EA1n."}};ae["friend.accept"]=(i,e)=>{let t=Se(i),n=+e.id,s=W.friendRow.get(t.id,n,n,t.id);return(!s||s.ok||s.b!==t.id)&&V("Kh\xF4ng c\xF3 l\u1EDDi m\u1EDDi n\xE0y."),W.acceptFriend.run(n,t.id),Ni(n),{list:Fn(t.id)}};ae["friend.remove"]=(i,e)=>{let t=Se(i),n=+e.id;return W.delFriend.run(t.id,n,n,t.id),Ni(n),{list:Fn(t.id)}};ae.block=(i,e)=>{let t=Se(i),n=+e.id;return(!Number.isInteger(n)||n===t.id||!W.userById.get(n))&&V("Kh\xF4ng t\xECm th\u1EA5y ng\u01B0\u1EDDi ch\u01A1i n\xE0y."),W.addBlock.run(t.id,n,at()),W.delFriend.run(t.id,n,n,t.id),Ni(n),{blocks:W.blocksOf.all(t.id),list:Fn(t.id)}};ae.unblock=(i,e)=>{let t=Se(i);return W.delBlock.run(t.id,+e.id),{blocks:W.blocksOf.all(t.id)}};ae.blocks=i=>({blocks:W.blocksOf.all(Se(i).id)});var G_=["chat","voice","name","avatar","cheat","other"];ae.report=(i,e)=>{let t=Se(i),n=+e.id;(!W.userById.get(n)||n===t.id)&&V("Kh\xF4ng t\xECm th\u1EA5y ng\u01B0\u1EDDi ch\u01A1i n\xE0y."),G_.includes(e.reason)||V("H\xE3y ch\u1ECDn l\xFD do."),i.lim.report.take(1)||V("B\u1EA1n \u0111\xE3 b\xE1o c\xE1o nhi\u1EC1u l\u1EA7n, h\xE3y th\u1EED l\u1EA1i sau.");let r=[];if(i.room)for(let o of i.room.chat)(o.from===n||o.from===t.id)&&r.push(o);for(let o of i.dms)(o.from===n||o.to===n)&&r.push(o);return W.addReport.run(t.id,n,e.reason,jr(String(e.note||""))||null,JSON.stringify(r.slice(-40)),at()),Ts("report",t.id,"->",n,e.reason),{note:"\u0110\xE3 g\u1EEDi b\xE1o c\xE1o. C\u1EA3m \u01A1n b\u1EA1n."}};ae.dm=(i,e)=>{let t=Se(i);i.lim.chat.take(1)||V("B\u1EA1n nh\u1EAFn nhanh qu\xE1.");let n=+e.to,s=jr(e.text);s||V("Tin nh\u1EAFn tr\u1ED1ng."),(!Sl(t.id,n)||Di(t.id,n))&&V("Ch\u1EC9 nh\u1EAFn \u0111\u01B0\u1EE3c cho b\u1EA1n b\xE8.");let r={t:"dm",from:t.id,to:n,name:t.display,text:s,at:at()},o={from:t.id,to:n,text:s,at:r.at};i.dms.push(o),i.dms.length>60&&i.dms.shift();let a=ye.online.get(n);return a||V("B\u1EA1n \u1EA5y \u0111ang offline."),a.dms.push(o),a.dms.length>60&&a.dms.shift(),a.send(r),{at:r.at}};ae.chat=(i,e)=>{let t=Se(i),n=i.room;n||V("B\u1EA1n ch\u01B0a \u1EDF trong ph\xF2ng n\xE0o."),i.lim.chat.take(1)||V("B\u1EA1n nh\u1EAFn nhanh qu\xE1.");let s,r=!1;Number.isInteger(e.quick)&&dl[e.quick]?(s=dl[e.quick],r=!0):(t.agegrp!=="adult"&&V("T\xE0i kho\u1EA3n d\u01B0\u1EDBi 18 tu\u1ED5i ch\u1EC9 d\xF9ng \u0111\u01B0\u1EE3c c\xE2u chat nhanh trong ph\xF2ng."),s=jr(e.text),s||V("Tin nh\u1EAFn tr\u1ED1ng."));let o={from:t.id,text:s,at:at()};n.chat.push(o),n.chat.length>80&&n.chat.shift();let a=JSON.stringify({t:"chat",from:t.id,name:t.display,text:s,quick:r,ghost:n.side(t.id)==="ghost"});for(let l of n.members.values()){if(l.conn===fn)continue;let c=l.user.id;c!==t.id&&(Di(t.id,c)||!n.canHear(t.id,c)||!r&&l.user.agegrp!=="adult"&&!Sl(t.id,c))||l.conn.sendRaw(a)}return{}};function so(i){i.room&&i.user&&i.room.leave(i.user.id),i.room=null}ae["room.quick"]=i=>{let e=Se(i);so(i);let t=null;for(let s of ye.rooms.values())!s.priv&&s.state==="lobby"&&s.size<10&&![...s.members.keys()].some(r=>Di(r,e.id))&&(!t||s.size>t.size)&&(t=s);t||(t=new Ms(ye,!1),ye.rooms.set(t.code,t));let n=t.join(e,i);return n&&V(n),{code:t.code}};ae["room.create"]=i=>{let e=Se(i);so(i);let t=new Ms(ye,!0);return ye.rooms.set(t.code,t),t.join(e,i),{code:t.code}};ae["room.join"]=(i,e)=>{let t=Se(i),n=ye.rooms.get(String(e.code||"").toUpperCase().trim());n||V("Kh\xF4ng c\xF3 ph\xF2ng v\u1EDBi m\xE3 n\xE0y."),[...n.members.keys()].some(r=>Di(r,t.id))&&V("Kh\xF4ng v\xE0o \u0111\u01B0\u1EE3c ph\xF2ng n\xE0y."),i.room!==n&&so(i);let s=n.join(t,i);return s&&V(s),{code:n.code}};ae["room.leave"]=i=>(Se(i),so(i),{});ae["room.vote"]=(i,e)=>{let t=Se(i);return i.room||V("B\u1EA1n ch\u01B0a \u1EDF trong ph\xF2ng."),Ii.includes(e.mode)||V("Ch\u1EBF \u0111\u1ED9 kh\xF4ng c\xF3."),i.room.vote(t.id,e.mode),{}};ae["room.start"]=i=>{let e=Se(i);i.room||V("B\u1EA1n ch\u01B0a \u1EDF trong ph\xF2ng.");let t=i.room.start(e.id);return t&&V(t),{}};ae["room.invite"]=(i,e)=>{let t=Se(i);i.room||V("B\u1EA1n ch\u01B0a \u1EDF trong ph\xF2ng."),i.lim.social.take(1)||V("Ch\u1EADm l\u1EA1i m\u1ED9t ch\xFAt.");let n=+e.to;Sl(t.id,n)||V("Ch\u1EC9 m\u1EDDi \u0111\u01B0\u1EE3c b\u1EA1n b\xE8.");let s=ye.online.get(n);return s||V("B\u1EA1n \u1EA5y \u0111ang offline."),s.send({t:"invite",from:t.id,name:t.display,code:i.room.code}),{}};function W_(i,e){if(!(!i.user||!i.room)){if(!i.lim.input.take(1)){i.strike();return}i.room.input(i.user.id,e)}}function X_(i,e){let t=i.user;if(!t||!i.room||t.agegrp!=="adult")return;if(e.length<2||e.length>700||e[0]!==1){i.strike();return}if(!i.lim.voice.take(1))return;let n=Buffer.allocUnsafe(e.length+4);n[0]=1,n.writeUInt32LE(t.id,1),e.copy(n,5,1);for(let s of i.room.voiceTargets(t.id)){let r=s.user.saveObj.mutes;r&&r.includes(t.id)||Di(t.id,s.user.id)||s.conn.sendBin(n)}}var q_=256*1024;function Y_(i){return i.length>8&&i[0]===137&&i[1]===80&&i[2]===78&&i[3]===71?"image/png":i.length>3&&i[0]===255&&i[1]===216&&i[2]===255?"image/jpeg":i.length>12&&i.toString("ascii",0,4)==="RIFF"&&i.toString("ascii",8,12)==="WEBP"?"image/webp":null}var Z_=i=>k_&&String(i.headers["x-forwarded-for"]||"").split(",")[0].trim()||i.socket.remoteAddress||"?";function $_(i){i.setHeader("Access-Control-Allow-Origin","*"),i.setHeader("Access-Control-Allow-Headers","Authorization, Content-Type"),i.setHeader("Access-Control-Allow-Methods","GET, POST, DELETE, OPTIONS")}function J_(i){let e=/^Bearer (.+)$/.exec(i.headers.authorization||"");if(!e)return null;let t=W.session.get(Zi(e[1]));if(!t||t.expires<at())return null;let n=W.userById.get(t.user_id);return n&&!n.banned?n:null}var K_={".html":"text/html; charset=utf-8",".js":"text/javascript; charset=utf-8",".css":"text/css",".webp":"image/webp",".png":"image/png",".jpg":"image/jpeg",".glb":"model/gltf-binary",".mp3":"audio/mpeg",".ogg":"audio/ogg",".wav":"audio/wav",".json":"application/json",".txt":"text/plain; charset=utf-8",".ico":"image/x-icon"},tf=F_.createServer((i,e)=>{$_(e),e.setHeader("X-Content-Type-Options","nosniff");let t=new URL(i.url,"http://x");if(i.method==="OPTIONS"){e.writeHead(204),e.end();return}if(t.pathname==="/health"){e.writeHead(200,{"Content-Type":"application/json"}),e.end(JSON.stringify({ok:!0,proto:1,online:ye.online.size,rooms:ye.rooms.size}));return}let n;if((n=/^\/avatar\/(\d+)$/.exec(t.pathname))&&i.method==="GET"){let s=W.getAvatar.get(+n[1]);if(!s||!s.avatar){e.writeHead(404),e.end();return}e.writeHead(200,{"Content-Type":s.avatar_type,"Cache-Control":"public, max-age=86400","Content-Security-Policy":"default-src 'none'"}),e.end(Buffer.from(s.avatar));return}if(t.pathname==="/avatar"&&(i.method==="POST"||i.method==="DELETE")){let s=J_(i);if(!s){e.writeHead(401),e.end();return}if(i.method==="DELETE"){W.clearAvatar.run(s.id),Jh(s.id),e.writeHead(200,{"Content-Type":"application/json"}),e.end('{"ok":true}');return}if(!Gt.avatar.take(s.id)){e.writeHead(429),e.end();return}let r=[],o=0,a=!1;i.on("data",l=>{o+=l.length,o>q_?(a=!0,i.destroy()):r.push(l)}),i.on("end",()=>{if(a)return;let l=Buffer.concat(r),c=Y_(l);if(!c){e.writeHead(415),e.end();return}W.setAvatar.run(l,c,s.id),Jh(s.id),e.writeHead(200,{"Content-Type":"application/json"}),e.end(JSON.stringify({ok:!0,av:W.getAvatar.get(s.id).avatar_ver}))}),i.on("error",()=>{});return}if(bs&&i.method==="GET"){let s=decodeURIComponent(t.pathname);s.endsWith("/")&&(s+="index.html");let r=On.join(bs,On.normalize(s).replace(/^(\.\.[/\\])+/,""));if(r.startsWith(bs)&&yl.existsSync(r)&&yl.statSync(r).isFile()){e.writeHead(200,{"Content-Type":K_[On.extname(r)]||"application/octet-stream"}),yl.createReadStream(r).pipe(e);return}}e.writeHead(404),e.end()});function Jh(i){let e=W.userById.get(i),t=ye.online.get(i);t&&t.user&&(t.user.avatar_ver=e.avatar_ver,t.send({t:"me",user:Li(t.user)}),t.room&&t.room.sync()),io(i)}var nf=new Ao.default({server:tf,path:"/ws",maxPayload:64*1024,perMessageDeflate:!1});nf.on("connection",(i,e)=>{let t=Z_(e);if(!Gt.conn.take(t)||(Un.get(t)||0)>=8){i.close(4029,"too many");return}Un.set(t,(Un.get(t)||0)+1);let n=new vl(i,t);i.on("pong",()=>{i._dead=!1}),i.on("message",async(s,r)=>{if(i._dead=!1,!n.lim.msg.take(1)){n.strike();return}if(r){X_(n,s);return}let o;try{o=JSON.parse(s.toString("utf8"))}catch{n.strike(5);return}if(!o||typeof o!="object"||typeof o.t!="string"){n.strike(5);return}if(o.t==="in"){W_(n,o);return}if(o.t==="ping"){n.send({t:"pong",c:o.c});return}let a=ae[o.t],l=o.rid;if(!a){n.strike(5);return}try{let c=await a(n,o);l!=null&&n.send(Object.assign({t:"res",rid:l,ok:!0},c))}catch(c){l!=null&&n.send({t:"res",rid:l,ok:!1,err:c.message||"L\u1ED7i m\xE1y ch\u1EE7."}),c instanceof no||Ts("error",o.t,c)}}),i.on("close",()=>{Un.set(t,(Un.get(t)||1)-1),Un.get(t)<=0&&Un.delete(t),n.replaced?n.user=null:ef(n)}),i.on("error",()=>{})});setInterval(()=>{for(let i of nf.clients){if(i._dead){i.terminate();continue}i._dead=!0,i.ping()}},15e3).unref();var Kh=performance.now();setInterval(()=>{let i=performance.now(),e=Math.min(.1,(i-Kh)/1e3);Kh=i;for(let t of[...ye.rooms.values()])try{t.tick(e)}catch(n){Ts("room error",t.code,n),t.close()}},1e3/60);qh();tf.listen(Zh,$h,()=>Ts(`The Deadly Monkey server: http://${$h}:${Zh}  ws path /ws  data ${Qh}${bs?"  web "+bs:""}`));export{ye as hub,tf as server};
