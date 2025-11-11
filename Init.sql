CREATE TABLE Partners
(
	PartnerId INT IDENTITY (1,1) PRIMARY KEY,
	FirstName NVARCHAR(255) NOT NULL,
	LastName NVARCHAR(255) NOT NULL,
	Address NVARCHAR(512) NULL,

	PartnerNumber NVARCHAR(20) NOT NULL,
	CONSTRAINT CK_Partners_PartnerNumber_Max20Digits_OnlyDigits
		CHECK (
            LEN(PartnerNumber) = 20
            AND PartnerNumber NOT LIKE '%[^0-9]%'
        ),

	CroatianPIN NVARCHAR(11) NOT NULL,
	CONSTRAINT CK_Partners_CroatianPIN_Max11Digits_OnlyDigits
		CHECK (
			LEN(CroatianPIN) = 11
			AND CroatianPIN NOT LIKE '%[^0-9]%'
		),

	PartnerTypeId INT NOT NULL,
	CONSTRAINT CK_Partners_PartnerTypeId_ValidValues
		CHECK (PartnerTypeId IN (1, 2)),

	CreatedAtUTC DATETIME NOT NULL DEFAULT GETUTCDATE(),

	CreateByUser NVARCHAR(255) NOT NULL,
	CONSTRAINT CK_Partners_Email_Valid
		CHECK (
			CreateByUser LIKE '%_@_%._%'
		),

	IsForeign BIT NOT NULL,

	ExternalCode NVARCHAR(20) NULL
	CONSTRAINT CK_Partners_ExternalCode_Min10Max20Digits_OnlyDigits
		CHECK (
			ExternalCode IS NULL
			OR (
				LEN(ExternalCode) >= 10 AND LEN(ExternalCode) <= 20
				AND ExternalCode NOT LIKE '%[^0-9]%'
			)
		),

	Gender NVARCHAR(1) NOT NULL,
	CONSTRAINT CK_Partners_Geneder_ValidValues
		CHECK (Gender IN ('M', 'F', 'N')),
)

CREATE NONCLUSTERED INDEX IX_Partners_PartnerNumber
    ON Partners (PartnerNumber);

CREATE NONCLUSTERED INDEX IX_Partners_CroatianPIN
    ON Partners (CroatianPIN);

CREATE TABLE Policies
(
	PolicyId INT IDENTITY (1,1) PRIMARY KEY,
	PolicyNumber NVARCHAR(15) NOT NULL,
	CONSTRAINT CK_Policies_PolicyNumber_Max15Digits_OnlyDigits
		CHECK (
			LEN(PolicyNumber) >= 10
			AND LEN(PolicyNumber) <= 15
			AND PolicyNumber NOT LIKE '%[^0-9]%'
		),
	PolicyAmount DECIMAL(18,2) NOT NULL,
	PartnerId INT NOT NULL,
	CONSTRAINT FK_Policies_Partners FOREIGN KEY (PartnerId)
		REFERENCES Partners (PartnerId)
)

CREATE NONCLUSTERED INDEX IX_Policies_PolicyNumber
	ON Policies (PolicyNumber)

-- initial data
INSERT INTO Partners
(FirstName, LastName, Address, PartnerNumber, CroatianPIN, PartnerTypeId, CreateByUser, IsForeign, ExternalCode, Gender)
VALUES
('Ana', 'Kovac', 'Zagrebacka 12', '11111111111111111111', '11111111111', 1, 'ana@weiner-osiguranje.hr', 0, '1111111111', 'F'),
('Marko', 'Horvat', 'Ilica 45', '22222222222222222222', '22222222222', 2, 'marko@weiner-osiguranje.hr', 0, '2222222222', 'M'),
('Ivana', 'Brekalo', 'Rijecka 88', '33333333333333333333', '33333333333', 1, 'ivana@weiner-osiguranje.hr', 1, '3333333333333', 'F'),
('Petar', 'Tomic', 'Splitka 7', '44444444444444444444', '44444444444', 2, 'petar@weiner-osiguranje.hr', 0, '444444444444', 'M'),
('Ema', 'Modric', 'Osjecka 55', '55555555555555555555', '55555555555', 1, 'ema@weiner-osiguranje.hr', 0, '55555555555', 'F'),
('Sara', 'Zoric', 'Varazdinska 9', '66666666666666666666', '66666666666', 1, 'sara@weiner-osiguranje.hr', 1, '6666666666', 'F'),
('Luka', 'Cindric', 'Karlovacka 23', '77777777777777777777', '77777777777', 2, 'luka@weiner-osiguranje.hr', 0, '77777777777777', 'M'),
('Mia', 'Delic', 'Istarska 3', '88888888888888888888', '88888888888', 1, 'mia@weiner-osiguranje.hr', 0, '888888888888', 'F'),
('Niko', 'Grubic', 'Dubrovacka 6', '99999999999999999999', '99999999999', 2, 'niko@weiner-osiguranje.hr', 1, '99999999999', 'M'),
('Helena', 'Jaksic', 'Kraljeva 14', '10101010101010101010', '10101010101', 1, 'helena@weiner-osiguranje.hr', 0, '1010101010101010', 'F')