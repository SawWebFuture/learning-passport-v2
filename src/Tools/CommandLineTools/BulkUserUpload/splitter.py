import sys
import requests
import json
import urllib3
urllib3.disable_warnings(urllib3.exceptions.InsecureRequestWarning)

def basic_sanity(file_path):
    csv_file = open(file_path, "r")
    header = csv_file.readline()
    header_values = header.split(",")
    column = len(header_values)
    print('Number of headers : ' + str(column))
    ln = 1
    for line in csv_file:
        ln += 1
        if not line.strip():
            print('Line is empty : ' + str(ln))
            return False
        values = line.split(",")
        if len(values) != column:
            print('Mismatch data size : ' + str(len(values)) + ' : line number : ' + str(ln))
            return False

    csv_file.close()
    return True


def detailed_sanity(file_path, base_url, token):
    if not basic_sanity(file_path):
        return False
    csv_file = open(file_path, "r")

    # get the profile field details
    headers = {'Authorization': 'Bearer ' + token}
    headers.update({'content-type': 'application/json;'})
    try:
        response = requests.get(base_url + '/api/v1/Profile/Fields', headers=headers, verify=False) # lgtm [py/bandit/requests-ssl-verify-disabled] This is not production code
        # print(response.status_code)
        json_data = json.loads(response.text)
        response_dict = {}
        for profile_field in json_data:
            response_dict[profile_field['Name'].strip()] = profile_field

        header = csv_file.readline()
        header_values = header.split(",")
        ln = 1
        for line in csv_file:
            ln += 1
            values = line.split(",")
            for i in range(1, len(values)):
                value = values[i].strip()
                header = header_values[i].strip()
                # TODO there will be few more types in future
                if response_dict[header]['Type'] == 'Dropdown':
                    possibleValues = response_dict[header]['PossibleValues']
                    if value not in possibleValues:
                        print(value+' is not in possibleValues in '+header+', line : '+str(ln))
                        return False
                if response_dict[header]['Type'] == 'String':
                    if response_dict[header]['Mandatory']:
                        if not value:
                            print(header+' is mandatory , line : '+str(ln))
                            return False

    except requests.exceptions.RequestException as e:  # This is the correct syntax
        print(e)

    csv_file.close()
    return True


def split_file(file_path, line_per_file):
    print('\nWill split the file ..')
    csv_file = open(file_path, "r")
    header = csv_file.readline()
    count = 0
    file_seq = 0
    string_buffer = ""
    for line in csv_file:
        string_buffer += line
        count += 1
        if count == int(line_per_file):
            file_seq += 1
            with open(str(file_seq) + ".csv", 'w') as f:
                f.write(header)
                f.write(string_buffer)
            string_buffer = ""
            count = 0

    file_seq += 1
    with open(str(file_seq) + ".csv", 'w') as f:
        f.write(header)
        f.write(string_buffer)
    print('\n...Done...')
    csv_file.close()


def main():
    if len(sys.argv) == 3:
        print('\nDoing a basic sanity check..\n')
        is_sane = basic_sanity(sys.argv[1])

        if is_sane:
            print('\nBasic sanity is done ...\n')
            split_file(sys.argv[1], sys.argv[2])
        else:
            print('\nBasic sanity failed ...\n')
        return

    if len(sys.argv) == 5:
        print('\nDoing a detailed sanity check..\n')
        is_sane = detailed_sanity(sys.argv[1], sys.argv[3], sys.argv[4])

        if is_sane:
            print('\nDetailed sanity is done ...\n')
            split_file(sys.argv[1], sys.argv[2])
        else:
            print('\nDetailed sanity failed ...\n')

class ProfileField:

    def __init__(self, _name, _type, _possible_values, _mandatory):
        self._name = _name
        self._type = _type
        self._possibleValues = _possible_values
        self._mandatory = _mandatory


if __name__ == "__main__":
    main()
