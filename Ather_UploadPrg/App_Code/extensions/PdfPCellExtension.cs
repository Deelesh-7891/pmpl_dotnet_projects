using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using iTextSharp.text.pdf;

namespace TheMessages.Code.extensions
{
    public static class PdfPCellExtension
    {
        public static void SetCommonPropery(this PdfPCell cell, PdfPCellProperties properties)
        {
            cell.UseDescender = properties.UseDescender;
            cell.UseAscender= properties.UseAscender;
            cell.BorderWidth = properties.BorderWidth;
            cell.BorderWidthBottom = properties.BorderWidthBottom;
            cell.BorderWidthRight = properties.BorderWidthRight;
            cell.FixedHeight = properties.FixedHeight;
            cell.Padding = properties.Padding;
        }
    }
    
}