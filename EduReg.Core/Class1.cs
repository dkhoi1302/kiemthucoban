using System;

namespace EduReg.Core
{
    public class BangDiem
    {
        public double TinhDiemTB(double[] diem, int[] tinChi)
        {
            if (diem == null || tinChi == null)
                throw new ArgumentNullException("Mảng điểm hoặc mảng tín chỉ không được null.");

            if (diem.Length != tinChi.Length)
                throw new ArgumentException("Mảng điểm và mảng tín chỉ phải có cùng độ dài.");

            if (diem.Length == 0)
                return 0.0;

            double tongTich = 0.0;
            int tongTinChi = 0;

            for (int i = 0; i < diem.Length; i++)
            {
                if (tinChi[i] < 0)
                    throw new ArgumentException("Số tín chỉ không được âm.", nameof(tinChi));

                tongTich += diem[i] * tinChi[i];
                tongTinChi += tinChi[i];
            }

            if (tongTinChi == 0)
                return 0.0;

            return Math.Round(tongTich / tongTinChi, 2, MidpointRounding.AwayFromZero);
        }
    }
}
