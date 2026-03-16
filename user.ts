export const validateIdCard = (idCard: string): boolean => {
    // 身份证校验

    // 1 基础正则验证
    if (!/^\d{17}(\d|X|x)$/.test(idCard)) return false;

    // 2 地区验证
    if (!validateIdArea(idCard)) return false;

    // 3 身份证生日验证
    if (!validateIdBirthday(idCard)) return false;

    // 4 校验码验证
    return validateIdCheckCode(idCard);
}

export const validateBirthday = (birthday: string): boolean => {
    // 出生日期校验

    if (!birthday) return false;

    const date = new Date(birthday);
    const now = new Date();

    if (Number.isNaN(date.getTime())) return false;

    const y = date.getFullYear();

    return date <= now && y > now.getFullYear() - 150;
}

const validateIdBirthday = (idCard: string): boolean => {

    const birthday = idCard.substring(6, 14);

    return validateBirthday(
        `${birthday.substring(0, 4)}-${birthday.substring(4, 6)}-${birthday.substring(6, 8)}`
    );
};

const validateIdArea = (idCard: string): boolean => {

    const areaCodes: Record<string,string> = {
        11:"北京",12:"天津",13:"河北",14:"山西",15:"内蒙古",
        21:"辽宁",22:"吉林",23:"黑龙江",31:"上海",32:"江苏",
        33:"浙江",34:"安徽",35:"福建",36:"江西",37:"山东",
        41:"河南",42:"湖北",43:"湖南",44:"广东",45:"广西",
        46:"海南",50:"重庆",51:"四川",52:"贵州",53:"云南",
        54:"西藏",61:"陕西",62:"甘肃",63:"青海",64:"宁夏",
        65:"新疆",71:"台湾",81:"香港",82:"澳门"
    }

    return !!areaCodes[idCard.substring(0,2)]
}

const validateIdCheckCode = (idCard: string): boolean => {

    const weights = [7,9,10,5,8,4,2,1,6,3,7,9,10,5,8,4,2]
    const checkCodes = ['1','0','X','9','8','7','6','5','4','3','2']

    let sum = 0

    for (let i = 0; i < 17; i++) {
        sum += Number(idCard[i]) * weights[i]!
    }

    const index = sum % 11

    return idCard[17]!.toUpperCase() === checkCodes[index]
}