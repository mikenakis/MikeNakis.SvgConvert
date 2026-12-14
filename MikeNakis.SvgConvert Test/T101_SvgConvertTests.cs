namespace MikeNakis.SvgConvert_Test;

using MikeNakis.Kit;
using MikeNakis.Kit.FileSystem;
using MikeNakis.SvgConvert;
using static MikeNakis.Kit.GlobalStatics;
using Sys = System;
using SysCrypto = System.Security.Cryptography;
using VSTesting = Microsoft.VisualStudio.TestTools.UnitTesting;

[VSTesting.TestClass]
public sealed class T101_SvgConvertTests
{
	const string svgFileName = "MikeNakis.SvgConvert-icon.svg";

	[VSTesting.TestMethod]
	public void T101_Converts_Svg_To_Png()
	{
		FilePath outputFilePath = outputDirectoryPath().File( "MikeNakis.SvgConvert-icon.png" );
		convert( "png", inputFilePath(), outputFilePath, "--width=100" );
		report( outputFilePath );
	}

	[VSTesting.TestMethod]
	public void T102_Converts_Svg_To_Windows_Ico()
	{
		FilePath outputFilePath = outputDirectoryPath().File( "MikeNakis.SvgConvert-icon.ico" );
		convert( "windows-ico", inputFilePath(), outputFilePath );
		report( outputFilePath );
	}

	static FilePath inputFilePath()
	{
		// Normally, the input file would be looked up in Sys.AppContext.BaseDirectory; however, under Testana, this
		// does not work; instead, the input file must be looked up next to the test assembly. (See "Caveats"
		// section of Testana documentation.)
		string testAssemblyPathName = typeof( T101_SvgConvertTests ).Assembly.Location;
		FilePath testAssemblyFilePath = FilePath.FromAbsolutePath( testAssemblyPathName );
		DirectoryPath testAssemblyDirectoryPath = testAssemblyFilePath.Directory;
		return testAssemblyDirectoryPath.File( svgFileName );
	}

	// [Claude] The output directory has a fixed name, so that the tests stay deterministic.
	// [Claude] The directory is not deleted afterwards, so that the generated files can be inspected.
	static DirectoryPath outputDirectoryPath()
	{
		DirectoryPath temporaryDirectoryPath = DotNetHelpers.GetTempDirectoryPath();
		DirectoryPath directoryPath = temporaryDirectoryPath.Directory( "MikeNakis.SvgConvert Test" );
		directoryPath.CreateIfNotExist();
		return directoryPath;
	}

	static void convert( string verb, FilePath inputFilePath, FilePath outputFilePath, params string[] options )
	{
		outputFilePath.DeleteIfExists();
		string[] arguments = [verb, .. options, inputFilePath.Path, outputFilePath.Path];
		int exitCode = Svg2IcoMain.Main( arguments );
		Assert( exitCode == 0 );
		Assert( outputFilePath.Exists() );
	}

	static void report( FilePath filePath )
	{
		byte[] content = filePath.ReadAllBytes();
		byte[] hash = SysCrypto.SHA256.HashData( content );
		string hashText = Sys.Convert.ToHexString( hash );
		Sys.Console.WriteLine( $"File: {filePath}" );
		Sys.Console.WriteLine( $"SHA-256: {hashText}" );
	}
}
