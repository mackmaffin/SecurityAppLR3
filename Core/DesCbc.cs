namespace SecurityAppLR3.Core
{
	public static class DesCbc
	{
		public static byte[] Encrypt(byte[] data, byte[] key, byte[] iv)
		{
			key = NormalizeKey(key);
			iv = NormalizeIv(iv);
			var subkeys = GenerateSubkeys(key);
			var padded = PadPkcs7(data, 8);
			byte[] output = new byte[padded.Length];
			ulong prev = BytesToUInt64(iv, 0);
			for (int offset = 0; offset < padded.Length; offset += 8)
			{
				ulong block = BytesToUInt64(padded, offset);
				block ^= prev;
				ulong enc = EncryptBlock(block, subkeys);
				UInt64ToBytes(enc, output, offset);
				prev = enc;
			}
			return output;
		}

		public static byte[] Decrypt(byte[] data, byte[] key, byte[] iv)
		{
			if (data.Length % 8 != 0) throw new ArgumentException("Invalid ciphertext length");
			key = NormalizeKey(key);
			iv = NormalizeIv(iv);
			var subkeys = GenerateSubkeys(key);
			byte[] temp = new byte[data.Length];
			ulong prev = BytesToUInt64(iv, 0);
			for (int offset = 0; offset < data.Length; offset += 8)
			{
				ulong block = BytesToUInt64(data, offset);
				ulong dec = DecryptBlock(block, subkeys);
				ulong plainBlock = dec ^ prev;
				UInt64ToBytes(plainBlock, temp, offset);
				prev = block;
			}
			return UnpadPkcs7(temp, 8);
		}

		public static void EncryptFile(string inputPath, string outputPath, byte[] key, byte[] iv)
		{
			var data = File.ReadAllBytes(inputPath);
			var enc = Encrypt(data, key, iv);
			File.WriteAllBytes(outputPath, enc);
		}

		public static void DecryptFile(string inputPath, string outputPath, byte[] key, byte[] iv)
		{
			var data = File.ReadAllBytes(inputPath);
			var dec = Decrypt(data, key, iv);
			File.WriteAllBytes(outputPath, dec);
		}

		public static DesRoundResult AnalyzeRound(byte[] blockBytes, byte[] keyBytes, int roundIndex)
		{
			var subkeys = GenerateSubkeys(keyBytes);
			ulong block = BytesToUInt64(blockBytes, 0);

			ulong ip = Permute(block, IP, 64, 64);
			uint L = (uint)(ip >> 32);
			uint R = (uint)(ip & 0xFFFFFFFF);

			for (int i = 0; i < roundIndex; i++)
			{
				uint temp = R;
				uint f = F(R, subkeys[i]);
				R = L ^ f;
				L = temp;
			}

			uint L_before = L;
			uint R_before = R;

			ulong expanded = Permute(R, E, 48, 32);
			ulong xorK = expanded ^ subkeys[roundIndex];
			uint s = SBoxSubstitution(xorK);
			ulong p = Permute(s, P, 32, 32);
			uint f_out = (uint)p;

			uint L_after = R_before;
			uint R_after = L_before ^ f_out;

			return new DesRoundResult
			{
				Round = roundIndex,
				L_before = L_before,
				R_before = R_before,
				E_R = expanded,
				E_R_xor_K = xorK,
				S_output = s,
				P_output = (uint)p,
				F_output = f_out,
				L_after = L_after,
				R_after = R_after
			};
		}


		static byte[] NormalizeKey(byte[] key)
		{
			if (key == null) key = Array.Empty<byte>();
			byte[] k = new byte[8];
			for (int i = 0; i < 8; i++)
			{
				k[i] = i < key.Length ? key[i] : (byte)0;
			}
			return k;
		}

		static byte[] NormalizeIv(byte[] iv)
		{
			if (iv == null) iv = Array.Empty<byte>();
			byte[] v = new byte[8];
			for (int i = 0; i < 8; i++)
			{
				v[i] = i < iv.Length ? iv[i] : (byte)0;
			}
			return v;
		}

		static byte[] PadPkcs7(byte[] data, int blockSize)
		{
			int pad = blockSize - (data.Length % blockSize);
			if (pad == 0) pad = blockSize;
			byte[] output = new byte[data.Length + pad];
			Buffer.BlockCopy(data, 0, output, 0, data.Length);
			for (int i = data.Length; i < output.Length; i++) output[i] = (byte)pad;
			return output;
		}

		static byte[] UnpadPkcs7(byte[] data, int blockSize)
		{
			if (data.Length == 0 || data.Length % blockSize != 0) throw new ArgumentException("Invalid padded data");
			int pad = data[data.Length - 1];
			if (pad <= 0 || pad > blockSize) throw new ArgumentException("Invalid padding");
			for (int i = data.Length - pad; i < data.Length; i++)
			{
				if (data[i] != pad) throw new ArgumentException("Invalid padding");
			}
			byte[] output = new byte[data.Length - pad];
			Buffer.BlockCopy(data, 0, output, 0, output.Length);
			return output;
		}

		static ulong BytesToUInt64(byte[] data, int offset)
		{
			return ((ulong)data[offset + 0] << 56) |
				   ((ulong)data[offset + 1] << 48) |
				   ((ulong)data[offset + 2] << 40) |
				   ((ulong)data[offset + 3] << 32) |
				   ((ulong)data[offset + 4] << 24) |
				   ((ulong)data[offset + 5] << 16) |
				   ((ulong)data[offset + 6] << 8)  |
				   ((ulong)data[offset + 7] << 0);
		}

		static void UInt64ToBytes(ulong value, byte[] dst, int offset)
		{
			dst[offset + 0] = (byte)(value >> 56);
			dst[offset + 1] = (byte)(value >> 48);
			dst[offset + 2] = (byte)(value >> 40);
			dst[offset + 3] = (byte)(value >> 32);
			dst[offset + 4] = (byte)(value >> 24);
			dst[offset + 5] = (byte)(value >> 16);
			dst[offset + 6] = (byte)(value >> 8);
			dst[offset + 7] = (byte)(value >> 0);
		}

		static ulong EncryptBlock(ulong block, ulong[] subkeys)
		{
			ulong ip = Permute(block, IP, 64, 64);
			uint L = (uint)(ip >> 32);
			uint R = (uint)(ip & 0xFFFFFFFF);
			for (int i = 0; i < 16; i++)
			{
				uint temp = R;
				uint f = F(R, subkeys[i]);
				R = L ^ f;
				L = temp;
			}
			ulong pre = ((ulong)R << 32) | L;
			ulong fp = Permute(pre, FP, 64, 64);
			return fp;
		}

		static ulong DecryptBlock(ulong block, ulong[] subkeys)
		{
			ulong ip = Permute(block, IP, 64, 64);
			uint L = (uint)(ip >> 32);
			uint R = (uint)(ip & 0xFFFFFFFF);
			for (int i = 15; i >= 0; i--)
			{
				uint temp = R;
				uint f = F(R, subkeys[i]);
				R = L ^ f;
				L = temp;
			}
			ulong pre = ((ulong)R << 32) | L;
			ulong fp = Permute(pre, FP, 64, 64);
			return fp;
		}

		static ulong[] GenerateSubkeys(byte[] keyBytes)
		{
			keyBytes = NormalizeKey(keyBytes);

			ulong key64 = BytesToUInt64(keyBytes, 0);
			ulong perm = Permute(key64, PC1, 56, 64);
			uint c = (uint)((perm >> 28) & 0x0FFFFFFF);
			uint d = (uint)(perm & 0x0FFFFFFF);
			ulong[] subkeys = new ulong[16];
			for (int i = 0; i < 16; i++)
			{
				int s = Shifts[i];
				c = (uint)(((c << s) | (c >> (28 - s))) & 0x0FFFFFFF);
				d = (uint)(((d << s) | (d >> (28 - s))) & 0x0FFFFFFF);
				ulong cd = ((ulong)c << 28) | d;
				ulong k = Permute(cd, PC2, 48, 56);
				subkeys[i] = k;
			}
			return subkeys;
		}

		static uint F(uint r, ulong subkey)
		{
			ulong e = Permute(r, E, 48, 32);
			ulong x = e ^ subkey;
			uint sOut = SBoxSubstitution(x);
			ulong p = Permute(sOut, P, 32, 32);
			return (uint)p;
		}

		static ulong Permute(ulong input, int[] table, int outBits, int inBits)
		{
			ulong result = 0;
			for (int i = 0; i < outBits; i++)
			{
				int srcPos = inBits - table[i];
				if (((input >> srcPos) & 1UL) != 0)
				{
					result |= 1UL << (outBits - 1 - i);
				}
			}
			return result;
		}

		static uint SBoxSubstitution(ulong x)
		{
			uint output = 0;
			for (int i = 0; i < 8; i++)
			{
				int shift = (7 - i) * 6;
				int six = (int)((x >> shift) & 0x3F);
				int row = ((six & 0x20) >> 4) | (six & 0x01);
				int col = (six >> 1) & 0x0F;
				int val = SBoxes[i, row * 16 + col];
				output = (output << 4) | (uint)val;
			}
			return output;
		}

		static readonly int[] IP =
		{
			58,50,42,34,26,18,10,2,
			60,52,44,36,28,20,12,4,
			62,54,46,38,30,22,14,6,
			64,56,48,40,32,24,16,8,
			57,49,41,33,25,17,9,1,
			59,51,43,35,27,19,11,3,
			61,53,45,37,29,21,13,5,
			63,55,47,39,31,23,15,7
		};

		static readonly int[] FP =
		{
			40,8,48,16,56,24,64,32,
			39,7,47,15,55,23,63,31,
			38,6,46,14,54,22,62,30,
			37,5,45,13,53,21,61,29,
			36,4,44,12,52,20,60,28,
			35,3,43,11,51,19,59,27,
			34,2,42,10,50,18,58,26,
			33,1,41,9,49,17,57,25
		};

		static readonly int[] E =
		{
			32,1,2,3,4,5,
			4,5,6,7,8,9,
			8,9,10,11,12,13,
			12,13,14,15,16,17,
			16,17,18,19,20,21,
			20,21,22,23,24,25,
			24,25,26,27,28,29,
			28,29,30,31,32,1
		};

		static readonly int[] P =
		{
			16,7,20,21,29,12,28,17,
			1,15,23,26,5,18,31,10,
			2,8,24,14,32,27,3,9,
			19,13,30,6,22,11,4,25
		};

		static readonly int[] PC1 =
		{
			57,49,41,33,25,17,9,
			1,58,50,42,34,26,18,
			10,2,59,51,43,35,27,
			19,11,3,60,52,44,36,
			63,55,47,39,31,23,15,
			7,62,54,46,38,30,22,
			14,6,61,53,45,37,29,
			21,13,5,28,20,12,4
		};

		static readonly int[] PC2 =
		{
			14,17,11,24,1,5,
			3,28,15,6,21,10,
			23,19,12,4,26,8,
			16,7,27,20,13,2,
			41,52,31,37,47,55,
			30,40,51,45,33,48,
			44,49,39,56,34,53,
			46,42,50,36,29,32
		};

		static readonly int[] Shifts =
		{
			1,1,2,2,2,2,2,2,
			1,2,2,2,2,2,2,1
		};

		static readonly int[,] SBoxes =
		{
			{
				14,4,13,1,2,15,11,8,3,10,6,12,5,9,0,7,
				0,15,7,4,14,2,13,1,10,6,12,11,9,5,3,8,
				4,1,14,8,13,6,2,11,15,12,9,7,3,10,5,0,
				15,12,8,2,4,9,1,7,5,11,3,14,10,0,6,13
			},
			{
				15,1,8,14,6,11,3,4,9,7,2,13,12,0,5,10,
				3,13,4,7,15,2,8,14,12,0,1,10,6,9,11,5,
				0,14,7,11,10,4,13,1,5,8,12,6,9,3,2,15,
				13,8,10,1,3,15,4,2,11,6,7,12,0,5,14,9
			},
			{
				10,0,9,14,6,3,15,5,1,13,12,7,11,4,2,8,
				13,7,0,9,3,4,6,10,2,8,5,14,12,11,15,1,
				13,6,4,9,8,15,3,0,11,1,2,12,5,10,14,7,
				1,10,13,0,6,9,8,7,4,15,14,3,11,5,2,12
			},
			{
				7,13,14,3,0,6,9,10,1,2,8,5,11,12,4,15,
				13,8,11,5,6,15,0,3,4,7,2,12,1,10,14,9,
				10,6,9,0,12,11,7,13,15,1,3,14,5,2,8,4,
				3,15,0,6,10,1,13,8,9,4,5,11,12,7,2,14
			},
			{
				2,12,4,1,7,10,11,6,8,5,3,15,13,0,14,9,
				14,11,2,12,4,7,13,1,5,0,15,10,3,9,8,6,
				4,2,1,11,10,13,7,8,15,9,12,5,6,3,0,14,
				11,8,12,7,1,14,2,13,6,15,0,9,10,4,5,3
			},
			{
				12,1,10,15,9,2,6,8,0,13,3,4,14,7,5,11,
				10,15,4,2,7,12,9,5,6,1,13,14,0,11,3,8,
				9,14,15,5,2,8,12,3,7,0,4,10,1,13,11,6,
				4,3,2,12,9,5,15,10,11,14,1,7,6,0,8,13
			},
			{
				4,11,2,14,15,0,8,13,3,12,9,7,5,10,6,1,
				13,0,11,7,4,9,1,10,14,3,5,12,2,15,8,6,
				1,4,11,13,12,3,7,14,10,15,6,8,0,5,9,2,
				6,11,13,8,1,4,10,7,9,5,0,15,14,2,3,12
			},
			{
				13,2,8,4,6,15,11,1,10,9,3,14,5,0,12,7,
				1,15,13,8,10,3,7,4,12,5,6,11,0,14,9,2,
				7,11,4,1,9,12,14,2,0,6,10,13,15,3,5,8,
				2,1,14,7,4,10,8,13,15,12,9,0,3,5,6,11
			}
		};
	}
}

public struct DesRoundResult
{
	public int Round;
	public uint L_before;
	public uint R_before;
	public ulong E_R;
	public ulong E_R_xor_K;
	public uint S_output;
	public uint P_output;
	public uint F_output;
	public uint L_after;
	public uint R_after;
}

